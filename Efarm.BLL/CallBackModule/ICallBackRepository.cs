using Efarm.DTO.CallBackModule;

namespace Efarm.BLL.CallBackModule
{
    public interface ICallBackRepository
    {
        Task<bool> Create(CallBackDTO callBackDTO);
        Task<bool> DeleteCallback(CallBackDTO callBackDTO);
        Task<Tuple<bool, CallBackRequestResponse, string>> GetHistory();
    }
}