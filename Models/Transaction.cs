namespace BetManagementSystem.Models
{
    public class Transaction
    {
        public int Id { get; set; }
        public string UserId { get; set; } = "";
        public DateTime TransactionDate { get; set; }
        public DateTime CaptureDate { get; set; }
        public decimal Amount { get; set; }
        public int BettingAccountId { get; set; }
        public BettingAccount BettingAccount { get; set; } = null!;
        public ApplicationUser User { get; set; } = null!;
    }
}
