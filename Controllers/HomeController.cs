using System.Diagnostics;
using System.Text.Json;
using BetManagementSystem.Data;
using BetManagementSystem.Models;
using BetManagementSystem.ViewModels.Home;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BetManagementSystem.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public HomeController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var model = new BetBlazeHomeViewModel
            {
                Sports = BuildSports(),
                FeaturedMatches = BuildFeaturedMatches(),
                Markets = BuildMarkets(),
                Games = BuildGames()
            };

            var user = await _userManager.GetUserAsync(User);
            if (user is not null)
            {
                model.IsAuthenticated = true;
                model.Accounts = await _context.BettingAccounts
                    .AsNoTracking()
                    .Where(account => account.UserId == user.Id)
                    .OrderBy(account => account.AccountNumber)
                    .Select(account => new HomeBettingAccountViewModel
                    {
                        Id = account.Id,
                        AccountNumber = account.AccountNumber,
                        OutstandingBalance = account.OutstandingBalance,
                        IsClosed = account.IsClosed
                    })
                    .ToListAsync();

                var placedThreshold = DateTime.UtcNow.AddMinutes(-5);
                var bets = await _context.Bets
                    .AsNoTracking()
                    .Include(bet => bet.BettingAccount)
                    .Where(bet => bet.UserId == user.Id)
                    .OrderByDescending(bet => bet.PlacedAtUtc)
                    .Take(20)
                    .ToListAsync();

                foreach (var bet in bets)
                {
                    var mappedBet = new HomeBetViewModel
                    {
                        Id = bet.Id,
                        BettingAccountId = bet.BettingAccountId,
                        AccountNumber = bet.BettingAccount.AccountNumber,
                        Summary = bet.Summary,
                        PlacedAtUtc = bet.PlacedAtUtc,
                        Stake = bet.Stake,
                        TotalOdds = bet.TotalOdds,
                        PotentialPayout = bet.PotentialPayout,
                        Selections = DeserializeSelections(bet.SelectionsJson)
                    };

                    if (bet.PlacedAtUtc >= placedThreshold)
                    {
                        model.CurrentBets.Add(mappedBet);
                    }
                    else
                    {
                        model.PreviousBets.Add(mappedBet);
                    }
                }
            }

            return View(model);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [Authorize(Roles = "Admin")]
        public IActionResult Users()
        {
            return View();
        }

        [Authorize(Roles = "Admin")]
        public IActionResult AdminDashboard()
        {
            return View();
        }

        [Authorize]
        public IActionResult UserDashboard()
        {
            return View();
        }

        public IActionResult About()
        {
            return View();
        }

        public IActionResult Contact()
        {
            return View(new ContactViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Contact(ContactViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            TempData["ContactMessage"] = "Thanks for reaching out. The BetBlaze support desk has received your message and will respond within one business day.";
            return RedirectToAction(nameof(Contact));
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        private static List<HomeSportViewModel> BuildSports()
        {
            return
            [
                new() { Name = "Soccer", Count = 148, Code = "SC" },
                new() { Name = "Rugby", Count = 42, Code = "RG" },
                new() { Name = "Cricket", Count = 36, Code = "CK" }
            ];
        }

        private static List<HomeMarketViewModel> BuildFeaturedMatches()
        {
            return
            [
                new()
                {
                    MarketId = "soc-up-001",
                    Category = "Upcoming",
                    Sport = "Soccer",
                    League = "Premier League",
                    Home = "Cape City FC",
                    Away = "Durban United",
                    TimeLabel = "Today 18:30",
                    StateLabel = "Pre-match",
                    ScoreLabel = "-",
                    TrendLabel = "+14 markets",
                    Odds =
                    [
                        new() { Label = "1", Price = 1.84m },
                        new() { Label = "X", Price = 3.25m },
                        new() { Label = "2", Price = 4.10m }
                    ]
                },
                new()
                {
                    MarketId = "rug-hi-001",
                    Category = "Highlights",
                    Sport = "Rugby",
                    League = "Super Rugby",
                    Home = "Sharks",
                    Away = "Bulls",
                    TimeLabel = "Tomorrow 15:00",
                    StateLabel = "Featured",
                    ScoreLabel = "-",
                    TrendLabel = "+11 markets",
                    Odds =
                    [
                        new() { Label = "1", Price = 1.72m },
                        new() { Label = "X", Price = 18.00m },
                        new() { Label = "2", Price = 2.28m }
                    ]
                },
                new()
                {
                    MarketId = "cri-up-001",
                    Category = "Upcoming",
                    Sport = "Cricket",
                    League = "One Day Series",
                    Home = "Nepal",
                    Away = "USA",
                    TimeLabel = "Today 21:00",
                    StateLabel = "Pre-match",
                    ScoreLabel = "-",
                    TrendLabel = "+9 markets",
                    Odds =
                    [
                        new() { Label = "1", Price = 1.95m },
                        new() { Label = "X", Price = 7.20m },
                        new() { Label = "2", Price = 2.40m }
                    ]
                }
            ];
        }

        private static List<HomeMarketViewModel> BuildMarkets()
        {
            return
            [
                new()
                {
                    MarketId = "soc-up-wc01",
                    Category = "Upcoming",
                    Sport = "Soccer",
                    League = "World Cup",
                    Home = "France",
                    Away = "Argentina",
                    TimeLabel = "Tomorrow 20:00",
                    StateLabel = "Upcoming",
                    ScoreLabel = "-",
                    TrendLabel = "+25 markets",
                    Odds =
                    [
                        new() { Label = "1", Price = 2.15m },
                        new() { Label = "X", Price = 3.10m },
                        new() { Label = "2", Price = 3.30m }
                    ]
                },
                new()
                {
                    MarketId = "soc-up-wc02",
                    Category = "Upcoming",
                    Sport = "Soccer",
                    League = "World Cup",
                    Home = "Brazil",
                    Away = "Germany",
                    TimeLabel = "In 2 days 18:00",
                    StateLabel = "Upcoming",
                    ScoreLabel = "-",
                    TrendLabel = "+30 markets",
                    Odds =
                    [
                        new() { Label = "1", Price = 1.90m },
                        new() { Label = "X", Price = 3.40m },
                        new() { Label = "2", Price = 3.75m }
                    ]
                },
                new()
                {
                    MarketId = "soc-up-wc03",
                    Category = "Upcoming",
                    Sport = "Soccer",
                    League = "World Cup",
                    Home = "England",
                    Away = "Senegal",
                    TimeLabel = "In 3 days 20:00",
                    StateLabel = "Upcoming",
                    ScoreLabel = "-",
                    TrendLabel = "+20 markets",
                    Odds =
                    [
                        new() { Label = "1", Price = 1.65m },
                        new() { Label = "X", Price = 3.50m },
                        new() { Label = "2", Price = 5.25m }
                    ]
                },
                new()
                {
                    MarketId = "rug-up-rg01",
                    Category = "Upcoming",
                    Sport = "Rugby",
                    League = "Rugby Championship",
                    Home = "New Zealand",
                    Away = "South Africa",
                    TimeLabel = "Tomorrow 17:00",
                    StateLabel = "Upcoming",
                    ScoreLabel = "-",
                    TrendLabel = "+15 markets",
                    Odds =
                    [
                        new() { Label = "1", Price = 1.95m },
                        new() { Label = "X", Price = 20.00m },
                        new() { Label = "2", Price = 1.95m }
                    ]
                },
                new()
                {
                    MarketId = "rug-up-rg02",
                    Category = "Upcoming",
                    Sport = "Rugby",
                    League = "Six Nations",
                    Home = "France",
                    Away = "Ireland",
                    TimeLabel = "In 2 days 16:00",
                    StateLabel = "Upcoming",
                    ScoreLabel = "-",
                    TrendLabel = "+12 markets",
                    Odds =
                    [
                        new() { Label = "1", Price = 1.80m },
                        new() { Label = "X", Price = 19.00m },
                        new() { Label = "2", Price = 2.10m }
                    ]
                },
                new()
                {
                    MarketId = "rug-up-rg03",
                    Category = "Upcoming",
                    Sport = "Rugby",
                    League = "International Test",
                    Home = "Australia",
                    Away = "England",
                    TimeLabel = "In 4 days 12:00",
                    StateLabel = "Upcoming",
                    ScoreLabel = "-",
                    TrendLabel = "+10 markets",
                    Odds =
                    [
                        new() { Label = "1", Price = 2.20m },
                        new() { Label = "X", Price = 18.00m },
                        new() { Label = "2", Price = 1.75m }
                    ]
                },
                new()
                {
                    MarketId = "soc-hi-001",
                    Category = "Highlights",
                    Sport = "Soccer",
                    League = "Champions Cup",
                    Home = "Madrid Norte",
                    Away = "London Royals",
                    TimeLabel = "Tonight 21:00",
                    StateLabel = "Highlight",
                    ScoreLabel = "-",
                    TrendLabel = "+17 markets",
                    Odds =
                    [
                        new() { Label = "1", Price = 2.05m },
                        new() { Label = "X", Price = 3.10m },
                        new() { Label = "2", Price = 3.60m }
                    ]
                },
                new()
                {
                    MarketId = "cri-hi-001",
                    Category = "Highlights",
                    Sport = "Cricket",
                    League = "T20 Showcase",
                    Home = "Jozi Kings",
                    Away = "Durban Smash",
                    TimeLabel = "Tonight 19:30",
                    StateLabel = "Highlight",
                    ScoreLabel = "-",
                    TrendLabel = "+10 markets",
                    Odds =
                    [
                        new() { Label = "1", Price = 1.67m },
                        new() { Label = "X", Price = 9.80m },
                        new() { Label = "2", Price = 2.55m }
                    ]
                }
            ];
        }

        private static List<HomeGameViewModel> BuildGames()
        {
            return
            [
                new() { Name = "Blaze Spin", Tag = "Hot", Tone = "sunrise" },
                new() { Name = "Aviator Rush", Tag = "Live", Tone = "sky" },
                new() { Name = "Lucky Millions", Tag = "JP", Tone = "electric" },
                new() { Name = "Turbo Dice", Tag = "New", Tone = "lime" }
            ];
        }

        private static List<HomeBetSelectionViewModel> DeserializeSelections(string json)
        {
            return JsonSerializer.Deserialize<List<HomeBetSelectionViewModel>>(json) ?? [];
        }
    }
}
