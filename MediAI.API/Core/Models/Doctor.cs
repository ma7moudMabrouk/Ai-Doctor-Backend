namespace MediAI.API.Core.Models
{
    public class Doctor : AppUser
    {
        public string Specialty { get; set; } = string.Empty;
        
        public int ExperienceYears { get; set; }
        
        public double Rating { get; set; } = 0.0;
        
        public string Bio { get; set; } = string.Empty;
        
        public string ProfileImageUrl { get; set; } = string.Empty;
        
        // Navigation properties
        public ICollection<DoctorAvailability> Availabilities { get; set; } = new List<DoctorAvailability>();
        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    }

    public class DoctorAvailability
    {
        public int Id { get; set; }
        public Guid DoctorId { get; set; }
        public Doctor? Doctor { get; set; }
        public DayOfWeek DayOfWeek { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
    }
}
