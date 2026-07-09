using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace BetManagementSystem.Models
{
    public class ApplicationUser : IdentityUser
    {
        [MaxLength(50)]
        public string FirstName { get; set; } = "";

        [MaxLength(50)]
        public string Surname { get; set; } = "";

        [MaxLength(200)]
        public string IdNumber { get; set; } = "";
        public ICollection<BettingAccount> Accounts { get; set; } = [];
    }
}
