namespace BetManagementSystem.ViewModels.Users
{
    public class UserSummaryViewModel
    {
        public string Id { get; set; } = string.Empty;

        public string IdNumber { get; set; } = string.Empty;

        public string FirstName { get; set; } = string.Empty;

        public string Surname { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public int AccountCount { get; set; }

        public bool IsAdmin { get; set; }

        public bool CanEdit { get; set; } = true;
    }
}
