namespace BetManagementSystem.ViewModels.Bets
{
    public class UserBetViewModel
    {
        public int Id { get; set; }

        public string AccountNumber { get; set; } = string.Empty;

        public DateTime PlacedAtUtc { get; set; }

        public decimal Stake { get; set; }

        public decimal TotalOdds { get; set; }

        public decimal PotentialPayout { get; set; }

        /// <summary>
        /// A human-readable summary of the fixtures included in this bet.
        /// </summary>
        public string Summary { get; set; } = string.Empty;
    }
}
