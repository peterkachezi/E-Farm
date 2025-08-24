using Efarm.DTO.MemberModule;

namespace Efarm.BLL.FamilyMemberModule
{
    public interface IFamilyMemberRepository
    {
        Task<bool> Create(FamilyMemberDTO complaintDTO);
        Task<bool> DeleteMember(FamilyMemberDTO familyMemberDTO);
        Task<bool> Edit(FamilyMemberDTO complaintDTO);
        Task<Tuple<bool, FamilyMemberResponse, string>> GetFamilyMember();
    }
}