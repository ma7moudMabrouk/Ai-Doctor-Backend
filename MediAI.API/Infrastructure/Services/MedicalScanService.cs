using MediAI.API.Core.Interfaces;
using MediAI.API.Core.Models;
using System.Text.Json;

namespace MediAI.API.Infrastructure.Services
{
    public class MedicalScanService : IMedicalScanService
    {
        private readonly IRepository<MedicalScan> _scanRepository;
        private readonly IWebHostEnvironment _env;

        public MedicalScanService(IRepository<MedicalScan> scanRepository, IWebHostEnvironment env)
        {
            _scanRepository = scanRepository;
            _env = env;
        }

        public async Task<IEnumerable<MedicalScan>> GetPatientScansAsync(Guid patientId)
        {
            return await _scanRepository.FindAsync(s => s.PatientId == patientId);
        }

        public async Task<MedicalScan?> GetScanByIdAsync(int id)
        {
            return await _scanRepository.GetByIdAsync(id);
        }

        public async Task<MedicalScan> ProcessAndSaveScanAsync(Guid patientId, string scanType, IFormFile file)
        {
            var uploadsFolder = Path.Combine(_env.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot"), "uploads");
            if (!Directory.Exists(uploadsFolder))
                Directory.CreateDirectory(uploadsFolder);

            var uniqueFileName = Guid.NewGuid().ToString() + "_" + file.FileName;
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(fileStream);
            }

            // Mock AI result for demonstration
            var mockAiResult = new {
                Diagnosis = "Preliminary analysis indicates normal findings.",
                Confidence = "92%",
                Recommendations = "Consult a specialist for a detailed review."
            };

            var scan = new MedicalScan
            {
                PatientId = patientId,
                ScanType = scanType,
                FileName = uniqueFileName,
                FilePath = $"/uploads/{uniqueFileName}",
                AIResult = JsonSerializer.Serialize(mockAiResult)
            };

            await _scanRepository.AddAsync(scan);
            await _scanRepository.SaveChangesAsync();

            return scan;
        }
    }
}
