using AutoMapper;
using MediAI.API.Core.DTOs.Auth;
using MediAI.API.Core.Interfaces;
using MediAI.API.Core.Models;
using Microsoft.AspNetCore.Mvc;

namespace MediAI.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly IMapper _mapper;

        public AuthController(IAuthService authService, IMapper mapper)
        {
            _authService = authService;
            _mapper = mapper;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto registerDto)
        {
            AppUser? user;
            if (registerDto.IsDoctor)
            {
                var doctor = _mapper.Map<Doctor>(registerDto);
                user = await _authService.RegisterDoctorAsync(doctor, registerDto.Password);
            }
            else
            {
                var patient = _mapper.Map<Patient>(registerDto);
                user = await _authService.RegisterPatientAsync(patient, registerDto.Password);
            }

            if (user == null)
            {
                return BadRequest("Email is already registered.");
            }

            return Ok(new { Message = "Registration successful" });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
        {
            var user = await _authService.AuthenticateAsync(loginDto.Email, loginDto.Password);

            if (user == null)
            {
                return Unauthorized("Invalid email or password.");
            }

            var token = _authService.GenerateJwtToken(user);

            var response = new AuthResponseDto
            {
                Token = token,
                UserId = user.Id,
                Role = user.Role,
                FullName = user.FullName
            };

            return Ok(response);
        }
    }
}
