using System.ComponentModel.DataAnnotations;

namespace MediAI.API.Core.Models
{
    public class AppUser
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        
        [Required]
        [MaxLength(100)]
        public string FullName { get; set; } = string.Empty;
        
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
        
        [Required]
        public string PasswordHash { get; set; } = string.Empty;
        
        public string PhoneNumber { get; set; } = string.Empty;
        
        public int Age { get; set; }
        
        public string Gender { get; set; } = string.Empty;
        
        [Required]
        public string Role { get; set; } = "Patient"; // "Patient", "Doctor", "Admin"
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
