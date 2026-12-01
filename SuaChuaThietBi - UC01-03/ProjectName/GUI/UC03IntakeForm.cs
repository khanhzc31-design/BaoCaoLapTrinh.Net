using ProjectName.DTO;

namespace ProjectName.GUI
{
    public class UC03IntakeForm : ManagementForm
    {
        public UC03IntakeForm() : base(new EntityDefinition(
            "Intakes",
            "Tiếp nhận sửa chữa",
            new string[] { "CustomerId", "DeviceId", "ReceivedDate", "InitialCondition", "Status" },
            new string[] { "Mã khách hàng", "Mã thiết bị", "Ngày tiếp nhận (yyyy-MM-dd)", "Tình trạng ban đầu", "Trạng thái" }))
        {
        }
    }
}
