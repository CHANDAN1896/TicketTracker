using System.ComponentModel.DataAnnotations;

namespace TicketTracker.Models
{
    public class UserRoles
    {
        public int? Id { get; set; }

        [Required]
        [StringLength(20)]
        public string? Role { get; set; }

        public bool? IsDeleted { get; set; } = null;
    }
}
