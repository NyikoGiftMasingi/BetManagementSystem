namespace BetManagementSystem.ViewModels.Accounts
{
    public class AccountIndexViewModel
    {
        public string Heading { get; set; } = string.Empty;

        public bool CanCreateAccounts { get; set; }

        public List<AccountListItemViewModel> Accounts { get; set; } = [];
    }
}
