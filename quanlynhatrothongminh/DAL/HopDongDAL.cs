using System;
using System.Data;
using System.Data.SqlClient;
using quanlynhatrothongminh.DTO;

namespace quanlynhatrothongminh.DAL
{
    public class HopDongDAL
    {
        public DataTable GetAll(string trangThai, string tuKhoa)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                string query = @"SELECT hd.MaHopDong, hd.MaPhong, hd.MaNguoiThue,
                                        p.TenPhong, k.TenKhuTro, nt.HoTen AS TenNguoiThue, nt.SoDienThoai,
                                        hd.NgayBatDau, hd.NgayKetThuc, hd.TienCoc, hd.GiaThueThoaThuan, hd.TrangThai
                                 FROM HopDong hd
                                 INNER JOIN PhongTro p ON hd.MaPhong = p.MaPhong
                                 INNER JOIN KhuTro k ON p.MaKhuTro = k.MaKhuTro
                                 INNER JOIN NguoiThue nt ON hd.MaNguoiThue = nt.MaNguoiThue
                                 WHERE 1=1";

                if (!string.IsNullOrEmpty(trangThai) && trangThai != "Tất cả")
                    query += " AND hd.TrangThai = @TrangThai";

                if (!string.IsNullOrEmpty(tuKhoa))
                    query += " AND (p.TenPhong LIKE @TuKhoa OR nt.HoTen LIKE @TuKhoa OR nt.SoDienThoai LIKE @TuKhoa)";

                SqlCommand cmd = new SqlCommand(query, conn);
                if (!string.IsNullOrEmpty(trangThai) && trangThai != "Tất cả")
                    cmd.Parameters.AddWithValue("@TrangThai", trangThai);
                if (!string.IsNullOrEmpty(tuKhoa))
                    cmd.Parameters.AddWithValue("@TuKhoa", "%" + tuKhoa + "%");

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

        public DataTable GetNguoiThue()
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                string query = "SELECT MaNguoiThue, (HoTen + ' - ' + SoDienThoai) AS HienThiNguoiThue FROM NguoiThue";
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
                    string qInsert = @"INSERT INTO HopDong (MaPhong, MaNguoiThue, NgayBatDau, NgayKetThuc, TienCoc, GiaThueThoaThuan, TrangThai)
                                       VALUES (@MaPhong, @MaNT, @NgayBD, @NgayKT, @TienCoc, @GiaThue, N'DangHieuLuc')";
                    SqlCommand cmd1 = new SqlCommand(qInsert, conn, tran);
                    cmd1.Parameters.AddWithValue("@MaPhong", hd.MaPhong);
                    cmd1.Parameters.AddWithValue("@MaNT", hd.MaNguoiThue);
                    cmd1.Parameters.AddWithValue("@NgayBD", hd.NgayBatDau);
                    cmd1.Parameters.AddWithValue("@NgayKT", hd.NgayKetThuc);
                    cmd1.Parameters.AddWithValue("@TienCoc", hd.TienCoc);
                    cmd1.Parameters.AddWithValue("@GiaThue", hd.GiaThueThoaThuan);
                    cmd1.ExecuteNonQuery();

                    string qUpdatePhong = "UPDATE PhongTro SET TrangThai = N'DangThue' WHERE MaPhong = @MaPhong";
                    SqlCommand cmd2 = new SqlCommand(qUpdatePhong, conn, tran);
                    cmd2.Parameters.AddWithValue("@MaPhong", hd.MaPhong);
                    cmd2.ExecuteNonQuery();

                    string qUpdateNT = @"UPDATE NguoiThue 
                                         SET MaPhong = @MaPhong, TrangThai = N'DangO', NgayVaoO = ISNULL(NgayVaoO, @NgayBD) 
                                         WHERE MaNguoiThue = @MaNT";
                    SqlCommand cmd3 = new SqlCommand(qUpdateNT, conn, tran);
                    cmd3.Parameters.AddWithValue("@MaPhong", hd.MaPhong);
                    cmd3.Parameters.AddWithValue("@NgayBD", hd.NgayBatDau.Date);
                    cmd3.Parameters.AddWithValue("@MaNT", hd.MaNguoiThue);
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
                                 SET NgayBatDau = @NgayBD, NgayKetThuc = @NgayKT, TienCoc = @TienCoc, GiaThueThoaThuan = @GiaThue
                                 WHERE MaHopDong = @MaHD";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaHD", hd.MaHopDong);
                cmd.Parameters.AddWithValue("@NgayBD", hd.NgayBatDau);
                cmd.Parameters.AddWithValue("@NgayKT", hd.NgayKetThuc);
                cmd.Parameters.AddWithValue("@TienCoc", hd.TienCoc);
                cmd.Parameters.AddWithValue("@GiaThue", hd.GiaThueThoaThuan);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool ThanhLy(int maHopDong, int maPhong)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                conn.Open();
                SqlTransaction tran = conn.BeginTransaction();
                try
                {
                    SqlCommand cmdGetNT = new SqlCommand("SELECT MaNguoiThue FROM HopDong WHERE MaHopDong = @MaHD", conn, tran);
                    cmdGetNT.Parameters.AddWithValue("@MaHD", maHopDong);
                    object ntObj = cmdGetNT.ExecuteScalar();

                    string qHD = "UPDATE HopDong SET TrangThai = N'DaThanhLy', NgayKetThuc = GETDATE() WHERE MaHopDong = @MaHD";
                    SqlCommand cmd1 = new SqlCommand(qHD, conn, tran);
                    cmd1.Parameters.AddWithValue("@MaHD", maHopDong);
                    cmd1.ExecuteNonQuery();

                    string qPhong = "UPDATE PhongTro SET TrangThai = N'Trong' WHERE MaPhong = @MaPhong";
                    SqlCommand cmd2 = new SqlCommand(qPhong, conn, tran);
                    cmd2.Parameters.AddWithValue("@MaPhong", maPhong);
                    cmd2.ExecuteNonQuery();

                    if (ntObj != null && ntObj != DBNull.Value)
                    {
                        int maNT = Convert.ToInt32(ntObj);
                        SqlCommand cmdCheck = new SqlCommand("SELECT COUNT(*) FROM HopDong WHERE MaNguoiThue = @MaNT AND TrangThai = N'DangHieuLuc'", conn, tran);
                        cmdCheck.Parameters.AddWithValue("@MaNT", maNT);
                        if ((int)cmdCheck.ExecuteScalar() == 0)
                        {
                            SqlCommand cmd3 = new SqlCommand("UPDATE NguoiThue SET MaPhong = NULL, TrangThai = N'DaTraPhong' WHERE MaNguoiThue = @MaNT", conn, tran);
                            cmd3.Parameters.AddWithValue("@MaNT", maNT);
                            cmd3.ExecuteNonQuery();
                        }
                    }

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

        public bool Delete(int maHopDong, int maPhong, string trangThai)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                conn.Open();
                SqlTransaction tran = conn.BeginTransaction();
                try
                {
                    SqlCommand cmdGetNT = new SqlCommand("SELECT MaNguoiThue FROM HopDong WHERE MaHopDong = @MaHD", conn, tran);
                    cmdGetNT.Parameters.AddWithValue("@MaHD", maHopDong);
                    object ntObj = cmdGetNT.ExecuteScalar();

                    string qDel = "DELETE FROM HopDong WHERE MaHopDong = @MaHD";
                    SqlCommand cmd1 = new SqlCommand(qDel, conn, tran);
                    cmd1.Parameters.AddWithValue("@MaHD", maHopDong);
                    cmd1.ExecuteNonQuery();

                    if (trangThai == "DangHieuLuc")
                    {
                        string qPhong = "UPDATE PhongTro SET TrangThai = N'Trong' WHERE MaPhong = @MaPhong";
                        SqlCommand cmd2 = new SqlCommand(qPhong, conn, tran);
                        cmd2.Parameters.AddWithValue("@MaPhong", maPhong);
                        cmd2.ExecuteNonQuery();

                        if (ntObj != null && ntObj != DBNull.Value)
                        {
                            int maNT = Convert.ToInt32(ntObj);
                            SqlCommand cmdCheck = new SqlCommand("SELECT COUNT(*) FROM HopDong WHERE MaNguoiThue = @MaNT AND TrangThai = N'DangHieuLuc'", conn, tran);
                            cmdCheck.Parameters.AddWithValue("@MaNT", maNT);
                            if ((int)cmdCheck.ExecuteScalar() == 0)
                            {
                                SqlCommand cmd3 = new SqlCommand("UPDATE NguoiThue SET MaPhong = NULL, TrangThai = N'DaTraPhong' WHERE MaNguoiThue = @MaNT", conn, tran);
                                cmd3.Parameters.AddWithValue("@MaNT", maNT);
                                cmd3.ExecuteNonQuery();
                            }
                        }
                    }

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
    }
}