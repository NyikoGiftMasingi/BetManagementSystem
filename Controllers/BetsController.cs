using System.Text.Json;
using BetManagementSystem.Data;
using BetManagementSystem.Models;
using BetManagementSystem.ViewModels.Bets;
using BetManagementSystem.ViewModels.Home;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BetManagementSystem.Controllers
{
    [Authorize]
    public class BetsController : Controller
    {
        private static readonly HashSet<string> AllowedSports = ["Soccer", "Rugby", "Cricket"];
        private static readonly HashSet<string> AllowedCategories = ["Live", "Upcoming", "Highlights"];

        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public BetsController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Place([FromBody] PlaceBetRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new { message = "Enter a valid stake, betting account, and at least one selection." });
            }

            var user = await _userManager.GetUserAsync(User);
            if (user is null)
            {
                return Unauthorized();
            }

            var account = await _context.BettingAccounts
                .Include(item => item.Transactions)
                .FirstOrDefaultAsync(item => item.Id == request.BettingAccountId && item.UserId == user.Id);

            if (account is null)
            {
                return BadRequest(new { message = "Select one of your betting accounts before placing a bet." });
            }

            if (account.IsClosed)
            {
                return BadRequest(new { message = "This betting account is closed." });
            }

            if (request.Selections.Any(selection => !AllowedSports.Contains(selection.Sport) || !AllowedCategories.Contains(selection.Category)))
            {
                return BadRequest(new { message = "Only soccer, rugby, and cricket selections from live, upcoming, or highlights are supported right now." });
            }

            var totalOdds = request.Selections.Aggregate(1m, (current, selection) => current * selection.Odds);
            var stake = decimal.Round(request.Stake, 2);
            var potentialPayout = decimal.Round(stake * totalOdds, 2);

            if (account.OutstandingBalance < stake)
            {
                return BadRequest(new { message = "Insufficient balance in the selected betting account." });
            }

            var selections = request.Selections.Select(selection => new HomeBetSelectionViewModel
            {
                Category = selection.Category,
                Sport = selection.Sport,
                Fixture = selection.Fixture,
                Pick = selection.Pick,
                Odds = selection.Odds
            }).ToList();

            var bet = new Bet
            {
                UserId = user.Id,
                BettingAccountId = account.Id,
                PlacedAtUtc = DateTime.UtcNow,
                Stake = stake,
                TotalOdds = decimal.Round(totalOdds, 2),
                PotentialPayout = potentialPayout,
                Summary = string.Join(", ", selections.Select(selection => selection.Fixture).Distinct()),
                SelectionsJson = JsonSerializer.Serialize(selections)
            };

            var transaction = new Transaction
            {
                UserId = user.Id,
                BettingAccountId = account.Id,
                TransactionDate = DateTime.Today,
                CaptureDate = DateTime.Now,
                Amount = -stake
            };

            _context.Bets.Add(bet);
            _context.Transactions.Add(transaction);
            await _context.SaveChangesAsync();

            await RefreshOutstandingBalanceAsync(account);

            return Json(new
            {
                message = "Bet Placed Successfully",
                balance = account.OutstandingBalance,
                bet = new
                {
                    id = bet.Id,
                    bettingAccountId = bet.BettingAccountId,
                    accountNumber = account.AccountNumber,
                    summary = bet.Summary,
                    placedAtUtc = bet.PlacedAtUtc,
                    stake = bet.Stake,
                    totalOdds = bet.TotalOdds,
                    potentialPayout = bet.PotentialPayout,
                    selections
                }
            });
        }

        private async Task RefreshOutstandingBalanceAsync(BettingAccount account)
        {
            // Reload transactions fresh from DB to get accurate sum
            var transactionSum = await _context.Transactions
                .Where(t => t.BettingAccountId == account.Id)
                .SumAsync(t => t.Amount);

            account.UpdateOutstandingBalance(transactionSum);
            await _context.SaveChangesAsync();
        }
    }
}
