using MediAI.API.Core.Models;

namespace MediAI.API.Core.Interfaces
{
    public interface IAppointmentService
    {
        Task<IEnumerable<Appointment>> GetPatientAppointmentsAsync(Guid patientId);
        Task<IEnumerable<Appointment>> GetDoctorAppointmentsAsync(Guid doctorId);
        Task<Appointment?> GetAppointmentByIdAsync(int id);
        Task<Appointment?> BookAppointmentAsync(Appointment appointment);
        Task<bool> CancelAppointmentAsync(int id, Guid userId);
    }
}
