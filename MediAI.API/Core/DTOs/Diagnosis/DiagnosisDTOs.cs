using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace MediAI.API.Core.DTOs.Diagnosis
{
    public class ScanUploadDto
    {
        [Required]
        public string ScanType { get; set; } = string.Empty;
        
        [Required]
        public IFormFile? File { get; set; }
    }

    public class ScanResultDto
    {
        public int Id { get; set; }
        public string ScanType { get; set; } = string.Empty;
        public string FileName { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty;
        public string AIResult { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
}
