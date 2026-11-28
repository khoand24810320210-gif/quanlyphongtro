using System;

namespace quanlynhatrothongminh.DTO
{
    public class HopDongDTO
    {
        public int MaHopDong { get; set; }
        public int MaPhong { get; set; }
        public int MaNguoiThue { get; set; }
        public DateTime NgayBatDau { get; set; }
        public DateTime NgayKetThuc { get; set; }
        public decimal TienCoc { get; set; }
        public decimal GiaThueThoaThuan { get; set; }
        public string TrangThai { get; set; }
    }
}