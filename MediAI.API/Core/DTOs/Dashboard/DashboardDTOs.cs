namespace MediAI.API.Core.DTOs.Dashboard
{
    public class PatientStatsDto
    {
        public int TotalAppointments { get; set; }
        public int UpcomingAppointments { get; set; }
        public int TotalScans { get; set; }
        public int UnreadMessages { get; set; }
    }
}
