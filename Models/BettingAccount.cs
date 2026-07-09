namespace BetManagementSystem.Models
{
    public class BettingAccount
    {
        public int Id { get; set; }
        public string AccountNumber { get; set; } = "";
        public decimal OutstandingBalance { get; private set; }
        public bool IsClosed { get; set; }

        public string UserId { get; set; } = "";
        public ApplicationUser User { get; set; } = null!;

        public ICollection<Transaction> Transactions { get; set; } = [];

        public void UpdateOutstandingBalance(decimal balance)
        {
            OutstandingBalance = balance;
        }
    }
}
