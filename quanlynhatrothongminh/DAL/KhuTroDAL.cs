using System;
using System.Data;
using System.Data.SqlClient;
using quanlynhatrothongminh.DTO;

namespace quanlynhatrothongminh.DAL
{
    public class KhuTroDAL
    {
        public DataTable GetAll()
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                string query = "SELECT MaKhuTro, TenKhuTro, DiaChi, SoTang, GhiChu FROM KhuTro";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                da.Fill(dt);
            }
            return dt;
        }

        public DataTable Search(string keyword)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                string query = "SELECT MaKhuTro, TenKhuTro, DiaChi, SoTang, GhiChu FROM KhuTro WHERE TenKhuTro LIKE @kw OR DiaChi LIKE @kw";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@kw", "%" + keyword + "%");
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            return dt;
        }

        public bool Insert(KhuTroDTO kt)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                string query = "INSERT INTO KhuTro (TenKhuTro, DiaChi, SoTang, GhiChu) VALUES (@Ten, @DiaChi, @SoTang, @GhiChu)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Ten", kt.TenKhuTro);
                cmd.Parameters.AddWithValue("@DiaChi", kt.DiaChi);
                cmd.Parameters.AddWithValue("@SoTang", kt.SoTang);
                cmd.Parameters.AddWithValue("@GhiChu", (object)kt.GhiChu ?? DBNull.Value);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Update(KhuTroDTO kt)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                string query = "UPDATE KhuTro SET TenKhuTro = @Ten, DiaChi = @DiaChi, SoTang = @SoTang, GhiChu = @GhiChu WHERE MaKhuTro = @Ma";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Ma", kt.MaKhuTro);
                cmd.Parameters.AddWithValue("@Ten", kt.TenKhuTro);
                cmd.Parameters.AddWithValue("@DiaChi", kt.DiaChi);
                cmd.Parameters.AddWithValue("@SoTang", kt.SoTang);
                cmd.Parameters.AddWithValue("@GhiChu", (object)kt.GhiChu ?? DBNull.Value);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool HasPhongTro(int maKhuTro)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                string query = "SELECT COUNT(*) FROM PhongTro WHERE MaKhuTro = @Ma";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Ma", maKhuTro);
                conn.Open();
                int count = (int)cmd.ExecuteScalar();
                return count > 0;
            }
        }

        public bool Delete(int maKhuTro)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                string query = "DELETE FROM KhuTro WHERE MaKhuTro = @Ma";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Ma", maKhuTro);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}