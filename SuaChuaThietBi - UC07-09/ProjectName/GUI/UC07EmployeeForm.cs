using ProjectName.DTO;

namespace ProjectName.GUI
{
    public class UC07EmployeeForm : ManagementForm
    {
        public UC07EmployeeForm() : base(new EntityDefinition(
            "Employees",
            "Quản lý nhân viên",
            new string[] { "FullName", "Phone", "Address", "Position", "Username" },
            new string[] { "Họ tên", "Số điện thoại", "Địa chỉ", "Chức vụ", "Tên đăng nhập" }))
        {
        }
    }
}
