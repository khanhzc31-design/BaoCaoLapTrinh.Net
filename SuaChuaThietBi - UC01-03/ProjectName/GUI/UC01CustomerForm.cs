using ProjectName.DTO;

namespace ProjectName.GUI
{
    public class UC01CustomerForm : ManagementForm
    {
        public UC01CustomerForm() : base(new EntityDefinition(
            "Customers",
            "Quản lý khách hàng",
            new string[] { "FullName", "Phone", "Address", "Email" },
            new string[] { "Họ tên", "Số điện thoại", "Địa chỉ", "Email" }))
        {
        }
    }
}
