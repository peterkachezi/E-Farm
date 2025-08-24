using Efarm.DTO.HospitalVisitModule;
using Efarm.DTO.MedicalCentres;

namespace Efarm.BLL.MedicalCenterModule
{
    public interface IMedicalCenteRepository
    {
        Task<Tuple<bool, MedicalcentreDTO, string>> GetMedicalcentre();
        Task<Tuple<bool, MedicalcentreDTO, string>> GetMedicalcentreByCountyName(string Name);
    }
}