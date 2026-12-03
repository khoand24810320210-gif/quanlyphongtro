using System;
using System.Data;
using System.Data.SqlClient;
using quanlynhatrothongminh.DTO;

namespace quanlynhatrothongminh.DAL
{
    public class ThanhToanThongKeDAL
    {
        public DataTable GetHoaDonChuaThanhToan(int? thang, int? nam, string tuKhoa)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                string query = @"SELECT h.MaHoaDon, k.TenKhuTro, p.TenPhong, nt.HoTen AS TenNguoiThue, nt.SoDienThoai,
                                        h.Thang, h.Nam, h.NgayLap, h.TienPhong, h.TienDien, h.TienNuoc, 
                                        h.TienDichVu, h.TongTien, h.TrangThai
                                 FROM HoaDon h
                                 INNER JOIN HopDong hd ON h.MaHopDong = hd.MaHopDong
                                 INNER JOIN PhongTro p ON hd.MaPhong = p.MaPhong
                                 INNER JOIN KhuTro k ON p.MaKhuTro = k.MaKhuTro
                                 INNER JOIN NguoiThue nt ON hd.MaNguoiThue = nt.MaNguoiThue
                                 WHERE h.TrangThai = N'ChuaThanhToan'";

                if (thang.HasValue && thang.Value > 0)
                    query += " AND h.Thang = @Thang";
                if (nam.HasValue && nam.Value > 0)
                    query += " AND h.Nam = @Nam";
                if (!string.IsNullOrWhiteSpace(tuKhoa))
                    query += " AND (p.TenPhong LIKE @TuKhoa OR nt.HoTen LIKE @TuKhoa OR nt.SoDienThoai LIKE @TuKhoa)";

                query += " ORDER BY h.Nam DESC, h.Thang DESC, h.MaHoaDon DESC";

                SqlCommand cmd = new SqlCommand(query, conn);
                if (thang.HasValue && thang.Value > 0)
                    cmd.Parameters.AddWithValue("@Thang", thang.Value);
                if (nam.HasValue && nam.Value > 0)
                    cmd.Parameters.AddWithValue("@Nam", nam.Value);
                if (!string.IsNullOrWhiteSpace(tuKhoa))
                    cmd.Parameters.AddWithValue("@TuKhoa", "%" + tuKhoa.Trim() + "%");

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            return dt;
        }

        public DataTable GetLichSuThanhToan(int? thang, int? nam)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                string query = @"SELECT tt.MaThanhToan, tt.MaHoaDon, k.TenKhuTro, p.TenPhong, nt.HoTen AS TenNguoiThue,
                                        h.Thang, h.Nam, tt.SoTien, tt.HinhThuc, tt.NgayThanhToan, tt.NguoiThu, tt.GhiChu
                                 FROM ThanhToan tt
                                 INNER JOIN HoaDon h ON tt.MaHoaDon = h.MaHoaDon
                                 INNER JOIN HopDong hd ON h.MaHopDong = hd.MaHopDong
                                 INNER JOIN PhongTro p ON hd.MaPhong = p.MaPhong
                                 INNER JOIN KhuTro k ON p.MaKhuTro = k.MaKhuTro
                                 INNER JOIN NguoiThue nt ON hd.MaNguoiThue = nt.MaNguoiThue
                                 WHERE 1 = 1";

                if (thang.HasValue && thang.Value > 0)
                    query += " AND h.Thang = @Thang";
                if (nam.HasValue && nam.Value > 0)
                    query += " AND h.Nam = @Nam";

                query += " ORDER BY tt.NgayThanhToan DESC, tt.MaThanhToan DESC";

                SqlCommand cmd = new SqlCommand(query, conn);
                if (thang.HasValue && thang.Value > 0)
                    cmd.Parameters.AddWithValue("@Thang", thang.Value);
                if (nam.HasValue && nam.Value > 0)
                    cmd.Parameters.AddWithValue("@Nam", nam.Value);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            return dt;
        }

        public string XacNhanThanhToan(ThanhToanDTO tt)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                conn.Open();
                SqlTransaction tran = conn.BeginTransaction();
                try
                {
                    string qCheck = "SELECT TrangThai, TongTien FROM HoaDon WHERE MaHoaDon = @MaHD";
                    SqlCommand cmdCheck = new SqlCommand(qCheck, conn, tran);
                    cmdCheck.Parameters.AddWithValue("@MaHD", tt.MaHoaDon);

                    string trangThai = "";
                    decimal tongTien = 0;
                    using (SqlDataReader dr = cmdCheck.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            trangThai = dr["TrangThai"].ToString();
                            tongTien = Convert.ToDecimal(dr["TongTien"]);
                        }
                        else
                        {
                            tran.Rollback();
                            return "Không tìm thấy hóa đơn này!";
                        }
                    }

                    if (trangThai == "DaThanhToan")
                    {
                        tran.Rollback();
                        return "Hóa đơn này đã được thanh toán trước đó rồi!";
                    }

                    string qUpdateHD = "UPDATE HoaDon SET TrangThai = N'DaThanhToan' WHERE MaHoaDon = @MaHD";
                    SqlCommand cmdUp = new SqlCommand(qUpdateHD, conn, tran);
                    cmdUp.Parameters.AddWithValue("@MaHD", tt.MaHoaDon);
                    cmdUp.ExecuteNonQuery();

                    string qInsertTT = @"INSERT INTO ThanhToan (MaHoaDon, NgayThanhToan, SoTien, HinhThuc, NguoiThu, GhiChu)
                                         VALUES (@MaHD, GETDATE(), @SoTien, @HinhThuc, @NguoiThu, @GhiChu)";
                    SqlCommand cmdIn = new SqlCommand(qInsertTT, conn, tran);
                    cmdIn.Parameters.AddWithValue("@MaHD", tt.MaHoaDon);
                    cmdIn.Parameters.AddWithValue("@SoTien", tongTien);
                    cmdIn.Parameters.AddWithValue("@HinhThuc", tt.HinhThuc);
                    cmdIn.Parameters.AddWithValue("@NguoiThu", string.IsNullOrWhiteSpace(tt.NguoiThu) ? (object)DBNull.Value : tt.NguoiThu);
                    cmdIn.Parameters.AddWithValue("@GhiChu", string.IsNullOrWhiteSpace(tt.GhiChu) ? (object)DBNull.Value : tt.GhiChu);
                    cmdIn.ExecuteNonQuery();

                    tran.Commit();
                    return "OK";
                }
                catch (Exception ex)
                {
                    tran.Rollback();
                    return "Lỗi khi thanh toán: " + ex.Message;
                }
            }
        }

        public bool HuyThanhToan(int maThanhToan, int maHoaDon)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                conn.Open();
                SqlTransaction tran = conn.BeginTransaction();
                try
                {
                    string qDel = "DELETE FROM ThanhToan WHERE MaThanhToan = @MaTT";
                    SqlCommand cmd1 = new SqlCommand(qDel, conn, tran);
                    cmd1.Parameters.AddWithValue("@MaTT", maThanhToan);
                    cmd1.ExecuteNonQuery();

                    string qUp = "UPDATE HoaDon SET TrangThai = N'ChuaThanhToan' WHERE MaHoaDon = @MaHD";
                    SqlCommand cmd2 = new SqlCommand(qUp, conn, tran);
                    cmd2.Parameters.AddWithValue("@MaHD", maHoaDon);
                    cmd2.ExecuteNonQuery();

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

        public ThongKeTongQuanDTO GetThongKeTongQuan(int nam)
        {
            ThongKeTongQuanDTO tk = new ThongKeTongQuanDTO();
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                conn.Open();

                string qPhong = @"SELECT 
                                    COUNT(*) AS Tong,
                                    ISNULL(SUM(CASE WHEN TrangThai = N'DangThue' THEN 1 ELSE 0 END), 0) AS DangThue,
                                    ISNULL(SUM(CASE WHEN TrangThai = N'Trong' THEN 1 ELSE 0 END), 0) AS Trong,
                                    ISNULL(SUM(CASE WHEN TrangThai = N'BaoTri' THEN 1 ELSE 0 END), 0) AS BaoTri
                                  FROM PhongTro";
                using (SqlCommand cmd = new SqlCommand(qPhong, conn))
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        tk.TongSoPhong = Convert.ToInt32(dr["Tong"]);
                        tk.PhongDangThue = Convert.ToInt32(dr["DangThue"]);
                        tk.PhongTrong = Convert.ToInt32(dr["Trong"]);
                        tk.PhongBaoTri = Convert.ToInt32(dr["BaoTri"]);
                    }
                }

                string qHD = "SELECT COUNT(*) FROM HopDong WHERE TrangThai = N'DangHieuLuc'";
                using (SqlCommand cmd = new SqlCommand(qHD, conn))
                {
                    tk.HopDongHieuLuc = Convert.ToInt32(cmd.ExecuteScalar());
                }

                string qTien = @"SELECT 
                                    ISNULL((SELECT SUM(TongTien) FROM HoaDon WHERE Nam = @Nam AND TrangThai = N'DaThanhToan'), 0) AS DoanhThuNam,
                                    ISNULL((SELECT SUM(TongTien) FROM HoaDon WHERE TrangThai = N'ChuaThanhToan'), 0) AS TongCongNo";
                using (SqlCommand cmd = new SqlCommand(qTien, conn))
                {
                    cmd.Parameters.AddWithValue("@Nam", nam);
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            tk.DoanhThuNam = Convert.ToDecimal(dr["DoanhThuNam"]);
                            tk.TongCongNo = Convert.ToDecimal(dr["TongCongNo"]);
                        }
                    }
                }
            }
            return tk;
        }

        public DataTable GetDoanhThuTheoThang(int nam)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                string query = @"SELECT 
                                    Thang,
                                    COUNT(*) AS SoHoaDon,
                                    ISNULL(SUM(TienPhong), 0) AS TienPhong,
                                    ISNULL(SUM(TienDien), 0) AS TienDien,
                                    ISNULL(SUM(TienNuoc), 0) AS TienNuoc,
                                    ISNULL(SUM(TienDichVu), 0) AS TienDichVu,
                                    ISNULL(SUM(CASE WHEN TrangThai = N'DaThanhToan' THEN TongTien ELSE 0 END), 0) AS DaThu,
                                    ISNULL(SUM(CASE WHEN TrangThai = N'ChuaThanhToan' THEN TongTien ELSE 0 END), 0) AS ChuaThu,
                                    ISNULL(SUM(TongTien), 0) AS TongPhatSinh
                                 FROM HoaDon
                                 WHERE Nam = @Nam
                                 GROUP BY Thang
                                 ORDER BY Thang";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Nam", nam);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            return dt;
        }
    }
}