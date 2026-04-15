using MediAI.API.Core.Models;

namespace MediAI.API.Core.Interfaces
{
    public interface IMedicalScanService
    {
        Task<IEnumerable<MedicalScan>> GetPatientScansAsync(Guid patientId);
        Task<MedicalScan?> GetScanByIdAsync(int id);
        Task<MedicalScan> ProcessAndSaveScanAsync(Guid patientId, string scanType, IFormFile file);
    }
}
