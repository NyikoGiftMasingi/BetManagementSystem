namespace BetManagementSystem.ViewModels.Users
{
    public class UserAccountViewModel
    {
        public int Id { get; set; }

        public string AccountNumber { get; set; } = string.Empty;

        public decimal OutstandingBalance { get; set; }

        public bool IsClosed { get; set; }

        public int TransactionCount { get; set; }
    }
}
