using Efarm.DTO.ContactusModule;

namespace Efarm.BLL.ContactusModule
{
    public interface IContactusRepository
    {
        Task<Tuple<bool, ContactusResponse, string>> GetContactDetails();
    }
}