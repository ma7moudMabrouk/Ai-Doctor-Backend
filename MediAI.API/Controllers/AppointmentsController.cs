using AutoMapper;
using MediAI.API.Core.DTOs.Appointment;
using MediAI.API.Core.Interfaces;
using MediAI.API.Core.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace MediAI.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class AppointmentsController : ControllerBase
    {
        private readonly IAppointmentService _appointmentService;
        private readonly IMapper _mapper;

        public AppointmentsController(IAppointmentService appointmentService, IMapper mapper)
        {
            _appointmentService = appointmentService;
            _mapper = mapper;
        }

        [HttpPost]
        [Authorize(Roles = "Patient")]
        public async Task<IActionResult> BookAppointment([FromBody] BookAppointmentDto dto)
        {
            var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            
            var appointment = _mapper.Map<Appointment>(dto);
            appointment.PatientId = userId;
            
            var result = await _appointmentService.BookAppointmentAsync(appointment);
            return Ok(_mapper.Map<AppointmentDto>(result));
        }

        [HttpGet("my")]
        public async Task<IActionResult> GetMyAppointments()
        {
            var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var role = User.FindFirstValue(ClaimTypes.Role);
            
            IEnumerable<Appointment> appointments;
            if (role == "Doctor")
                appointments = await _appointmentService.GetDoctorAppointmentsAsync(userId);
            else
                appointments = await _appointmentService.GetPatientAppointmentsAsync(userId);
                
            return Ok(_mapper.Map<IEnumerable<AppointmentDto>>(appointments));
        }

        [HttpPut("{id}/cancel")]
        public async Task<IActionResult> CancelAppointment(int id)
        {
            var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var success = await _appointmentService.CancelAppointmentAsync(id, userId);
            
            if (!success) return BadRequest("Could not cancel appointment.");
            return Ok(new { Message = "Appointment cancelled successfully." });
        }
    }
}
