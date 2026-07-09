using BetManagementSystem.Constants;
using BetManagementSystem.Data;
using BetManagementSystem.Models;
using BetManagementSystem.ViewModels.Transactions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BetManagementSystem.Controllers
{
    [Authorize]
    public class TransactionsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public TransactionsController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Create(int accountId)
        {
            var account = await LoadAccountAsync(accountId);
            if (account is null)
            {
                return NotFound();
            }

            if (!await CanAccessAccountAsync(account.UserId))
            {
                return Forbid();
            }

            if (account.IsClosed)
            {
                TempData["ErrorMessage"] = "Closed accounts cannot accept new transactions.";
                return RedirectToAction("Details", "BettingAccounts", new { id = accountId });
            }

            ViewData["AccountNumber"] = account.AccountNumber;
            ViewData["OwnerName"] = $"{account.User.FirstName} {account.User.Surname}";

            return View(new TransactionCreateViewModel
            {
                AccountId = accountId,
                TransactionDate = DateTime.Today
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Deposit([Bind(Prefix = "NewTransaction")] TransactionCreateViewModel model)
        {
            var account = await LoadAccountAsync(model.AccountId);
            if (account is null)
            {
                return NotFound();
            }

            if (!await CanAccessAccountAsync(account.UserId))
            {
                return Forbid();
            }

            if (account.IsClosed)
            {
                TempData["ErrorMessage"] = "Closed accounts cannot accept deposits.";
                return RedirectToAction("Details", "BettingAccounts", new { id = model.AccountId });
            }

            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Enter a valid deposit amount and date.";
                return RedirectToAction("Details", "BettingAccounts", new { id = model.AccountId });
            }

            var transaction = new Transaction
            {
                BettingAccountId = model.AccountId,
                UserId = account.UserId,
                TransactionDate = model.TransactionDate.Date,
                CaptureDate = DateTime.Now,
                Amount = Math.Abs(model.Amount)
            };

            _context.Transactions.Add(transaction);
            await _context.SaveChangesAsync();

            await RefreshOutstandingBalanceAsync(account.Id);

            TempData["StatusMessage"] = $"Deposit of {model.Amount:C} captured successfully.";
            return RedirectToAction("Details", "BettingAccounts", new { id = model.AccountId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TransactionCreateViewModel model)
        {
            var account = await LoadAccountAsync(model.AccountId);
            if (account is null)
            {
                return NotFound();
            }

            if (!await CanAccessAccountAsync(account.UserId))
            {
                return Forbid();
            }

            if (account.IsClosed)
            {
                TempData["ErrorMessage"] = "Closed accounts cannot accept new transactions.";
                return RedirectToAction("Details", "BettingAccounts", new { id = model.AccountId });
            }

            if (!ModelState.IsValid)
            {
                ViewData["AccountNumber"] = account.AccountNumber;
                ViewData["OwnerName"] = $"{account.User.FirstName} {account.User.Surname}";
                return View(model);
            }

            var transaction = new Transaction
            {
                BettingAccountId = model.AccountId,
                UserId = account.UserId,
                TransactionDate = model.TransactionDate.Date,
                CaptureDate = DateTime.Now,
                Amount = model.TransactionType == TransactionTypeViewModel.Debit
                    ? -Math.Abs(model.Amount)
                    : Math.Abs(model.Amount)
            };

            _context.Transactions.Add(transaction);
            await _context.SaveChangesAsync();

            await RefreshOutstandingBalanceAsync(account.Id);

            TempData["StatusMessage"] = "Transaction captured.";
            return RedirectToAction("Details", "BettingAccounts", new { id = model.AccountId });
        }

        [Authorize(Roles = RoleNames.Admin)]
        public async Task<IActionResult> Edit(int id)
        {
            var transaction = await _context.Transactions
                .AsNoTracking()
                .Include(item => item.BettingAccount)
                .ThenInclude(account => account.User)
                .FirstOrDefaultAsync(item => item.Id == id);

            if (transaction is null)
            {
                return NotFound();
            }

            if (!await CanAccessAccountAsync(transaction.BettingAccount.UserId))
            {
                return Forbid();
            }

            if (transaction.BettingAccount.IsClosed)
            {
                TempData["ErrorMessage"] = "Closed accounts cannot edit transactions.";
                return RedirectToAction("Details", "BettingAccounts", new { id = transaction.BettingAccountId });
            }

            ViewData["AccountNumber"] = transaction.BettingAccount.AccountNumber;
            ViewData["OwnerName"] = $"{transaction.BettingAccount.User.FirstName} {transaction.BettingAccount.User.Surname}";

            return View(new TransactionEditViewModel
            {
                Id = transaction.Id,
                AccountId = transaction.BettingAccountId,
                TransactionDate = transaction.TransactionDate,
                CaptureDate = transaction.CaptureDate,
                Amount = Math.Abs(transaction.Amount),
                TransactionType = transaction.Amount < 0 ? TransactionTypeViewModel.Debit : TransactionTypeViewModel.Credit
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = RoleNames.Admin)]
        public async Task<IActionResult> Edit(int id, TransactionEditViewModel model)
        {
            if (id != model.Id)
            {
                return BadRequest();
            }

            var transaction = await _context.Transactions
                .Include(item => item.BettingAccount)
                .ThenInclude(account => account.User)
                .FirstOrDefaultAsync(item => item.Id == id);

            if (transaction is null)
            {
                return NotFound();
            }

            if (!await CanAccessAccountAsync(transaction.BettingAccount.UserId))
            {
                return Forbid();
            }

            if (transaction.BettingAccount.IsClosed)
            {
                TempData["ErrorMessage"] = "Closed accounts cannot edit transactions.";
                return RedirectToAction("Details", "BettingAccounts", new { id = transaction.BettingAccountId });
            }

            if (!ModelState.IsValid)
            {
                ViewData["AccountNumber"] = transaction.BettingAccount.AccountNumber;
                ViewData["OwnerName"] = $"{transaction.BettingAccount.User.FirstName} {transaction.BettingAccount.User.Surname}";
                return View(model);
            }

            transaction.TransactionDate = model.TransactionDate.Date;
            transaction.CaptureDate = DateTime.Now;
            transaction.Amount = model.TransactionType == TransactionTypeViewModel.Debit
                ? -Math.Abs(model.Amount)
                : Math.Abs(model.Amount);

            await _context.SaveChangesAsync();
            await RefreshOutstandingBalanceAsync(transaction.BettingAccountId);

            TempData["StatusMessage"] = "Transaction updated.";
            return RedirectToAction("Details", "BettingAccounts", new { id = transaction.BettingAccountId });
        }

        private async Task<BettingAccount?> LoadAccountAsync(int accountId)
        {
            return await _context.BettingAccounts
                .Include(account => account.User)
                .FirstOrDefaultAsync(account => account.Id == accountId);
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
