namespace MediAI.API.Core.Models
{
    public class Patient : AppUser
    {
        public string MedicalHistory { get; set; } = string.Empty;
        
        // Navigation properties
        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
        public ICollection<MedicalScan> MedicalScans { get; set; } = new List<MedicalScan>();
    }
}
