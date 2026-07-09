using BetManagementSystem.Constants;
using BetManagementSystem.Data;
using BetManagementSystem.Models;
using BetManagementSystem.ViewModels.Accounts;
using BetManagementSystem.ViewModels.Bets;
using BetManagementSystem.ViewModels.Users;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BetManagementSystem.Controllers
{
    [Authorize(Roles = RoleNames.Admin)]
    public class UsersController : Controller
    {
        private const int PageSize = 10;

        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public UsersController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager)
        {
            _context = context;
            _userManager = userManager;
            _roleManager = roleManager;
        }

        public async Task<IActionResult> Index(string? searchTerm, int page = 1)
        {
            var query = _userManager.Users
                .AsNoTracking()
                .Include(user => user.Accounts)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var term = searchTerm.Trim();
                query = query.Where(user =>
                    user.IdNumber.Contains(term) ||
                    user.Surname.Contains(term) ||
                    user.Accounts.Any(account => account.AccountNumber.Contains(term)));
            }

            var totalRecords = await query.CountAsync();
            var totalPages = Math.Max(1, (int)Math.Ceiling(totalRecords / (double)PageSize));
            page = Math.Clamp(page, 1, totalPages);

            var users = await query
                .OrderBy(user => user.Surname)
                .ThenBy(user => user.FirstName)
                .Skip((page - 1) * PageSize)
                .Take(PageSize)
                .Select(user => new UserSummaryViewModel
                {
                    Id = user.Id,
                    IdNumber = user.IdNumber,
                    FirstName = user.FirstName,
                    Surname = user.Surname,
                    Email = user.Email ?? string.Empty,
                    AccountCount = user.Accounts.Count
                })
                .ToListAsync();

            var adminUsers = await _userManager.GetUsersInRoleAsync(RoleNames.Admin);
            var adminIds = adminUsers.Select(u => u.Id).ToHashSet();
            var currentUserId = _userManager.GetUserId(User);

            foreach (var user in users)
            {
                user.IsAdmin = adminIds.Contains(user.Id);
                user.CanEdit = !user.IsAdmin || user.Id == currentUserId;
            }

            return View(new UserListViewModel
            {
                Users = users,
                SearchTerm = searchTerm,
                CurrentPage = page,
                TotalPages = totalPages,
                TotalRecords = totalRecords
            });
        }

        public IActionResult Create()
        {
            return View(new UserCreateViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(UserCreateViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var email = model.Email.Trim();
            var normalizedIdNumber = NormalizeIdNumber(model.IdNumber);

            if (await _userManager.FindByEmailAsync(email) is not null)
            {
                ModelState.AddModelError(nameof(model.Email), "An account with this email address already exists.");
            }

            if (await _userManager.Users.AnyAsync(user => user.IdNumber == normalizedIdNumber))
            {
                ModelState.AddModelError(nameof(model.IdNumber), "An account with this ID number already exists.");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = new ApplicationUser
            {
                FirstName = model.FirstName.Trim(),
                Surname = model.Surname.Trim(),
                IdNumber = normalizedIdNumber,
                Email = email,
                UserName = email
            };

            var createResult = await _userManager.CreateAsync(user, model.Password);
            if (!createResult.Succeeded)
            {
                AddIdentityErrors(createResult);
                return View(model);
            }

            var roleName = model.IsAdmin ? RoleNames.Admin : RoleNames.User;
            await EnsureRoleExistsAsync(roleName);
            var roleResult = await _userManager.AddToRoleAsync(user, roleName);
            if (!roleResult.Succeeded)
            {
                await _userManager.DeleteAsync(user);
                AddIdentityErrors(roleResult);
                return View(model);
            }

            // If an initial deposit was specified, create a betting account and seed it
            if (model.InitialDepositAmount.HasValue && model.InitialDepositAmount.Value >= 0.01m)
            {
                var account = new BettingAccount
                {
                    AccountNumber = await GenerateAccountNumberAsync(),
                    UserId = user.Id,
                    IsClosed = false
                };

                _context.BettingAccounts.Add(account);
                await _context.SaveChangesAsync();

                var depositTransaction = new Transaction
                {
                    BettingAccountId = account.Id,
                    UserId = user.Id,
                    TransactionDate = DateTime.Today,
                    CaptureDate = DateTime.Now,
                    Amount = model.InitialDepositAmount.Value
                };

                _context.Transactions.Add(depositTransaction);
                await _context.SaveChangesAsync();

                await RefreshOutstandingBalanceAsync(account.Id);

                TempData["StatusMessage"] = $"User created with a betting account and initial deposit of {model.InitialDepositAmount.Value:C}.";
            }
            else
            {
                TempData["StatusMessage"] = "User created successfully.";
            }

            return RedirectToAction(nameof(Details), new { id = user.Id });
        }

        public async Task<IActionResult> Details(string id)
        {
            var user = await _userManager.Users
                .AsNoTracking()
                .Include(item => item.Accounts)
                .ThenInclude(account => account.Transactions)
                .FirstOrDefaultAsync(item => item.Id == id);

            if (user is null)
            {
                return NotFound();
            }

            var isAdmin = await _userManager.IsInRoleAsync(user, RoleNames.Admin);
            var currentUserId = _userManager.GetUserId(User);

            var pageModel = new UserDetailsPageViewModel
            {
                IsAdmin = isAdmin,
                CanEdit = !isAdmin || user.Id == currentUserId,
                User = new UserEditViewModel
                {
                    Id = user.Id,
                    IdNumber = user.IdNumber,
                    FirstName = user.FirstName,
                    Surname = user.Surname,
                    Email = user.Email ?? string.Empty
                },
                Accounts = user.Accounts
                    .OrderByDescending(account => account.Id)
                    .Select(account => new UserAccountViewModel
                    {
                        Id = account.Id,
                        AccountNumber = account.AccountNumber,
                        OutstandingBalance = account.OutstandingBalance,
                        IsClosed = account.IsClosed,
                        TransactionCount = account.Transactions.Count
                    })
                    .ToList(),
                Transactions = user.Accounts
                    .SelectMany(account => account.Transactions
                        .Where(transaction => transaction.Amount > 0)
                        .Select(transaction => new AccountTransactionViewModel
                        {
                            Id = transaction.Id,
                            AccountNumber = account.AccountNumber,
                            TransactionDate = transaction.TransactionDate,
                            CaptureDate = transaction.CaptureDate,
                            Amount = transaction.Amount
                        }))
                    .OrderByDescending(transaction => transaction.TransactionDate)
                    .ThenByDescending(transaction => transaction.CaptureDate)
                    .ToList()
            };

            // Load all bets placed by this user across all accounts
            pageModel.Bets = await _context.Bets
                .AsNoTracking()
                .Include(bet => bet.BettingAccount)
                .Where(bet => bet.UserId == id)
                .OrderByDescending(bet => bet.PlacedAtUtc)
                .Select(bet => new UserBetViewModel
                {
                    Id = bet.Id,
                    AccountNumber = bet.BettingAccount.AccountNumber,
                    PlacedAtUtc = bet.PlacedAtUtc,
                    Stake = bet.Stake,
                    TotalOdds = bet.TotalOdds,
                    PotentialPayout = bet.PotentialPayout,
                    Summary = bet.Summary
                })
                .ToListAsync();

            return View(pageModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Details(string id, UserEditViewModel model)
        {
            if (id != model.Id)
            {
                return BadRequest();
            }

            var user = await _userManager.FindByIdAsync(id);
            if (user is null)
            {
                return NotFound();
            }

            var isAdmin = await _userManager.IsInRoleAsync(user, RoleNames.Admin);
            var currentUserId = _userManager.GetUserId(User);
            if (isAdmin && user.Id != currentUserId)
            {
                TempData["ErrorMessage"] = "You cannot edit another admin's account.";
                return RedirectToAction(nameof(Index));
            }

            if (!ModelState.IsValid)
            {
                return await Details(id);
            }

            var email = model.Email.Trim();
            var normalizedIdNumber = NormalizeIdNumber(model.IdNumber);

            if (await _userManager.Users.AnyAsync(item => item.Id != id && item.IdNumber == normalizedIdNumber))
            {
                ModelState.AddModelError(nameof(model.IdNumber), "Another user already has this ID number.");
            }

            if (await _userManager.Users.AnyAsync(item => item.Id != id && item.Email == email))
            {
                ModelState.AddModelError(nameof(model.Email), "Another user already has this email address.");
            }

            if (!ModelState.IsValid)
            {
                return await Details(id);
            }

            user.FirstName = model.FirstName.Trim();
            user.Surname = model.Surname.Trim();
            user.IdNumber = normalizedIdNumber;
            user.Email = email;
            user.UserName = email;

            var updateResult = await _userManager.UpdateAsync(user);
            if (!updateResult.Succeeded)
            {
                AddIdentityErrors(updateResult);
                return await Details(id);
            }

            TempData["StatusMessage"] = "User details saved.";
            return RedirectToAction(nameof(Details), new { id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(string id)
        {
            var user = await _userManager.Users
                .Include(item => item.Accounts)
                .ThenInclude(account => account.Transactions)
                .FirstOrDefaultAsync(item => item.Id == id);

            if (user is null)
            {
                return NotFound();
            }

            var isAdmin = await _userManager.IsInRoleAsync(user, RoleNames.Admin);
            var currentUserId = _userManager.GetUserId(User);
            if (isAdmin && user.Id != currentUserId)
            {
                TempData["ErrorMessage"] = "You cannot delete another admin's account.";
                return RedirectToAction(nameof(Index));
            }

            // Business rule: a user may only be deleted when they have no accounts,
            // or every linked account is closed.
            var hasOpenAccounts = user.Accounts.Any(account => !account.IsClosed);
            if (hasOpenAccounts)
            {
                TempData["ErrorMessage"] = "This user cannot be deleted because they have one or more open betting accounts. " +
                    "Close all accounts before deleting the user.";
                return RedirectToAction(nameof(Details), new { id });
            }

            var accountIds = user.Accounts.Select(account => account.Id).ToList();
            var transactions = await _context.Transactions
                .Where(transaction => transaction.UserId == id || accountIds.Contains(transaction.BettingAccountId))
                .ToListAsync();

            if (transactions.Count > 0)
            {
                _context.Transactions.RemoveRange(transactions);
            }

            if (user.Accounts.Count > 0)
            {
                _context.BettingAccounts.RemoveRange(user.Accounts);
            }

            await _context.SaveChangesAsync();

            var deleteResult = await _userManager.DeleteAsync(user);
            if (!deleteResult.Succeeded)
            {
                TempData["ErrorMessage"] = string.Join(" ", deleteResult.Errors.Select(error => error.Description));
                return RedirectToAction(nameof(Details), new { id });
            }

            TempData["StatusMessage"] = "User deleted.";
            return RedirectToAction(nameof(Index));
        }

        private static string NormalizeIdNumber(string idNumber)
        {
            return new string(idNumber.Where(char.IsLetterOrDigit).ToArray()).ToUpperInvariant();
        }

        private void AddIdentityErrors(IdentityResult result)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }
        }

        private async Task EnsureRoleExistsAsync(string roleName)
        {
            if (!await _roleManager.RoleExistsAsync(roleName))
            {
                await _roleManager.CreateAsync(new IdentityRole(roleName));
            }
        }

        private async Task<string> GenerateAccountNumberAsync()
        {
            while (true)
            {
                var accountNumber = $"BB{DateTime.UtcNow:yyMMddHHmmss}{Random.Shared.Next(100, 999)}";
                var exists = await _context.BettingAccounts.AnyAsync(account => account.AccountNumber == accountNumber);
                if (!exists)
                {
                    return accountNumber;
                }
            }
        }

        private async Task RefreshOutstandingBalanceAsync(int accountId)
        {
            var account = await _context.BettingAccounts
                .Include(item => item.Transactions)
                .FirstOrDefaultAsync(item => item.Id == accountId);

            if (account is null)
            {
                return;
            }

            account.UpdateOutstandingBalance(account.Transactions.Sum(transaction => transaction.Amount));
            await _context.SaveChangesAsync();
        }
    }
}
