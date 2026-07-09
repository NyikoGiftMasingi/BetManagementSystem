namespace BetManagementSystem.ViewModels.Users
{
    public class UserListViewModel
    {
        public List<UserSummaryViewModel> Users { get; set; } = [];

        public string? SearchTerm { get; set; }

        public int CurrentPage { get; set; }

        public int TotalPages { get; set; }

        public int TotalRecords { get; set; }

        public bool HasPreviousPage => CurrentPage > 1;

        public bool HasNextPage => CurrentPage < TotalPages;
    }
}
