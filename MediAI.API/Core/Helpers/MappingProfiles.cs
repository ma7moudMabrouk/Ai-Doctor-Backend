using AutoMapper;
using MediAI.API.Core.DTOs.Appointment;
using MediAI.API.Core.DTOs.Auth;
using MediAI.API.Core.DTOs.Chat;
using MediAI.API.Core.DTOs.Diagnosis;
using MediAI.API.Core.DTOs.Doctor;
using MediAI.API.Core.Models;

namespace MediAI.API.Core.Helpers
{
    public class MappingProfiles : Profile
    {
        public MappingProfiles()
        {
            // Patient Mapping
            CreateMap<RegisterDto, Patient>();
            
            // Doctor Mapping
            CreateMap<RegisterDto, Doctor>();
            CreateMap<Doctor, DoctorListDto>();
            CreateMap<Doctor, DoctorDetailDto>();
            CreateMap<DoctorAvailability, DoctorAvailabilityDto>()
                .ForMember(d => d.StartTime, o => o.MapFrom(s => s.StartTime.ToString(@"hh\:mm")))
                .ForMember(d => d.EndTime, o => o.MapFrom(s => s.EndTime.ToString(@"hh\:mm")));

            // Appointment Mapping
            CreateMap<BookAppointmentDto, Appointment>()
                .ForMember(d => d.TimeSlot, o => o.MapFrom(s => TimeSpan.Parse(s.TimeSlot)));
                
            CreateMap<Appointment, AppointmentDto>()
                .ForMember(d => d.PatientName, o => o.MapFrom(s => s.Patient!.FullName))
                .ForMember(d => d.DoctorName, o => o.MapFrom(s => s.Doctor!.FullName))
                .ForMember(d => d.TimeSlot, o => o.MapFrom(s => s.TimeSlot.ToString(@"hh\:mm")))
                .ForMember(d => d.Status, o => o.MapFrom(s => s.Status.ToString()));

            // Scan Mapping
            CreateMap<MedicalScan, ScanResultDto>();

            // Chat Mapping
            CreateMap<ChatMessage, MessageDto>()
                .ForMember(d => d.SenderName, o => o.MapFrom(s => s.Sender!.FullName))
                .ForMember(d => d.ReceiverName, o => o.MapFrom(s => s.Receiver!.FullName));
        }
    }
}
