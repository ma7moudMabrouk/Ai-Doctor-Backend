using MediAI.API.Core.Models;

namespace MediAI.API.Core.Interfaces
{
    public interface IAuthService
    {
        Task<AppUser?> AuthenticateAsync(string email, string password);
        Task<AppUser?> RegisterPatientAsync(Patient patient, string password);
        Task<AppUser?> RegisterDoctorAsync(Doctor doctor, string password);
        string GenerateJwtToken(AppUser user);
    }
}
