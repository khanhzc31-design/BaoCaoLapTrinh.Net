using System.Data;
using ProjectName.BUS;
using ProjectName.DTO;

namespace ProjectName.GUI
{
    public class ManagementForm : Form
    {
        private readonly EntityDefinition definition;
        private readonly DataGridView grid = new();
        private readonly TextBox[] inputs;
        private readonly TextBox searchBox = new();
        private int selectedId;

        public ManagementForm(EntityDefinition entity)
        {
            definition = entity;
            inputs = new TextBox[entity.Fields.Length];

            Text = entity.Title;
            Width = 1050;
            Height = 650;
            StartPosition = FormStartPosition.CenterScreen;

            Label title = new Label
            {
                Text = entity.Title,
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(20, 15)
            };
            Controls.Add(title);

            int top = 60;
            for (int i = 0; i < entity.Fields.Length; i++)
            {
                int col = i % 2;
                int row = i / 2;
                int x = 20 + col * 490;
                int y = top + row * 58;

                Label label = new Label
                {
                    Text = entity.Labels[i],
                    Location = new Point(x, y),
                    Width = 150
                };
                inputs[i] = new TextBox
                {
                    Location = new Point(x + 155, y - 4),
                    Width = 300
                };
                Controls.Add(label);
                Controls.Add(inputs[i]);
            }

            int buttonY = top + ((entity.Fields.Length + 1) / 2) * 58 + 5;
            Button add = MakeButton("Thêm", 20, buttonY, AddRecord);
            Button update = MakeButton("Cập nhật", 115, buttonY, UpdateRecord);
            Button delete = MakeButton("Xóa", 225, buttonY, DeleteRecord);
            Button clear = MakeButton("Làm mới", 315, buttonY, ClearInputs);
            Controls.AddRange(new Control[] { add, update, delete, clear });

            searchBox.Location = new Point(490, buttonY + 2);
            searchBox.Width = 300;
            Button search = MakeButton("Tìm kiếm", 800, buttonY, SearchRecord);
            Controls.Add(searchBox);
            Controls.Add(search);

            grid.Location = new Point(20, buttonY + 48);
            grid.Size = new Size(990, 250);
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.CellClick += Grid_CellClick;
            Controls.Add(grid);

            LoadData();
        }

        private Button MakeButton(string text, int x, int y, Action action)
        {
            Button button = new Button { Text = text, Location = new Point(x, y), Size = new Size(85, 32) };
            button.Click += (s, e) => action();
            return button;
        }

        private void LoadData()
        {
            try { grid.DataSource = RepairService.GetAll(definition.TableName); }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Lỗi tải dữ liệu"); }
        }

        private void AddRecord()
        {
            try
            {
                RepairService.Save(definition.TableName, 0, definition.Fields, GetValues());
                LoadData();
                ClearInputs();
                MessageBox.Show("Đã thêm dữ liệu.");
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Không thể thêm"); }
        }

        private void UpdateRecord()
        {
            if (selectedId == 0) { MessageBox.Show("Hãy chọn một dòng cần cập nhật."); return; }
            try
            {
                RepairService.Save(definition.TableName, selectedId, definition.Fields, GetValues());
                LoadData();
                ClearInputs();
                MessageBox.Show("Đã cập nhật dữ liệu.");
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Không thể cập nhật"); }
        }

        private void DeleteRecord()
        {
            if (selectedId == 0) { MessageBox.Show("Hãy chọn một dòng cần xóa."); return; }
            if (MessageBox.Show("Bạn có chắc muốn xóa dữ liệu này?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                RepairService.Delete(definition.TableName, selectedId);
                LoadData();
                ClearInputs();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Không thể xóa"); }
        }

        private void SearchRecord()
        {
            try { grid.DataSource = RepairService.Search(definition.TableName, searchBox.Text.Trim()); }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Lỗi tìm kiếm"); }
        }

        private string[] GetValues() => inputs.Select(x => x.Text.Trim()).ToArray();

        private void ClearInputs()
        {
            selectedId = 0;
            foreach (TextBox input in inputs) input.Clear();
            grid.ClearSelection();
        }

        private void Grid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = grid.Rows[e.RowIndex];
            selectedId = Convert.ToInt32(row.Cells["Id"].Value);
            for (int i = 0; i < definition.Fields.Length; i++)
                inputs[i].Text = row.Cells[definition.Fields[i]].Value?.ToString() ?? "";
        }
    }
}
