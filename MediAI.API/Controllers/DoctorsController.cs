using AutoMapper;
using MediAI.API.Core.DTOs.Doctor;
using MediAI.API.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace MediAI.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DoctorsController : ControllerBase
    {
        private readonly IDoctorService _doctorService;
        private readonly IMapper _mapper;

        public DoctorsController(IDoctorService doctorService, IMapper mapper)
        {
            _doctorService = doctorService;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> GetDoctors([FromQuery] string? specialty, [FromQuery] string? search)
        {
            var doctors = await _doctorService.GetAllDoctorsAsync(specialty, search);
            var doctorDtos = _mapper.Map<IEnumerable<DoctorListDto>>(doctors);
            return Ok(doctorDtos);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetDoctor(Guid id)
        {
            var doctor = await _doctorService.GetDoctorByIdAsync(id);
            if (doctor == null) return NotFound();

            var doctorDto = _mapper.Map<DoctorDetailDto>(doctor);
            doctorDto.Availabilities = _mapper.Map<List<DoctorAvailabilityDto>>(
                await _doctorService.GetDoctorAvailabilityAsync(id)
            );

            return Ok(doctorDto);
        }

        [HttpGet("{id}/availability")]
        public async Task<IActionResult> GetAvailability(Guid id)
        {
            var availabilities = await _doctorService.GetDoctorAvailabilityAsync(id);
            return Ok(_mapper.Map<IEnumerable<DoctorAvailabilityDto>>(availabilities));
        }
    }
}
