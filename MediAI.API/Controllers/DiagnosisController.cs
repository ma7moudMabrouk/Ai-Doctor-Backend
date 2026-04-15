using AutoMapper;
using MediAI.API.Core.DTOs.Diagnosis;
using MediAI.API.Core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace MediAI.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Patient")]
    public class DiagnosisController : ControllerBase
    {
        private readonly IMedicalScanService _scanService;
        private readonly IMapper _mapper;

        public DiagnosisController(IMedicalScanService scanService, IMapper mapper)
        {
            _scanService = scanService;
            _mapper = mapper;
        }

        [HttpPost("analyze")]
        public async Task<IActionResult> AnalyzeScan([FromForm] ScanUploadDto dto)
        {
            if (dto.File == null || dto.File.Length == 0)
                return BadRequest("No file uploaded.");

            var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            
            var scan = await _scanService.ProcessAndSaveScanAsync(userId, dto.ScanType, dto.File);
            
            return Ok(_mapper.Map<ScanResultDto>(scan));
        }

        [HttpGet("my")]
        public async Task<IActionResult> GetMyScans()
        {
            var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var scans = await _scanService.GetPatientScansAsync(userId);
            
            return Ok(_mapper.Map<IEnumerable<ScanResultDto>>(scans));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetScan(int id)
        {
            var scan = await _scanService.GetScanByIdAsync(id);
            if (scan == null) return NotFound();
            
            var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            if (scan.PatientId != userId) return Forbid();
            
            return Ok(_mapper.Map<ScanResultDto>(scan));
        }
    }
}
