using ProjectName.DTO;

namespace ProjectName.GUI
{
    public class UC04DiagnosticForm : ManagementForm
    {
        public UC04DiagnosticForm() : base(new EntityDefinition(
            "Diagnostics",
            "Kiểm tra và chẩn đoán lỗi",
            new string[] { "IntakeId", "TechnicianId", "FaultDescription", "Cause", "ProposedSolution", "DiagnosticDate" },
            new string[] { "Mã phiếu tiếp nhận", "Mã kỹ thuật viên", "Lỗi phát hiện", "Nguyên nhân", "Phương án sửa", "Ngày chẩn đoán (yyyy-MM-dd)" }))
        {
        }
    }
}
