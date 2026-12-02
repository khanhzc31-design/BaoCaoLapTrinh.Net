using System.Data;
using Microsoft.Data.SqlClient;
using ProjectName.DAL;
using ProjectName.DTO;

namespace ProjectName.BUS
{
    public static class RepairService
    {
        private static readonly Dictionary<string, string[]> AllowedFields = new()
        {
            ["Customers"] = new[] { "FullName", "Phone", "Address", "Email" },
            ["Devices"] = new[] { "CustomerId", "DeviceName", "Category", "Brand", "Model", "SerialNumber" },
            ["Intakes"] = new[] { "CustomerId", "DeviceId", "ReceivedDate", "InitialCondition", "Status" },
            ["Diagnostics"] = new[] { "IntakeId", "TechnicianId", "FaultDescription", "Cause", "ProposedSolution", "DiagnosticDate" },
            ["Repairs"] = new[] { "IntakeId", "TechnicianId", "RepairDescription", "LaborCost", "PartCost", "Status", "StartDate", "EndDate" },
            ["Parts"] = new[] { "PartName", "Category", "Quantity", "UnitPrice" },
            ["Employees"] = new[] { "FullName", "Phone", "Address", "Position", "Username" },
            ["Payments"] = new[] { "RepairId", "LaborCost", "PartCost", "TotalAmount", "PaidAmount", "PaymentDate", "PaymentMethod" }
        };

        public static DataTable GetAll(string table)
        {
            CheckTable(table);
            return Db.Query($"SELECT * FROM [{table}] ORDER BY Id DESC");
        }

        public static DataTable Search(string table, string keyword)
        {
            CheckTable(table);
            string[] fields = AllowedFields[table];
            string condition = string.Join(" OR ", fields.Select(f => $"CONVERT(NVARCHAR(200), [{f}]) LIKE @keyword"));
            return Db.Query($"SELECT * FROM [{table}] WHERE {condition} ORDER BY Id DESC",
                Db.P("@keyword", "%" + keyword + "%"));
        }

        public static void Save(string table, int id, string[] fields, string[] values)
        {
            CheckTable(table);
            string[] allowed = AllowedFields[table];
            if (fields.Length != values.Length || fields.Any(f => !allowed.Contains(f)))
                throw new Exception("Dữ liệu trường không hợp lệ.");

            List<SqlParameter> parameters = new();
            for (int i = 0; i < fields.Length; i++)
                parameters.Add(Db.P("@p" + i, ConvertValue(values[i])));

            if (id == 0)
            {
                string columns = string.Join(", ", fields.Select(f => $"[{f}]"));
                string args = string.Join(", ", fields.Select((f, i) => "@p" + i));
                Db.Execute($"INSERT INTO [{table}] ({columns}) VALUES ({args})", parameters.ToArray());
            }
            else
            {
                string set = string.Join(", ", fields.Select((f, i) => $"[{f}] = @p{i}"));
                parameters.Add(Db.P("@id", id));
                Db.Execute($"UPDATE [{table}] SET {set} WHERE Id = @id", parameters.ToArray());
            }
        }

        public static void Delete(string table, int id)
        {
            CheckTable(table);
            Db.Execute($"DELETE FROM [{table}] WHERE Id = @id", Db.P("@id", id));
        }

        public static DataTable GetReport(string reportType, DateTime from, DateTime to)
        {
            if (reportType == "Doanh thu")
                return Db.Query(@"SELECT CAST(PaymentDate AS DATE) AS Ngay, SUM(TotalAmount) AS DoanhThu
                                  FROM Payments WHERE PaymentDate >= @from AND PaymentDate < DATEADD(DAY, 1, @to)
                                  GROUP BY CAST(PaymentDate AS DATE) ORDER BY Ngay",
                    Db.P("@from", from.Date), Db.P("@to", to.Date));

            if (reportType == "Tình trạng sửa chữa")
                return Db.Query(@"SELECT Status AS TrangThai, COUNT(*) AS SoLuong
                                  FROM Repairs GROUP BY Status ORDER BY Status");

            return Db.Query(@"SELECT Status AS TrangThai, COUNT(*) AS SoLuong
                              FROM Intakes GROUP BY Status ORDER BY Status");
        }

        private static object ConvertValue(string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return DBNull.Value;
            return value.Trim();
        }

        private static void CheckTable(string table)
        {
            if (!AllowedFields.ContainsKey(table))
                throw new Exception("Không được phép truy cập bảng dữ liệu này.");
        }
    }
}
