namespace BetManagementSystem.ViewModels.Accounts
{
    public class AccountListItemViewModel
    {
        public int Id { get; set; }

        public string AccountNumber { get; set; } = string.Empty;

        public decimal OutstandingBalance { get; set; }

        public bool IsClosed { get; set; }

        public string OwnerName { get; set; } = string.Empty;

        public int TransactionCount { get; set; }
    }
}
