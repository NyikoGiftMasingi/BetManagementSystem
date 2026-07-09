namespace BetManagementSystem.Models
{
    public class Bet
    {
        public int Id { get; set; }
        public string UserId { get; set; } = "";
        public ApplicationUser User { get; set; } = null!;
        public int BettingAccountId { get; set; }
        public BettingAccount BettingAccount { get; set; } = null!;
        public DateTime PlacedAtUtc { get; set; }
        public decimal Stake { get; set; }
        public decimal TotalOdds { get; set; }
        public decimal PotentialPayout { get; set; }
        public string Summary { get; set; } = "";
        public string SelectionsJson { get; set; } = "[]";
    }
}
