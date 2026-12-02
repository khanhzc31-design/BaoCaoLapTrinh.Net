namespace ProjectName.DTO
{
    public class PaymentDTO
    {
        public int Id { get; set; }
        public int RepairId { get; set; }
        public decimal LaborCost { get; set; }
        public decimal PartCost { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal PaidAmount { get; set; }
        public DateTime PaymentDate { get; set; }
        public string PaymentMethod { get; set; }
    }
}
