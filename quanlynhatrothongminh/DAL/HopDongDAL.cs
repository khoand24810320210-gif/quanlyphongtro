using System;
using System.Data;
using System.Data.SqlClient;
using quanlynhatrothongminh.DTO;

namespace quanlynhatrothongminh.DAL
{
    public class HopDongDAL
    {
        public DataTable GetAll()
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                string query = @"SELECT hd.MaHopDong, hd.MaPhong, p.TenPhong, k.TenKhuTro,
                                        hd.MaNguoiThue, nt.HoTen AS TenNguoiThue, nt.SoDienThoai,
                                        hd.NgayBatDau, hd.NgayKetThuc, hd.TienCoc, 
                                        hd.GiaThueThoaThuan, hd.TrangThai
                                 FROM HopDong hd
                                 INNER JOIN PhongTro p ON hd.MaPhong = p.MaPhong
                                 INNER JOIN KhuTro k ON p.MaKhuTro = k.MaKhuTro
                                 INNER JOIN NguoiThue nt ON hd.MaNguoiThue = nt.MaNguoiThue";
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
                string query = @"SELECT hd.MaHopDong, hd.MaPhong, p.TenPhong, k.TenKhuTro,
                                        hd.MaNguoiThue, nt.HoTen AS TenNguoiThue, nt.SoDienThoai,
                                        hd.NgayBatDau, hd.NgayKetThuc, hd.TienCoc, 
                                        hd.GiaThueThoaThuan, hd.TrangThai
                                 FROM HopDong hd
                                 INNER JOIN PhongTro p ON hd.MaPhong = p.MaPhong
                                 INNER JOIN KhuTro k ON p.MaKhuTro = k.MaKhuTro
                                 INNER JOIN NguoiThue nt ON hd.MaNguoiThue = nt.MaNguoiThue
                                 WHERE (p.TenPhong LIKE @kw OR nt.HoTen LIKE @kw OR nt.SoDienThoai LIKE @kw)";
                if (!string.IsNullOrEmpty(trangThai) && trangThai != "Tất cả")
                    query += " AND hd.TrangThai = @tt";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@kw", "%" + keyword + "%");
                if (!string.IsNullOrEmpty(trangThai) && trangThai != "Tất cả")
                    cmd.Parameters.AddWithValue("@tt", trangThai);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            return dt;
        }

        public DataTable GetPhongTrong()
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                string query = @"SELECT p.MaPhong, (k.TenKhuTro + ' - ' + p.TenPhong) AS HienThiPhong, p.GiaThue 
                                 FROM PhongTro p 
                                 INNER JOIN KhuTro k ON p.MaKhuTro = k.MaKhuTro
                                 WHERE p.TrangThai = N'Trong'";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                da.Fill(dt);
            }
            return dt;
        }

        public DataTable GetNguoiThueChuaCoPhong()
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                string query = @"SELECT MaNguoiThue, (HoTen + ' - ' + SoDienThoai) AS HienThiKhach 
                                 FROM NguoiThue 
                                 WHERE MaPhong IS NULL";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                da.Fill(dt);
            }
            return dt;
        }

        public bool Insert(HopDongDTO hd)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                conn.Open();
                SqlTransaction tran = conn.BeginTransaction();
                try
                {
                    // 1. Thêm hợp đồng
                    string q1 = @"INSERT INTO HopDong (MaPhong, MaNguoiThue, NgayBatDau, NgayKetThuc, TienCoc, GiaThueThoaThuan, TrangThai)
                                  VALUES (@MaPhong, @MaNguoiThue, @NgayBD, @NgayKT, @TienCoc, @GiaThue, N'DangHieuLuc')";
                    SqlCommand cmd1 = new SqlCommand(q1, conn, tran);
                    cmd1.Parameters.AddWithValue("@MaPhong", hd.MaPhong);
                    cmd1.Parameters.AddWithValue("@MaNguoiThue", hd.MaNguoiThue);
                    cmd1.Parameters.AddWithValue("@NgayBD", hd.NgayBatDau.Date);
                    cmd1.Parameters.AddWithValue("@NgayKT", hd.NgayKetThuc.Date);
                    cmd1.Parameters.AddWithValue("@TienCoc", hd.TienCoc);
                    cmd1.Parameters.AddWithValue("@GiaThue", hd.GiaThueThoaThuan);
                    cmd1.ExecuteNonQuery();

                    // 2. Cập nhật trạng thái phòng sang DangThue
                    string q2 = "UPDATE PhongTro SET TrangThai = N'DangThue' WHERE MaPhong = @MaPhong";
                    SqlCommand cmd2 = new SqlCommand(q2, conn, tran);
                    cmd2.Parameters.AddWithValue("@MaPhong", hd.MaPhong);
                    cmd2.ExecuteNonQuery();

                    // 3. Gắn MaPhong và ngày vào ở cho NguoiThue
                    string q3 = "UPDATE NguoiThue SET MaPhong = @MaPhong, NgayVaoO = @NgayBD, TrangThai = N'DangO' WHERE MaNguoiThue = @MaNguoiThue";
                    SqlCommand cmd3 = new SqlCommand(q3, conn, tran);
                    cmd3.Parameters.AddWithValue("@MaPhong", hd.MaPhong);
                    cmd3.Parameters.AddWithValue("@NgayBD", hd.NgayBatDau.Date);
                    cmd3.Parameters.AddWithValue("@MaNguoiThue", hd.MaNguoiThue);
                    cmd3.ExecuteNonQuery();

                    tran.Commit();
                    return true;
                }
                catch
                {
                    tran.Rollback();
                    return false;
                }
            }
        }

        public bool Update(HopDongDTO hd)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                string query = @"UPDATE HopDong 
                                 SET NgayBatDau = @NgayBD, NgayKetThuc = @NgayKT, 
                                     TienCoc = @TienCoc, GiaThueThoaThuan = @GiaThue
                                 WHERE MaHopDong = @MaHD";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaHD", hd.MaHopDong);
                cmd.Parameters.AddWithValue("@NgayBD", hd.NgayBatDau.Date);
                cmd.Parameters.AddWithValue("@NgayKT", hd.NgayKetThuc.Date);
                cmd.Parameters.AddWithValue("@TienCoc", hd.TienCoc);
                cmd.Parameters.AddWithValue("@GiaThue", hd.GiaThueThoaThuan);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool ThanhLyHopDong(int maHopDong, int maPhong, int maNguoiThue)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                conn.Open();
                SqlTransaction tran = conn.BeginTransaction();
                try
                {
                    // 1. Đổi trạng thái hợp đồng thành DaThanhLy
                    string q1 = "UPDATE HopDong SET TrangThai = N'DaThanhLy', NgayKetThuc = GETDATE() WHERE MaHopDong = @MaHD";
                    SqlCommand cmd1 = new SqlCommand(q1, conn, tran);
                    cmd1.Parameters.AddWithValue("@MaHD", maHopDong);
                    cmd1.ExecuteNonQuery();

                    // 2. Trả phòng về trạng thái Trong
                    string q2 = "UPDATE PhongTro SET TrangThai = N'Trong' WHERE MaPhong = @MaPhong";
                    SqlCommand cmd2 = new SqlCommand(q2, conn, tran);
                    cmd2.Parameters.AddWithValue("@MaPhong", maPhong);
                    cmd2.ExecuteNonQuery();

                    // 3. Cập nhật khách thuê thành DaTraPhong và gỡ khỏi phòng
                    string q3 = "UPDATE NguoiThue SET MaPhong = NULL, TrangThai = N'DaTraPhong' WHERE MaNguoiThue = @MaNguoiThue";
                    SqlCommand cmd3 = new SqlCommand(q3, conn, tran);
                    cmd3.Parameters.AddWithValue("@MaNguoiThue", maNguoiThue);
                    cmd3.ExecuteNonQuery();

                    tran.Commit();
                    return true;
                }
                catch
                {
                    tran.Rollback();
                    return false;
                }
            }
        }

        public bool Delete(int maHopDong)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                string query = "DELETE FROM HopDong WHERE MaHopDong = @MaHD";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaHD", maHopDong);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}