using Efarm.DTO.ConsultationModule;
using Efarm.DTO.OrderModule;

namespace Efarm.BLL.ConsultationModule
{
    public interface IConsultationRepository
    {
        Task<bool> Create(ConsultationDTO orderDTO, string AccessToken);
        Task<Tuple<bool, OrderListResponse, string>> GetMyConsultations();
    }
}