using ProjectName.DTO;

namespace ProjectName.GUI
{
    public class UC08PaymentForm : ManagementForm
    {
        public UC08PaymentForm() : base(new EntityDefinition(
            "Payments",
            "Thanh toán và lập hóa đơn",
            new string[] { "RepairId", "LaborCost", "PartCost", "TotalAmount", "PaidAmount", "PaymentDate", "PaymentMethod" },
            new string[] { "Mã phiếu sửa chữa", "Tiền công", "Tiền linh kiện", "Tổng tiền", "Tiền khách trả", "Ngày thanh toán (yyyy-MM-dd)", "Phương thức thanh toán" }))
        {
        }
    }
}
