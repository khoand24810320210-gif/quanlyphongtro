using System.Data.SqlClient;

namespace quanlynhatrothongminh.DAL
{
    public class DBConnection
    {
        private static readonly string connectionString =
            @"Data Source=localhost;Initial Catalog=QuanLyNhaTroThongMinh;Integrated Security=True;TrustServerCertificate=True";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }
    }
}