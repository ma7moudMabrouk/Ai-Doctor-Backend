using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using MediAI.API.Core.Interfaces;
using MediAI.API.Core.Models;
using Microsoft.IdentityModel.Tokens;

namespace MediAI.API.Infrastructure.Services
{
    public class AuthService : IAuthService
    {
        private readonly IRepository<AppUser> _userRepository;
        private readonly IConfiguration _config;

        public AuthService(IRepository<AppUser> userRepository, IConfiguration config)
        {
            _userRepository = userRepository;
            _config = config;
        }

        public async Task<AppUser?> AuthenticateAsync(string email, string password)
        {
            var user = (await _userRepository.FindAsync(u => u.Email == email)).FirstOrDefault();
            
            if (user == null || !BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
                return null;
                
            return user;
        }

        public async Task<AppUser?> RegisterPatientAsync(Patient patient, string password)
        {
            if ((await _userRepository.FindAsync(u => u.Email == patient.Email)).Any())
                return null; // Email exists

            patient.PasswordHash = BCrypt.Net.BCrypt.HashPassword(password);
            patient.Role = "Patient";
            
            await _userRepository.AddAsync(patient);
            await _userRepository.SaveChangesAsync();
            
            return patient;
        }

        public async Task<AppUser?> RegisterDoctorAsync(Doctor doctor, string password)
        {
            if ((await _userRepository.FindAsync(u => u.Email == doctor.Email)).Any())
                return null; // Email exists

            doctor.PasswordHash = BCrypt.Net.BCrypt.HashPassword(password);
            doctor.Role = "Doctor";
            
            await _userRepository.AddAsync(doctor);
            await _userRepository.SaveChangesAsync();
            
            return doctor;
        }

        public string GenerateJwtToken(AppUser user)
        {
            var jwtSettings = _config.GetSection("JwtSettings");
            var key = Encoding.ASCII.GetBytes(jwtSettings["Secret"]!);
            
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Name, user.FullName),
                new Claim(ClaimTypes.Role, user.Role)
            };

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddDays(int.Parse(jwtSettings["ExpiryDays"]!)),
                Issuer = jwtSettings["Issuer"],
                Audience = jwtSettings["Audience"],
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var token = tokenHandler.CreateToken(tokenDescriptor);
            
            return tokenHandler.WriteToken(token);
        }
    }
}
