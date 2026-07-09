namespace BetManagementSystem.ViewModels.Accounts
{
    public class AccountEditViewModel
    {
        public int Id { get; set; }

        public string UserId { get; set; } = string.Empty;

        public string AccountNumber { get; set; } = string.Empty;

        public decimal OutstandingBalance { get; set; }

        public bool IsClosed { get; set; }
    }
}
