using System.Configuration;
using System.Data;
using Microsoft.Data.SqlClient;

namespace ProjectName.DAL
{
    public static class Db
    {
        private static string ConnectionString =>
            ConfigurationManager.ConnectionStrings["RepairDb"].ConnectionString;

        public static DataTable Query(string sql, params SqlParameter[] parameters)
        {
            using SqlConnection connection = new SqlConnection(ConnectionString);
            using SqlCommand command = new SqlCommand(sql, connection);
            if (parameters != null) command.Parameters.AddRange(parameters);
            using SqlDataAdapter adapter = new SqlDataAdapter(command);
            DataTable table = new DataTable();
            adapter.Fill(table);
            return table;
        }

        public static int Execute(string sql, params SqlParameter[] parameters)
        {
            using SqlConnection connection = new SqlConnection(ConnectionString);
            using SqlCommand command = new SqlCommand(sql, connection);
            if (parameters != null) command.Parameters.AddRange(parameters);
            connection.Open();
            return command.ExecuteNonQuery();
        }

        public static SqlParameter P(string name, object value)
        {
            return new SqlParameter(name, value ?? DBNull.Value);
        }
    }
}
