using BetManagementSystem.ViewModels.Accounts;
using BetManagementSystem.ViewModels.Bets;

namespace BetManagementSystem.ViewModels.Users
{
    public class UserDetailsPageViewModel
    {
        public UserEditViewModel User { get; set; } = new();

        public List<UserAccountViewModel> Accounts { get; set; } = [];

        public List<AccountTransactionViewModel> Transactions { get; set; } = [];

        public List<UserBetViewModel> Bets { get; set; } = [];

        public bool IsAdmin { get; set; }

        public bool CanEdit { get; set; } = true;

        /// <summary>
        /// A user may only be deleted when they have no accounts at all,
        /// or every linked account is closed, AND the current user has permission to edit them.
        /// </summary>
        public bool CanDelete => (Accounts.Count == 0 || Accounts.All(a => a.IsClosed)) && CanEdit;
    }
}
