namespace Efarm.DTO.OrderModule
{
    public class Order
    {
        public Guid Id { get; set; }
        public Guid MemberId { get; set; }
        public string? OrderNo { get; set; }
    }
}
