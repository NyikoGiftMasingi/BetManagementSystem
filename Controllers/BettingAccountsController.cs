using BetManagementSystem.Constants;
using BetManagementSystem.Data;
using BetManagementSystem.Models;
using BetManagementSystem.ViewModels.Accounts;
using BetManagementSystem.ViewModels.Bets;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BetManagementSystem.Controllers
{
    [Authorize]
    public class BettingAccountsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public BettingAccountsController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser is null)
            {
                return Challenge();
            }

            var isAdmin = User.IsInRole(RoleNames.Admin);

            var query = _context.BettingAccounts
                .AsNoTracking()
                .Include(account => account.User)
                .Include(account => account.Transactions)
                .AsQueryable();

            if (!isAdmin)
            {
                query = query.Where(account => account.UserId == currentUser.Id);
            }

            var accounts = await query
                .OrderByDescending(account => account.Id)
                .Select(account => new AccountListItemViewModel
                {
                    Id = account.Id,
                    AccountNumber = account.AccountNumber,
                    OutstandingBalance = account.OutstandingBalance,
                    IsClosed = account.IsClosed,
                    OwnerName = $"{account.User.FirstName} {account.User.Surname}",
                    TransactionCount = account.Transactions.Count
                })
                .ToListAsync();

            return View(new AccountIndexViewModel
            {
                Heading = isAdmin ? "All betting accounts" : "My betting accounts",
                CanCreateAccounts = !isAdmin,
                Accounts = accounts
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(AccountCreateViewModel model)
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser is null)
            {
                return Challenge();
            }

            var targetUserId = User.IsInRole(RoleNames.Admin) && !string.IsNullOrWhiteSpace(model.UserId)
                ? model.UserId
                : currentUser.Id;

            var targetUser = await _userManager.FindByIdAsync(targetUserId);
            if (targetUser is null)
            {
                return NotFound();
            }

            var account = new BettingAccount
            {
                AccountNumber = await GenerateAccountNumberAsync(),
                UserId = targetUser.Id,
                IsClosed = false
            };

            _context.BettingAccounts.Add(account);
            await _context.SaveChangesAsync();

            TempData["StatusMessage"] = "Betting account created.";
            return RedirectToAction(nameof(Details), new { id = account.Id });
        }

        public async Task<IActionResult> Details(int id)
        {
            var account = await _context.BettingAccounts
                .AsNoTracking()
                .Include(item => item.User)
                .Include(item => item.Transactions)
                .FirstOrDefaultAsync(item => item.Id == id);

            if (account is null)
            {
                return NotFound();
            }

            if (!await CanAccessAccountAsync(account.UserId))
            {
                return Forbid();
            }

            var pageModel = new AccountDetailsPageViewModel
            {
                Account = new AccountEditViewModel
                {
                    Id = account.Id,
                    UserId = account.UserId,
                    AccountNumber = account.AccountNumber,
                    OutstandingBalance = account.OutstandingBalance,
                    IsClosed = account.IsClosed
                },
                UserFullName = $"{account.User.FirstName} {account.User.Surname}",
                UserIdNumber = account.User.IdNumber,
                Transactions = account.Transactions
                    .Where(transaction => transaction.Amount > 0)
                    .OrderByDescending(transaction => transaction.TransactionDate)
                    .ThenByDescending(transaction => transaction.CaptureDate)
                    .Select(transaction => new AccountTransactionViewModel
                    {
                        Id = transaction.Id,
                        AccountNumber = account.AccountNumber,
                        TransactionDate = transaction.TransactionDate,
                        CaptureDate = transaction.CaptureDate,
                        Amount = transaction.Amount
                    })
                    .ToList(),
                NewTransaction = new ViewModels.Transactions.TransactionCreateViewModel
                {
                    AccountId = account.Id,
                    TransactionDate = DateTime.Today
                }
            };

            // Load bets placed under this specific betting account
            pageModel.Bets = await _context.Bets
                .AsNoTracking()
                .Where(bet => bet.BettingAccountId == id)
                .OrderByDescending(bet => bet.PlacedAtUtc)
                .Select(bet => new UserBetViewModel
                {
                    Id = bet.Id,
                    AccountNumber = account.AccountNumber,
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
        public async Task<IActionResult> Details(int id, AccountEditViewModel model)
        {
            if (id != model.Id)
            {
                return BadRequest();
            }

            var account = await _context.BettingAccounts.FirstOrDefaultAsync(item => item.Id == id);
            if (account is null)
            {
                return NotFound();
            }

            if (!await CanAccessAccountAsync(account.UserId))
            {
                return Forbid();
            }

            // Business rule: cannot close an account that still has a non-zero outstanding balance.
            if (model.IsClosed && !account.IsClosed && account.OutstandingBalance != 0m)
            {
                TempData["ErrorMessage"] = $"This account cannot be closed because it has an outstanding balance of {account.OutstandingBalance:C}. " +
                    "The balance must be zero before the account can be closed.";
                return RedirectToAction(nameof(Details), new { id });
            }

            // Business rule: OutstandingBalance is never set from form data.
            // Only IsClosed is updated here; the balance is always calculated from transactions.
            account.IsClosed = model.IsClosed;
            await _context.SaveChangesAsync();

            TempData["StatusMessage"] = account.IsClosed
                ? "Account closed. Transactions are now read-only."
                : "Account reopened.";

            return RedirectToAction(nameof(Details), new { id });
        }

        private async Task<bool> CanAccessAccountAsync(string ownerUserId)
        {
            if (User.IsInRole(RoleNames.Admin))
            {
                return true;
            }

            var currentUser = await _userManager.GetUserAsync(User);
            return currentUser?.Id == ownerUserId;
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
    }
}
