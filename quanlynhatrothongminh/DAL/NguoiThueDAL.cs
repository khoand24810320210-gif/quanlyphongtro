using System;
using System.Data;
using System.Data.SqlClient;
using quanlynhatrothongminh.DTO;

namespace quanlynhatrothongminh.DAL
{
    public class NguoiThueDAL
    {
        public DataTable GetAll()
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                string query = @"SELECT n.MaNguoiThue, n.MaPhong, 
                                        ISNULL(p.TenPhong, N'Chưa xếp phòng') AS TenPhong, 
                                        n.HoTen, n.CCCD, n.SoDienThoai, n.QueQuan, n.NgayVaoO, n.TrangThai 
                                 FROM NguoiThue n 
                                 LEFT JOIN PhongTro p ON n.MaPhong = p.MaPhong";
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
                string query = @"SELECT n.MaNguoiThue, n.MaPhong, 
                                        ISNULL(p.TenPhong, N'Chưa xếp phòng') AS TenPhong, 
                                        n.HoTen, n.CCCD, n.SoDienThoai, n.QueQuan, n.NgayVaoO, n.TrangThai 
                                 FROM NguoiThue n 
                                 LEFT JOIN PhongTro p ON n.MaPhong = p.MaPhong
                                 WHERE (n.HoTen LIKE @kw OR n.CCCD LIKE @kw OR n.SoDienThoai LIKE @kw OR p.TenPhong LIKE @kw)";
                if (!string.IsNullOrEmpty(trangThai) && trangThai != "Tất cả")
                    query += " AND n.TrangThai = @tt";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@kw", "%" + keyword + "%");
                if (!string.IsNullOrEmpty(trangThai) && trangThai != "Tất cả")
                    cmd.Parameters.AddWithValue("@tt", trangThai);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            return dt;
        }

        public bool CheckTrungCCCD(string cccd, int excludeMaNguoiThue = 0)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                string query = "SELECT COUNT(*) FROM NguoiThue WHERE CCCD = @CCCD AND MaNguoiThue <> @ExcludeMa";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@CCCD", cccd);
                cmd.Parameters.AddWithValue("@ExcludeMa", excludeMaNguoiThue);
                conn.Open();
                return (int)cmd.ExecuteScalar() > 0;
            }
        }

        public bool Insert(NguoiThueDTO nt)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                string query = @"INSERT INTO NguoiThue (MaPhong, HoTen, CCCD, SoDienThoai, QueQuan, NgayVaoO, TrangThai) 
                                 VALUES (@MaPhong, @HoTen, @CCCD, @SDT, @QueQuan, @NgayVaoO, @TrangThai)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaPhong", nt.MaPhong.HasValue ? (object)nt.MaPhong.Value : DBNull.Value);
                cmd.Parameters.AddWithValue("@HoTen", nt.HoTen);
                cmd.Parameters.AddWithValue("@CCCD", nt.CCCD);
                cmd.Parameters.AddWithValue("@SDT", nt.SoDienThoai);
                cmd.Parameters.AddWithValue("@QueQuan", string.IsNullOrWhiteSpace(nt.QueQuan) ? (object)DBNull.Value : nt.QueQuan);
                cmd.Parameters.AddWithValue("@NgayVaoO", nt.NgayVaoO.HasValue ? (object)nt.NgayVaoO.Value.Date : DBNull.Value);
                cmd.Parameters.AddWithValue("@TrangThai", nt.TrangThai);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Update(NguoiThueDTO nt)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                string query = @"UPDATE NguoiThue 
                                 SET MaPhong = @MaPhong, HoTen = @HoTen, CCCD = @CCCD, SoDienThoai = @SDT, 
                                     QueQuan = @QueQuan, NgayVaoO = @NgayVaoO, TrangThai = @TrangThai 
                                 WHERE MaNguoiThue = @MaNT";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaNT", nt.MaNguoiThue);
                cmd.Parameters.AddWithValue("@MaPhong", nt.MaPhong.HasValue ? (object)nt.MaPhong.Value : DBNull.Value);
                cmd.Parameters.AddWithValue("@HoTen", nt.HoTen);
                cmd.Parameters.AddWithValue("@CCCD", nt.CCCD);
                cmd.Parameters.AddWithValue("@SDT", nt.SoDienThoai);
                cmd.Parameters.AddWithValue("@QueQuan", string.IsNullOrWhiteSpace(nt.QueQuan) ? (object)DBNull.Value : nt.QueQuan);
                cmd.Parameters.AddWithValue("@NgayVaoO", nt.NgayVaoO.HasValue ? (object)nt.NgayVaoO.Value.Date : DBNull.Value);
                cmd.Parameters.AddWithValue("@TrangThai", nt.TrangThai);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool HasHopDong(int maNguoiThue)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                string query = "SELECT COUNT(*) FROM HopDong WHERE MaNguoiThue = @MaNT";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaNT", maNguoiThue);
                conn.Open();
                return (int)cmd.ExecuteScalar() > 0;
            }
        }
        public bool Delete(int maNguoiThue)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                string query = "DELETE FROM NguoiThue WHERE MaNguoiThue = @MaNT";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaNT", maNguoiThue);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}