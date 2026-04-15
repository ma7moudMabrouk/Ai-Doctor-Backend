using MediAI.API.Core.DTOs.Dashboard;
using MediAI.API.Core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace MediAI.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Patient")]
    public class PatientController : ControllerBase
    {
        private readonly IAppointmentService _appointmentService;
        private readonly IMedicalScanService _scanService;

        public PatientController(IAppointmentService appointmentService, IMedicalScanService scanService)
        {
            _appointmentService = appointmentService;
            _scanService = scanService;
        }

        [HttpGet("dashboard")]
        public async Task<IActionResult> GetDashboardStats()
        {
            var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            
            var appointments = await _appointmentService.GetPatientAppointmentsAsync(userId);
            var scans = await _scanService.GetPatientScansAsync(userId);
            
            var now = DateTime.UtcNow;
            var stats = new PatientStatsDto
            {
                TotalAppointments = appointments.Count(),
                UpcomingAppointments = appointments.Count(a => a.AppointmentDate > now),
                TotalScans = scans.Count(),
                UnreadMessages = 0 // Needs Chat repository implementation to calculate properly
            };
            
            return Ok(stats);
        }
    }
}
