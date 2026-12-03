using System;
using System.Data;
using System.Data.SqlClient;
using quanlynhatrothongminh.DTO;

namespace quanlynhatrothongminh.DAL
{
    public class PhongTroDAL
    {
        public DataTable GetAll()
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                string query = @"SELECT p.MaPhong, p.MaKhuTro, k.TenKhuTro, p.TenPhong, 
                                        p.DienTich, p.GiaThue, p.SoNguoiToiDa, p.TrangThai 
                                 FROM PhongTro p 
                                 INNER JOIN KhuTro k ON p.MaKhuTro = k.MaKhuTro";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                da.Fill(dt);
            }
            return dt;
        }

        public DataTable Search(string keyword, string trangThai)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                string query = @"SELECT p.MaPhong, p.MaKhuTro, k.TenKhuTro, p.TenPhong, 
                                        p.DienTich, p.GiaThue, p.SoNguoiToiDa, p.TrangThai 
                                 FROM PhongTro p 
                                 INNER JOIN KhuTro k ON p.MaKhuTro = k.MaKhuTro
                                 WHERE (p.TenPhong LIKE @kw OR k.TenKhuTro LIKE @kw)";
                if (!string.IsNullOrEmpty(trangThai) && trangThai != "Tất cả")
                    query += " AND p.TrangThai = @tt";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@kw", "%" + keyword + "%");
                if (!string.IsNullOrEmpty(trangThai) && trangThai != "Tất cả")
                    cmd.Parameters.AddWithValue("@tt", trangThai);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            return dt;
        }

        public bool CheckTrungTenPhong(int maKhuTro, string tenPhong, int excludeMaPhong = 0)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                string query = "SELECT COUNT(*) FROM PhongTro WHERE MaKhuTro = @MaKhu AND TenPhong = @TenPhong AND MaPhong <> @ExcludeMa";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaKhu", maKhuTro);
                cmd.Parameters.AddWithValue("@TenPhong", tenPhong);
                cmd.Parameters.AddWithValue("@ExcludeMa", excludeMaPhong);
                conn.Open();
                return (int)cmd.ExecuteScalar() > 0;
            }
        }

        public bool Insert(PhongTroDTO pt)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                string query = @"INSERT INTO PhongTro (MaKhuTro, TenPhong, DienTich, GiaThue, SoNguoiToiDa, TrangThai) 
                                 VALUES (@MaKhu, @TenPhong, @DienTich, @GiaThue, @SoNguoi, @TrangThai)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaKhu", pt.MaKhuTro);
                cmd.Parameters.AddWithValue("@TenPhong", pt.TenPhong);
                cmd.Parameters.AddWithValue("@DienTich", pt.DienTich);
                cmd.Parameters.AddWithValue("@GiaThue", pt.GiaThue);
                cmd.Parameters.AddWithValue("@SoNguoi", pt.SoNguoiToiDa);
                cmd.Parameters.AddWithValue("@TrangThai", pt.TrangThai);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Update(PhongTroDTO pt)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                string query = @"UPDATE PhongTro 
                                 SET MaKhuTro = @MaKhu, TenPhong = @TenPhong, DienTich = @DienTich, 
                                     GiaThue = @GiaThue, SoNguoiToiDa = @SoNguoi, TrangThai = @TrangThai 
                                 WHERE MaPhong = @MaPhong";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaPhong", pt.MaPhong);
                cmd.Parameters.AddWithValue("@MaKhu", pt.MaKhuTro);
                cmd.Parameters.AddWithValue("@TenPhong", pt.TenPhong);
                cmd.Parameters.AddWithValue("@DienTich", pt.DienTich);
                cmd.Parameters.AddWithValue("@GiaThue", pt.GiaThue);
                cmd.Parameters.AddWithValue("@SoNguoi", pt.SoNguoiToiDa);
                cmd.Parameters.AddWithValue("@TrangThai", pt.TrangThai);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool HasLienKetDuLieu(int maPhong, out string lyDo)
        {
            lyDo = "";
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                conn.Open();

                SqlCommand cmd1 = new SqlCommand("SELECT COUNT(*) FROM HopDong WHERE MaPhong = @Ma", conn);
                cmd1.Parameters.AddWithValue("@Ma", maPhong);
                if ((int)cmd1.ExecuteScalar() > 0)
                {
                    lyDo = "Không thể xóa! Phòng này đã có lịch sử hợp đồng thuê.";
                    return true;
                }

                SqlCommand cmd2 = new SqlCommand("SELECT COUNT(*) FROM ChiSoDienNuoc WHERE MaPhong = @Ma", conn);
                cmd2.Parameters.AddWithValue("@Ma", maPhong);
                if ((int)cmd2.ExecuteScalar() > 0)
                {
                    lyDo = "Không thể xóa! Phòng này đã có dữ liệu chỉ số điện nước.";
                    return true;
                }

                SqlCommand cmd3 = new SqlCommand("SELECT COUNT(*) FROM NguoiThue WHERE MaPhong = @Ma", conn);
                cmd3.Parameters.AddWithValue("@Ma", maPhong);
                if ((int)cmd3.ExecuteScalar() > 0)
                {
                    lyDo = "Không thể xóa! Đang có người thuê được gán vào phòng này.";
                    return true;
                }
            }
            return false;
        }
        public bool Delete(int maPhong)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                string query = "DELETE FROM PhongTro WHERE MaPhong = @MaPhong";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaPhong", maPhong);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}