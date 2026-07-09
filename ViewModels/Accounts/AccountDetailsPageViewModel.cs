using BetManagementSystem.ViewModels.Bets;
using BetManagementSystem.ViewModels.Transactions;

namespace BetManagementSystem.ViewModels.Accounts
{
    public class AccountDetailsPageViewModel
    {
        public AccountEditViewModel Account { get; set; } = new();

        public string UserFullName { get; set; } = string.Empty;

        public string UserIdNumber { get; set; } = string.Empty;

        public List<AccountTransactionViewModel> Transactions { get; set; } = [];

        public List<UserBetViewModel> Bets { get; set; } = [];

        public bool CanEditTransactions => !Account.IsClosed;

        public TransactionCreateViewModel NewTransaction { get; set; } = new()
        {
            TransactionDate = DateTime.Today
        };
    }
}
