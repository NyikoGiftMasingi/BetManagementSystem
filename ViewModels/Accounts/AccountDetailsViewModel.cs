namespace BetManagementSystem.ViewModels.Accounts
{
    public class AccountDetailsViewModel
    {
        public int Id { get; set; }

        public string UserId { get; set; } = string.Empty;

        public string AccountNumber { get; set; } = string.Empty;

        public decimal OutstandingBalance { get; set; }

        public bool IsClosed { get; set; }

        public string UserFullName { get; set; } = string.Empty;

        public string UserIdNumber { get; set; } = string.Empty;

        public List<AccountTransactionViewModel> Transactions { get; set; } = [];
    }
}
