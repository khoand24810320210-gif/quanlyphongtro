using System;

namespace quanlynhatrothongminh.DTO
{
    public class ThanhToanDTO
    {
        public int MaThanhToan { get; set; }
        public int MaHoaDon { get; set; }
        public DateTime NgayThanhToan { get; set; }
        public decimal SoTien { get; set; }
        public string HinhThuc { get; set; }
        public string NguoiThu { get; set; }
        public string GhiChu { get; set; }
    }

    public class ThongKeTongQuanDTO
    {
        public int TongSoPhong { get; set; }
        public int PhongDangThue { get; set; }
        public int PhongTrong { get; set; }
        public int PhongBaoTri { get; set; }
        public int HopDongHieuLuc { get; set; }
        public decimal DoanhThuNam { get; set; }
        public decimal TongCongNo { get; set; }
    }
}