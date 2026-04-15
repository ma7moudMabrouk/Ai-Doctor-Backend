using MediAI.API.Core.Models;

namespace MediAI.API.Core.Interfaces
{
    public interface IDoctorService
    {
        Task<IEnumerable<Doctor>> GetAllDoctorsAsync(string? specialty, string? search);
        Task<Doctor?> GetDoctorByIdAsync(Guid id);
        Task<IEnumerable<DoctorAvailability>> GetDoctorAvailabilityAsync(Guid doctorId);
    }
}
