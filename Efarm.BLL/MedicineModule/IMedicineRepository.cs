using Efarm.DTO.DepartmentModule;
using Efarm.DTO.MedicineModule;

namespace Efarm.BLL.MedicineModule
{
    public interface IMedicineRepository
    {
        Task<Tuple<bool, MedicineResponse, string>> GetMedicine();

    }
}