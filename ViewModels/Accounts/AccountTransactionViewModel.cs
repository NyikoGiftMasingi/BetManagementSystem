namespace BetManagementSystem.ViewModels.Accounts
{
    public class AccountTransactionViewModel
    {
        public int Id { get; set; }

        public string AccountNumber { get; set; } = string.Empty;

        public DateTime TransactionDate { get; set; }

        public DateTime CaptureDate { get; set; }

        public decimal Amount { get; set; }

        public string TransactionType => Amount < 0 ? "Debit" : "Credit";
    }
}
