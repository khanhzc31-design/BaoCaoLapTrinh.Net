using ProjectName.DTO;

namespace ProjectName.GUI
{
    public class UC02DeviceForm : ManagementForm
    {
        public UC02DeviceForm() : base(new EntityDefinition(
            "Devices",
            "Quản lý thiết bị",
            new string[] { "CustomerId", "DeviceName", "Category", "Brand", "Model", "SerialNumber" },
            new string[] { "Mã khách hàng", "Tên thiết bị", "Loại thiết bị", "Hãng sản xuất", "Model", "Số serial" }))
        {
        }
    }
}
