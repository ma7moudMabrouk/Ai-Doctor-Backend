using System.ComponentModel.DataAnnotations;

namespace MediAI.API.Core.Models
{
    public class ChatMessage
    {
        public int Id { get; set; }
        
        public Guid SenderId { get; set; }
        public AppUser? Sender { get; set; }
        
        public Guid ReceiverId { get; set; }
        public AppUser? Receiver { get; set; }
        
        [Required]
        public string Content { get; set; } = string.Empty;
        
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
        
        public bool IsRead { get; set; } = false;
    }
}
