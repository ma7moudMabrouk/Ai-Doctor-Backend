using System.ComponentModel.DataAnnotations;

namespace MediAI.API.Core.Models
{
    public class Appointment
    {
        public int Id { get; set; }
        
        public Guid PatientId { get; set; }
        public Patient? Patient { get; set; }
        
        public Guid DoctorId { get; set; }
        public Doctor? Doctor { get; set; }
        
        [Required]
        public DateTime AppointmentDate { get; set; }
        
        [Required]
        public TimeSpan TimeSlot { get; set; }
        
        public string Notes { get; set; } = string.Empty;
        
        public AppointmentStatus Status { get; set; } = AppointmentStatus.Scheduled;
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }

    public enum AppointmentStatus
    {
        Scheduled,
        Completed,
        Cancelled
    }
}
