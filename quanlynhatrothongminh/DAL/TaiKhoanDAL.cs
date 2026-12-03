using System;
using System.Data.SqlClient;
using quanlynhatrothongminh.DTO;

namespace quanlynhatrothongminh.DAL
{
    public class TaiKhoanDAL
    {
        public TaiKhoanDTO DangNhap(string tenDangNhap, string matKhau)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                string query = @"SELECT MaTaiKhoan, TenDangNhap, HoTen, VaiTro, TrangThai 
                                 FROM TaiKhoan 
                                 WHERE TenDangNhap = @User AND MatKhau = @Pass";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@User", tenDangNhap);
                cmd.Parameters.AddWithValue("@Pass", matKhau);

                conn.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        return new TaiKhoanDTO
                        {
                            MaTaiKhoan = Convert.ToInt32(dr["MaTaiKhoan"]),
                            TenDangNhap = dr["TenDangNhap"].ToString(),
                            HoTen = dr["HoTen"].ToString(),
                            VaiTro = dr["VaiTro"].ToString(),
                            TrangThai = Convert.ToBoolean(dr["TrangThai"])
                        };
                    }
                }
            }
            return null;
        }
    }
}