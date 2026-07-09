using System.ComponentModel.DataAnnotations;

namespace BetManagementSystem.ViewModels.Users
{
    public class UserCreateViewModel
    {
        [Required]
        [StringLength(13)]
        [Display(Name = "ID Number")]
        public string IdNumber { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        [Display(Name = "First Name")]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Surname { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [StringLength(100, MinimumLength = 6)]
        [DataType(DataType.Password)]
        [Display(Name = "Temporary Password")]
        public string Password { get; set; } = string.Empty;

        [Display(Name = "Create as admin")]
        public bool IsAdmin { get; set; }

        [Range(typeof(decimal), "0", "999999999", ParseLimitsInInvariantCulture = true, ConvertValueInInvariantCulture = true)]
        [Display(Name = "Initial Deposit Amount")]
        public decimal? InitialDepositAmount { get; set; }
    }
}
