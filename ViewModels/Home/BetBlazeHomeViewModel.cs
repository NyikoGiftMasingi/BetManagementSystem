namespace BetManagementSystem.ViewModels.Home
{
    public class BetBlazeHomeViewModel
    {
        public bool IsAuthenticated { get; set; }
        public bool CanPlaceBets => IsAuthenticated && Accounts.Count > 0;
        public List<HomeSportViewModel> Sports { get; set; } = [];
        public List<HomeMarketViewModel> FeaturedMatches { get; set; } = [];
        public List<HomeMarketViewModel> Markets { get; set; } = [];
        public List<HomeGameViewModel> Games { get; set; } = [];
        public List<HomeBettingAccountViewModel> Accounts { get; set; } = [];
        public List<HomeBetViewModel> CurrentBets { get; set; } = [];
        public List<HomeBetViewModel> PreviousBets { get; set; } = [];
    }

    public class HomeSportViewModel
    {
        public string Name { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public int Count { get; set; }
    }

    public class HomeMarketViewModel
    {
        public string MarketId { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string Sport { get; set; } = string.Empty;
        public string League { get; set; } = string.Empty;
        public string Home { get; set; } = string.Empty;
        public string Away { get; set; } = string.Empty;
        public string TimeLabel { get; set; } = string.Empty;
        public string StateLabel { get; set; } = string.Empty;
        public string ScoreLabel { get; set; } = string.Empty;
        public string TrendLabel { get; set; } = string.Empty;
        public List<HomeOddsOptionViewModel> Odds { get; set; } = [];
    }

    public class HomeOddsOptionViewModel
    {
        public string Label { get; set; } = string.Empty;
        public decimal Price { get; set; }
    }

    public class HomeGameViewModel
    {
        public string Name { get; set; } = string.Empty;
        public string Tag { get; set; } = string.Empty;
        public string Tone { get; set; } = string.Empty;
    }

    public class HomeBettingAccountViewModel
    {
        public int Id { get; set; }
        public string AccountNumber { get; set; } = string.Empty;
        public decimal OutstandingBalance { get; set; }
        public bool IsClosed { get; set; }
    }

    public class HomeBetViewModel
    {
        public int Id { get; set; }
        public int BettingAccountId { get; set; }
        public string AccountNumber { get; set; } = string.Empty;
        public string Summary { get; set; } = string.Empty;
        public DateTime PlacedAtUtc { get; set; }
        public decimal Stake { get; set; }
        public decimal TotalOdds { get; set; }
        public decimal PotentialPayout { get; set; }
        public List<HomeBetSelectionViewModel> Selections { get; set; } = [];
    }

    public class HomeBetSelectionViewModel
    {
        public string Category { get; set; } = string.Empty;
        public string Sport { get; set; } = string.Empty;
        public string Fixture { get; set; } = string.Empty;
        public string Pick { get; set; } = string.Empty;
        public decimal Odds { get; set; }
    }
}
