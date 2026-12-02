using ProjectName.DTO;

namespace ProjectName.GUI
{
    public class UC05RepairForm : ManagementForm
    {
        public UC05RepairForm() : base(new EntityDefinition(
            "Repairs",
            "Lập phiếu sửa chữa",
            new string[] { "IntakeId", "TechnicianId", "RepairDescription", "LaborCost", "PartCost", "Status", "StartDate", "EndDate" },
            new string[] { "Mã phiếu tiếp nhận", "Mã kỹ thuật viên", "Nội dung sửa chữa", "Tiền công", "Tiền linh kiện", "Trạng thái", "Ngày bắt đầu (yyyy-MM-dd)", "Ngày hoàn thành (yyyy-MM-dd)" }))
        {
        }
    }
}
