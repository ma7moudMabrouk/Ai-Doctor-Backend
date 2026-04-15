using MediAI.API.Core.Interfaces;
using MediAI.API.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace MediAI.API.Infrastructure.Services
{
    public class DoctorService : IDoctorService
    {
        private readonly IRepository<Doctor> _doctorRepository;
        private readonly IRepository<DoctorAvailability> _availabilityRepository;

        public DoctorService(IRepository<Doctor> doctorRepository, IRepository<DoctorAvailability> availabilityRepository)
        {
            _doctorRepository = doctorRepository;
            _availabilityRepository = availabilityRepository;
        }

        public async Task<IEnumerable<Doctor>> GetAllDoctorsAsync(string? specialty, string? search)
        {
            var doctors = await _doctorRepository.GetAllAsync();
            
            if (!string.IsNullOrEmpty(specialty))
                doctors = doctors.Where(d => d.Specialty.Contains(specialty, StringComparison.OrdinalIgnoreCase));
                
            if (!string.IsNullOrEmpty(search))
                doctors = doctors.Where(d => d.FullName.Contains(search, StringComparison.OrdinalIgnoreCase));
                
            return doctors;
        }

        public async Task<Doctor?> GetDoctorByIdAsync(Guid id)
        {
            return await _doctorRepository.GetByIdAsync(id);
        }

        public async Task<IEnumerable<DoctorAvailability>> GetDoctorAvailabilityAsync(Guid doctorId)
        {
            return await _availabilityRepository.FindAsync(a => a.DoctorId == doctorId);
        }
    }
}
