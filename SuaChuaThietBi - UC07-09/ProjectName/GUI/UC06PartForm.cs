using ProjectName.DTO;

namespace ProjectName.GUI
{
    public class UC06PartForm : ManagementForm
    {
        public UC06PartForm() : base(new EntityDefinition(
            "Parts",
            "Quản lý linh kiện",
            new string[] { "PartName", "Category", "Quantity", "UnitPrice" },
            new string[] { "Tên linh kiện", "Loại linh kiện", "Số lượng", "Đơn giá" }))
        {
        }
    }
}
