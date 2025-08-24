using Efarm.DTO.CountyModule;

namespace Efarm.BLL.CountyModule
{
    public interface ICountyRepository
    {
        Tuple<bool, List<CountyDTO>, string> GetCounties();
    }
}