namespace ProjectName.GUI
{
    public class MainForm : Form
    {
        public MainForm()
        {
            Text = "PHẦN MỀM QUẢN LÝ SỬA CHỮA THIẾT BỊ ĐIỆN TỬ";
            Width = 850;
            Height = 600;
            StartPosition = FormStartPosition.CenterScreen;

            Label title = new Label
            {
                Text = "QUẢN LÝ SỬA CHỮA THIẾT BỊ ĐIỆN TỬ",
                Font = new Font("Segoe UI", 17, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(30, 25)
            };
            Controls.Add(title);
            AddMenuButton("Khách hàng", 30, 100, () => OpenForm(new UC01CustomerForm()));
            AddMenuButton("Thiết bị", 280, 100, () => OpenForm(new UC02DeviceForm()));
            AddMenuButton("Tiếp nhận", 530, 100, () => OpenForm(new UC03IntakeForm()));
            AddMenuButton("Chẩn đoán", 30, 185, () => OpenForm(new UC04DiagnosticForm()));
            AddMenuButton("Phiếu sửa chữa", 280, 185, () => OpenForm(new UC05RepairForm()));
            AddMenuButton("Linh kiện", 530, 185, () => OpenForm(new UC06PartForm()));
            AddMenuButton("Nhân viên", 30, 270, () => OpenForm(new UC07EmployeeForm()));
            AddMenuButton("Thanh toán", 280, 270, () => OpenForm(new UC08PaymentForm()));
            AddMenuButton("Thống kê", 530, 270, () => OpenForm(new ReportForm()));
        }

        private void AddMenuButton(string text, int x, int y, Action action)
        {
            Button button = new Button
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(210, 55),
                Font = new Font("Segoe UI", 10, FontStyle.Regular)
            };
            button.Click += (s, e) => action();
            Controls.Add(button);
        }

        private void OpenForm(Form form)
        {
            form.ShowDialog();
        }
    }
}
