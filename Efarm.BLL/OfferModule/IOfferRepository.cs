using Efarm.DTO.OfferModule;
using Efarm.DTO.TestimonialModule;

namespace Efarm.BLL.OfferModule
{
    public interface IOfferRepository
    {
        Task<Tuple<bool, OfferResponse, string>> GetTestimonials();
    }
}