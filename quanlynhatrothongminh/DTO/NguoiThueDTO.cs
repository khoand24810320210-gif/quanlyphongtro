using System;

namespace quanlynhatrothongminh.DTO
{
    public class NguoiThueDTO
    {
        public int MaNguoiThue { get; set; }
        public int? MaPhong { get; set; } // Cho phép null nếu chưa xếp phòng
        public string HoTen { get; set; }
        public string CCCD { get; set; }
        public string SoDienThoai { get; set; }
        public string QueQuan { get; set; }
        public DateTime? NgayVaoO { get; set; }
        public string TrangThai { get; set; }
    }
}