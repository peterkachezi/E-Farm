using Efarm.DTO.TestimonialModule;

namespace Efarm.BLL.TestimonialModule
{
    public interface ITestimonialRepository
    {
        Task<Tuple<bool, TestimonialResponse, string>> GetTestimonials();
    }
}