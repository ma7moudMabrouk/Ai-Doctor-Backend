using MediAI.API.Core.Models;
using MediAI.API.Infrastructure.Data;

namespace MediAI.API.Infrastructure.Data
{
    public static class DbSeeder
    {
        public static void SeedData(AppDbContext context)
        {
            if (!context.Doctors.Any())
            {
                var doctors = new List<Doctor>
                {
                    new Doctor
                    {
                        FullName = "Dr. Sarah Johnson",
                        Email = "sarah.johnson@mediai.com",
                        PasswordHash = BCrypt.Net.BCrypt.HashPassword("Password123!"),
                        Role = "Doctor",
                        Specialty = "Cardiology",
                        ExperienceYears = 15,
                        Rating = 4.9,
                        Bio = "Experienced cardiologist specializing in heart failure."
                    },
                    new Doctor
                    {
                        FullName = "Dr. Michael Chen",
                        Email = "michael.chen@mediai.com",
                        PasswordHash = BCrypt.Net.BCrypt.HashPassword("Password123!"),
                        Role = "Doctor",
                        Specialty = "Neurology",
                        ExperienceYears = 10,
                        Rating = 4.8,
                        Bio = "Neurologist focusing on cognitive disorders."
                    },
                    new Doctor
                    {
                        FullName = "Dr. Emily Davis",
                        Email = "emily.davis@mediai.com",
                        PasswordHash = BCrypt.Net.BCrypt.HashPassword("Password123!"),
                        Role = "Doctor",
                        Specialty = "Orthopedics",
                        ExperienceYears = 8,
                        Rating = 4.7,
                        Bio = "Orthopedic surgeon for sports injuries."
                    }
                };

                context.Doctors.AddRange(doctors);
                context.SaveChanges();
            }
        }
    }
}
