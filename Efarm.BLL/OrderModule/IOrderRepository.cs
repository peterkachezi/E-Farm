using Efarm.DTO.OrderModule;

namespace Efarm.BLL.OrderModule
{
    public interface IOrderRepository
    {
        Task<bool> Create(List<OrderDetail> orderDTO);
        Task<bool> DeleteAllOrder();
        Task<bool> DeleteOrder(OrderDTO orderDTO);
        Task<Tuple<bool, DosageFormResponse, string>> GetDosageForms();
        Task<Tuple<bool, OrderListResponse, string>> GetMyOrders();
        Task<bool> SubmitOrder();
    }
}