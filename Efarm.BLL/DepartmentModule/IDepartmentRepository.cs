using Efarm.DTO.DepartmentModule;
using Efarm.DTO.MemberModule;

namespace Efarm.BLL.DepartmentModule
{
    public interface IDepartmentRepository
    {
        Task<Tuple<bool, DepartmentResponse, string>> GetDepartments();
    }
}