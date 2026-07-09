using BetManagementSystem.ViewModels.Accounts;

namespace BetManagementSystem.ViewModels.Users
{
    public class UserDetailsViewModel
    {
        public string Id { get; set; } = string.Empty;

        public string IdNumber { get; set; } = string.Empty;

        public string FirstName { get; set; } = string.Empty;

        public string Surname { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public List<UserAccountViewModel> Accounts { get; set; } = [];

        public List<AccountTransactionViewModel> Transactions { get; set; } = [];
    }
}
