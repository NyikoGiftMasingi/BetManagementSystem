using System.ComponentModel.DataAnnotations;

namespace BetManagementSystem.Models
{
    public class ContactViewModel
    {
        [Required(ErrorMessage = "Please enter your name.")]
        [StringLength(80, ErrorMessage = "Name must be 80 characters or fewer.")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter your email address.")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please choose a topic.")]
        public string Topic { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter a message.")]
        [StringLength(800, MinimumLength = 10, ErrorMessage = "Message must be between 10 and 800 characters.")]
        public string Message { get; set; } = string.Empty;
    }
}
