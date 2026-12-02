using ProjectName.BUS;

namespace ProjectName.GUI
{
    public class ReportForm : Form
    {
        private readonly ComboBox reportType = new();
        private readonly DateTimePicker fromDate = new();
        private readonly DateTimePicker toDate = new();
        private readonly DataGridView grid = new();

        public ReportForm()
        {
            Text = "Thống kê và báo cáo";
            Width = 950;
            Height = 600;
            StartPosition = FormStartPosition.CenterScreen;

            Controls.Add(new Label { Text = "Loại báo cáo:", Location = new Point(20, 25), AutoSize = true });
            reportType.Location = new Point(120, 20);
            reportType.Width = 200;
            reportType.DropDownStyle = ComboBoxStyle.DropDownList;
            reportType.Items.AddRange(new object[] { "Doanh thu", "Tình trạng sửa chữa", "Tình trạng tiếp nhận" });
            reportType.SelectedIndex = 0;
            Controls.Add(reportType);

            Controls.Add(new Label { Text = "Từ ngày:", Location = new Point(350, 25), AutoSize = true });
            fromDate.Location = new Point(415, 20);
            fromDate.Width = 120;
            fromDate.Format = DateTimePickerFormat.Short;
            Controls.Add(fromDate);

            Controls.Add(new Label { Text = "Đến ngày:", Location = new Point(580, 25), AutoSize = true });
            toDate.Location = new Point(655, 20);
            toDate.Width = 120;
            toDate.Format = DateTimePickerFormat.Short;
            Controls.Add(toDate);

            Button show = new Button { Text = "Thống kê", Location = new Point(790, 18), Size = new Size(100, 30) };
            show.Click += (s, e) => LoadReport();
            Controls.Add(show);

            grid.Location = new Point(20, 75);
            grid.Size = new Size(870, 440);
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            Controls.Add(grid);
            LoadReport();
        }

        private void LoadReport()
        {
            try
            {
                grid.DataSource = RepairService.GetReport(reportType.Text, fromDate.Value, toDate.Value);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể tải báo cáo. Hãy kiểm tra đã chạy ScriptDB.sql chưa.\n" + ex.Message);
            }
        }
    }
}
