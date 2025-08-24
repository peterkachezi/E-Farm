using Efarm.DTO.MemberModule;


namespace Efarm.BLL.MemberModule
{
    public interface IMemberRepository
    {
        Task<Tuple<bool, MemberResponse, string>> GetMember();

    }
}