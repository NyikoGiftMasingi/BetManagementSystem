using System.ComponentModel.DataAnnotations;

namespace BetManagementSystem.ViewModels.Bets
{
    public class PlaceBetRequest
    {
        [Required]
        public int BettingAccountId { get; set; }

        [Required]
        [Range(typeof(decimal), "0.01", "999999999", ParseLimitsInInvariantCulture = true, ConvertValueInInvariantCulture = true)]
        public decimal Stake { get; set; }

        [Required]
        [MinLength(1)]
        public List<PlaceBetSelectionRequest> Selections { get; set; } = [];
    }

    public class PlaceBetSelectionRequest
    {
        [Required]
        public string Category { get; set; } = string.Empty;

        [Required]
        public string Sport { get; set; } = string.Empty;

        [Required]
        public string Fixture { get; set; } = string.Empty;

        [Required]
        public string Pick { get; set; } = string.Empty;

        [Range(typeof(decimal), "1.01", "999999999", ParseLimitsInInvariantCulture = true, ConvertValueInInvariantCulture = true)]
        public decimal Odds { get; set; }
    }
}
