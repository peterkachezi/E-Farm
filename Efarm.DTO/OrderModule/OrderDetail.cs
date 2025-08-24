

namespace Efarm.DTO.OrderModule
{
    public class OrderDetail
    {
        public Guid Id { get; set; }
        public Guid MemberID { get; set; }
        public DateTime OrderDate { get; set; }
        public byte Status { get; set; }
        public DateTime CreateDate { get; set; }
        public string? MedicineName { get; set; }
        public int MedicineId { get; set; }
        public int DosageFormId { get; set; }
        public string? Quantity { get; set; }

    }
}
