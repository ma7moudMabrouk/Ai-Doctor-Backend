namespace MediAI.API.Core.DTOs.Doctor
{
    public class DoctorListDto
    {
        public Guid Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Specialty { get; set; } = string.Empty;
        public double Rating { get; set; }
        public string ProfileImageUrl { get; set; } = string.Empty;
        public int ExperienceYears { get; set; }
    }

    public class DoctorDetailDto : DoctorListDto
    {
        public string Bio { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public List<DoctorAvailabilityDto> Availabilities { get; set; } = new List<DoctorAvailabilityDto>();
    }

    public class DoctorAvailabilityDto
    {
        public int Id { get; set; }
        public int DayOfWeek { get; set; }
        public string StartTime { get; set; } = string.Empty;
        public string EndTime { get; set; } = string.Empty;
    }
}
