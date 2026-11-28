using System;
using System.Data;
using System.Data.SqlClient;
using quanlynhatrothongminh.DTO;

namespace quanlynhatrothongminh.DAL
{
    public class ChiSoDienNuocDAL
    {
        public DataTable GetByThangNam(int thang, int nam)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                string query = @"SELECT cs.MaChiSo, cs.MaPhong, p.TenPhong, k.TenKhuTro,
                                        cs.Thang, cs.Nam, cs.DienCu, cs.DienMoi, (cs.DienMoi - cs.DienCu) AS SoDienTieuThu,
                                        cs.NuocCu, cs.NuocMoi, (cs.NuocMoi - cs.NuocCu) AS SoNuocTieuThu,
                                        cs.PhiDichVuKhac
                                 FROM ChiSoDienNuoc cs
                                 INNER JOIN PhongTro p ON cs.MaPhong = p.MaPhong
                                 INNER JOIN KhuTro k ON p.MaKhuTro = k.MaKhuTro
                                 WHERE cs.Thang = @Thang AND cs.Nam = @Nam";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Thang", thang);
                cmd.Parameters.AddWithValue("@Nam", nam);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            return dt;
        }

        public DataTable GetPhongDangThue()
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                string query = @"SELECT p.MaPhong, (k.TenKhuTro + ' - ' + p.TenPhong) AS HienThiPhong
                                 FROM PhongTro p
                                 INNER JOIN KhuTro k ON p.MaKhuTro = k.MaKhuTro
                                 WHERE p.TrangThai = N'DangThue'";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                da.Fill(dt);
            }
            return dt;
        }

        public (int dienCu, int nuocCu) GetChiSoThangTruoc(int maPhong, int thang, int nam)
        {
            int thangTruoc = thang == 1 ? 12 : thang - 1;
            int namTruoc = thang == 1 ? nam - 1 : nam;

            using (SqlConnection conn = DBConnection.GetConnection())
            {
                string query = "SELECT DienMoi, NuocMoi FROM ChiSoDienNuoc WHERE MaPhong = @MaPhong AND Thang = @Thang AND Nam = @Nam";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaPhong", maPhong);
                cmd.Parameters.AddWithValue("@Thang", thangTruoc);
                cmd.Parameters.AddWithValue("@Nam", namTruoc);
                conn.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        return (Convert.ToInt32(dr["DienMoi"]), Convert.ToInt32(dr["NuocMoi"]));
                    }
                }
            }
            return (0, 0);
        }

        public bool CheckTonTai(int maPhong, int thang, int nam)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                string query = "SELECT COUNT(*) FROM ChiSoDienNuoc WHERE MaPhong = @MaPhong AND Thang = @Thang AND Nam = @Nam";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaPhong", maPhong);
                cmd.Parameters.AddWithValue("@Thang", thang);
                cmd.Parameters.AddWithValue("@Nam", nam);
                conn.Open();
                return (int)cmd.ExecuteScalar() > 0;
            }
        }

        public bool Insert(ChiSoDienNuocDTO cs)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                string query = @"INSERT INTO ChiSoDienNuoc (MaPhong, Thang, Nam, DienCu, DienMoi, NuocCu, NuocMoi, PhiDichVuKhac)
                                 VALUES (@MaPhong, @Thang, @Nam, @DienCu, @DienMoi, @NuocCu, @NuocMoi, @PhiDV)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaPhong", cs.MaPhong);
                cmd.Parameters.AddWithValue("@Thang", cs.Thang);
                cmd.Parameters.AddWithValue("@Nam", cs.Nam);
                cmd.Parameters.AddWithValue("@DienCu", cs.DienCu);
                cmd.Parameters.AddWithValue("@DienMoi", cs.DienMoi);
                cmd.Parameters.AddWithValue("@NuocCu", cs.NuocCu);
                cmd.Parameters.AddWithValue("@NuocMoi", cs.NuocMoi);
                cmd.Parameters.AddWithValue("@PhiDV", cs.PhiDichVuKhac);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Update(ChiSoDienNuocDTO cs)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                string query = @"UPDATE ChiSoDienNuoc 
                                 SET DienCu = @DienCu, DienMoi = @DienMoi, NuocCu = @NuocCu, NuocMoi = @NuocMoi, PhiDichVuKhac = @PhiDV
                                 WHERE MaChiSo = @MaChiSo";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaChiSo", cs.MaChiSo);
                cmd.Parameters.AddWithValue("@DienCu", cs.DienCu);
                cmd.Parameters.AddWithValue("@DienMoi", cs.DienMoi);
                cmd.Parameters.AddWithValue("@NuocCu", cs.NuocCu);
                cmd.Parameters.AddWithValue("@NuocMoi", cs.NuocMoi);
                cmd.Parameters.AddWithValue("@PhiDV", cs.PhiDichVuKhac);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Delete(int maChiSo)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                string query = "DELETE FROM ChiSoDienNuoc WHERE MaChiSo = @MaChiSo";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaChiSo", maChiSo);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}