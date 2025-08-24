using Efarm.DTO.AppointmentModule;
using Efarm.DTO.FindHospitalModule;

namespace Efarm.BLL.AppointmentModule
{
    public interface IAppointmentRepository
    {
        Task<bool> Create(AppointmentDTO appointmentDTO);
        Task<Tuple<bool, AppointmentResponse, string>> GetAppointments();
    }
}