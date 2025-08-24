using Efarm.DTO.FeedbackModule;

namespace Efarm.BLL.ComplaintModule
{
    public interface IComplaintRepository
    {
        Task<bool> Create(FeedbackDTO complaintDTO);
        Task<bool> DeleteComplaint(FeedbackDTO complaintDTO);
        Task<Tuple<bool, FeedbackResponse, string>> GetHistory();
    }
}