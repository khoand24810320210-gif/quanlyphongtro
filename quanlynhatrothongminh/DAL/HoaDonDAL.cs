using System;
using System.Data;
using System.Data.SqlClient;

namespace quanlynhatrothongminh.DAL
{
    public class HoaDonDAL
    {
        public DataTable GetByThangNam(int thang, int nam, string trangThai)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                string query = @"SELECT hd_bill.MaHoaDon, hd_bill.MaHopDong, p.TenPhong, k.TenKhuTro,
                                        nt.HoTen AS TenNguoiThue, hd_bill.Thang, hd_bill.Nam, hd_bill.NgayLap,
                                        hd_bill.TienPhong, hd_bill.TienDien, hd_bill.TienNuoc, 
                                        hd_bill.TienDichVu, hd_bill.TongTien, hd_bill.TrangThai
                                 FROM HoaDon hd_bill
                                 INNER JOIN HopDong hd ON hd_bill.MaHopDong = hd.MaHopDong
                                 INNER JOIN PhongTro p ON hd.MaPhong = p.MaPhong
                                 INNER JOIN KhuTro k ON p.MaKhuTro = k.MaKhuTro
                                 INNER JOIN NguoiThue nt ON hd.MaNguoiThue = nt.MaNguoiThue
                                 WHERE hd_bill.Thang = @Thang AND hd_bill.Nam = @Nam";

                if (!string.IsNullOrEmpty(trangThai) && trangThai != "Tất cả")
                    query += " AND hd_bill.TrangThai = @TrangThai";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Thang", thang);
                cmd.Parameters.AddWithValue("@Nam", nam);
                if (!string.IsNullOrEmpty(trangThai) && trangThai != "Tất cả")
                    cmd.Parameters.AddWithValue("@TrangThai", trangThai);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            return dt;
        }

        public DataTable GetPhongCoHopDongHieuLuc()
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                string query = @"SELECT hd.MaHopDong, p.MaPhong, 
                                        (k.TenKhuTro + ' - ' + p.TenPhong + ' (' + nt.HoTen + ')') AS HienThi
                                 FROM HopDong hd
                                 INNER JOIN PhongTro p ON hd.MaPhong = p.MaPhong
                                 INNER JOIN KhuTro k ON p.MaKhuTro = k.MaKhuTro
                                 INNER JOIN NguoiThue nt ON hd.MaNguoiThue = nt.MaNguoiThue
                                 WHERE hd.TrangThai = N'DangHieuLuc'";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                da.Fill(dt);
            }
            return dt;
        }

        // Tự động lấy dữ liệu Hợp đồng + Chỉ số điện nước + Đơn giá để lập hóa đơn
        public string LapHoaDonTuDong(int maHopDong, int thang, int nam)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                conn.Open();

                // 1. Kiểm tra đã xuất hóa đơn tháng này chưa
                string qCheck = "SELECT COUNT(*) FROM HoaDon WHERE MaHopDong = @MaHD AND Thang = @Thang AND Nam = @Nam";
                SqlCommand cmdCheck = new SqlCommand(qCheck, conn);
                cmdCheck.Parameters.AddWithValue("@MaHD", maHopDong);
                cmdCheck.Parameters.AddWithValue("@Thang", thang);
                cmdCheck.Parameters.AddWithValue("@Nam", nam);
                if ((int)cmdCheck.ExecuteScalar() > 0)
                    return $"Hợp đồng này đã được lập hóa đơn tháng {thang}/{nam} rồi!";

                // 2. Lấy MaPhong và GiaThueThoaThuan từ HopDong
                string qHD = "SELECT MaPhong, GiaThueThoaThuan FROM HopDong WHERE MaHopDong = @MaHD";
                SqlCommand cmdHD = new SqlCommand(qHD, conn);
                cmdHD.Parameters.AddWithValue("@MaHD", maHopDong);
                int maPhong = 0;
                decimal tienPhong = 0;
                using (SqlDataReader dr = cmdHD.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        maPhong = Convert.ToInt32(dr["MaPhong"]);
                        tienPhong = Convert.ToDecimal(dr["GiaThueThoaThuan"]);
                    }
                    else return "Không tìm thấy thông tin hợp đồng!";
                }

                // 3. Lấy chỉ số điện nước tháng này của phòng
                string qCS = "SELECT DienCu, DienMoi, NuocCu, NuocMoi, PhiDichVuKhac FROM ChiSoDienNuoc WHERE MaPhong = @MaPhong AND Thang = @Thang AND Nam = @Nam";
                SqlCommand cmdCS = new SqlCommand(qCS, conn);
                cmdCS.Parameters.AddWithValue("@MaPhong", maPhong);
                cmdCS.Parameters.AddWithValue("@Thang", thang);
                cmdCS.Parameters.AddWithValue("@Nam", nam);
                int soDien = 0, soNuoc = 0;
                decimal phiDVKhac = 0;
                using (SqlDataReader dr = cmdCS.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        soDien = Convert.ToInt32(dr["DienMoi"]) - Convert.ToInt32(dr["DienCu"]);
                        soNuoc = Convert.ToInt32(dr["NuocMoi"]) - Convert.ToInt32(dr["NuocCu"]);
                        phiDVKhac = Convert.ToDecimal(dr["PhiDichVuKhac"]);
                    }
                    else return $"Phòng này chưa được ghi chỉ số điện nước tháng {thang}/{nam}! Hãy nhập bên Form Điện Nước trước.";
                }

                // 4. Lấy đơn giá điện (kWh) và nước (Khối) từ bảng DichVu
                decimal donGiaDien = LayDonGiaTheoDonVi(conn, "kWh", 3500);
                decimal donGiaNuoc = LayDonGiaTheoDonVi(conn, "Khối", 20000);

                decimal tienDien = soDien * donGiaDien;
                decimal tienNuoc = soNuoc * donGiaNuoc;
                decimal tongTien = tienPhong + tienDien + tienNuoc + phiDVKhac;

                // 5. Thêm mới vào bảng HoaDon
                string qInsert = @"INSERT INTO HoaDon (MaHopDong, Thang, Nam, NgayLap, TienPhong, TienDien, TienNuoc, TienDichVu, TongTien, TrangThai)
                                   VALUES (@MaHD, @Thang, @Nam, GETDATE(), @TienPhong, @TienDien, @TienNuoc, @TienDV, @TongTien, N'ChuaThanhToan')";
                SqlCommand cmdIn = new SqlCommand(qInsert, conn);
                cmdIn.Parameters.AddWithValue("@MaHD", maHopDong);
                cmdIn.Parameters.AddWithValue("@Thang", thang);
                cmdIn.Parameters.AddWithValue("@Nam", nam);
                cmdIn.Parameters.AddWithValue("@TienPhong", tienPhong);
                cmdIn.Parameters.AddWithValue("@TienDien", tienDien);
                cmdIn.Parameters.AddWithValue("@TienNuoc", tienNuoc);
                cmdIn.Parameters.AddWithValue("@TienDV", phiDVKhac);
                cmdIn.Parameters.AddWithValue("@TongTien", tongTien);

                return cmdIn.ExecuteNonQuery() > 0 ? "OK" : "Lỗi khi lưu hóa đơn!";
            }
        }

        private decimal LayDonGiaTheoDonVi(SqlConnection conn, string donViTinh, decimal macDinh)
        {
            string query = "SELECT TOP 1 DonGia FROM DichVu WHERE DonViTinh LIKE @DVT";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@DVT", "%" + donViTinh + "%");
            object res = cmd.ExecuteScalar();
            return res != null ? Convert.ToDecimal(res) : macDinh;
        }

        public bool Delete(int maHoaDon)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                string query = "DELETE FROM HoaDon WHERE MaHoaDon = @Ma";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Ma", maHoaDon);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}