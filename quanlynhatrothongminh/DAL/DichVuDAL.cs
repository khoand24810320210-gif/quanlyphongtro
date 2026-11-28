using System.Data;
using System.Data.SqlClient;
using quanlynhatrothongminh.DTO;

namespace quanlynhatrothongminh.DAL
{
    public class DichVuDAL
    {
        public DataTable GetAll()
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM DichVu", conn);
                da.Fill(dt);
            }
            return dt;
        }

        public bool Insert(DichVuDTO dv)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                string query = "INSERT INTO DichVu (TenDichVu, DonGia, DonViTinh) VALUES (@Ten, @Gia, @DVT)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Ten", dv.TenDichVu);
                cmd.Parameters.AddWithValue("@Gia", dv.DonGia);
                cmd.Parameters.AddWithValue("@DVT", dv.DonViTinh);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Update(DichVuDTO dv)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                string query = "UPDATE DichVu SET TenDichVu = @Ten, DonGia = @Gia, DonViTinh = @DVT WHERE MaDichVu = @Ma";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Ma", dv.MaDichVu);
                cmd.Parameters.AddWithValue("@Ten", dv.TenDichVu);
                cmd.Parameters.AddWithValue("@Gia", dv.DonGia);
                cmd.Parameters.AddWithValue("@DVT", dv.DonViTinh);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Delete(int maDV)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                string query = "DELETE FROM DichVu WHERE MaDichVu = @Ma";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Ma", maDV);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}