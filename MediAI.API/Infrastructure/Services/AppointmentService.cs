using MediAI.API.Core.Interfaces;
using MediAI.API.Core.Models;

namespace MediAI.API.Infrastructure.Services
{
    public class AppointmentService : IAppointmentService
    {
        private readonly IRepository<Appointment> _appointmentRepository;

        public AppointmentService(IRepository<Appointment> appointmentRepository)
        {
            _appointmentRepository = appointmentRepository;
        }

        public async Task<IEnumerable<Appointment>> GetPatientAppointmentsAsync(Guid patientId)
        {
            return await _appointmentRepository.FindAsync(a => a.PatientId == patientId);
        }

        public async Task<IEnumerable<Appointment>> GetDoctorAppointmentsAsync(Guid doctorId)
        {
            return await _appointmentRepository.FindAsync(a => a.DoctorId == doctorId);
        }

        public async Task<Appointment?> GetAppointmentByIdAsync(int id)
        {
            return await _appointmentRepository.GetByIdAsync(id);
        }

        public async Task<Appointment?> BookAppointmentAsync(Appointment appointment)
        {
            await _appointmentRepository.AddAsync(appointment);
            await _appointmentRepository.SaveChangesAsync();
            return appointment;
        }

        public async Task<bool> CancelAppointmentAsync(int id, Guid userId)
        {
            var appointment = await _appointmentRepository.GetByIdAsync(id);
            if (appointment == null || (appointment.PatientId != userId && appointment.DoctorId != userId))
                return false;

            appointment.Status = AppointmentStatus.Cancelled;
            _appointmentRepository.Update(appointment);
            return await _appointmentRepository.SaveChangesAsync();
        }
    }
}
