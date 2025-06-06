using System.ComponentModel.DataAnnotations;

namespace TicketTracker.Models
{
    public class UserDetails
    {
        public int Id { get; set; }

        [Required]
        public string? UserId { get; set; }

        [Required]
        [StringLength(100, ErrorMessage = "Name can't be longer than 100 characters.")]
        public string? Name { get; set; }

        [Range(0, 100, ErrorMessage = "Age must be between 0 and 100.")]
        public int Age { get; set; }

        [Required]
        [EmailAddress(ErrorMessage = "Invalid Email Address")]
        public string? Email { get; set; }

        [Required]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be at least 6 characters long.")]
        public string? Password { get; set; }

        [Required]
        [Phone(ErrorMessage = "Invalid phone number format.")]
        public string? PhoneNumber { get; set; }
        [Required]
        [StringLength(200, ErrorMessage = "Address can't be longer than 200 characters.")]
        public string? Address { get; set; }

        [Required]
        public string? Roleid { get; set; }

        public bool? IsDeleted { get; set; } = null;







    }
}
