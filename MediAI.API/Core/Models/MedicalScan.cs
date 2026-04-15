using System.ComponentModel.DataAnnotations;

namespace MediAI.API.Core.Models
{
    public class MedicalScan
    {
        public int Id { get; set; }
        
        public Guid PatientId { get; set; }
        public Patient? Patient { get; set; }
        
        [Required]
        public string ScanType { get; set; } = string.Empty; // X-Ray, BloodSugar, etc.
        
        [Required]
        public string FilePath { get; set; } = string.Empty;
        
        public string FileName { get; set; } = string.Empty;
        
        public string AIResult { get; set; } = string.Empty; // JSON representation of AI findings
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
