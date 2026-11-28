using System.Data;
using quanlynhatrothongminh.DAL;
using quanlynhatrothongminh.DTO;

namespace quanlynhatrothongminh.BLL
{
    public class HopDongBLL
    {
        private HopDongDAL dal = new HopDongDAL();

        public DataTable GetAll(string trangThai, string tuKhoa) => dal.GetAll(trangThai, tuKhoa);
        public DataTable GetPhongTrong() => dal.GetPhongTrong();
        public DataTable GetNguoiThue() => dal.GetNguoiThue();

        public string Insert(HopDongDTO hd)
        {
            if (hd.MaPhong <= 0) return "Vui lòng chọn phòng trống!";
            if (hd.MaNguoiThue <= 0) return "Vui lòng chọn người thuê!";
            if (hd.NgayKetThuc <= hd.NgayBatDau) return "Ngày kết thúc phải sau ngày bắt đầu!";
            if (hd.TienCoc < 0 || hd.GiaThueThoaThuan <= 0) return "Tiền cọc và giá thuê không hợp lệ!";
            return dal.Insert(hd) ? "OK" : "Lỗi khi lập hợp đồng!";
        }

        public string Update(HopDongDTO hd)
        {
            if (hd.NgayKetThuc <= hd.NgayBatDau) return "Ngày kết thúc phải sau ngày bắt đầu!";
            if (hd.TienCoc < 0 || hd.GiaThueThoaThuan <= 0) return "Tiền cọc và giá thuê không hợp lệ!";
            return dal.Update(hd) ? "OK" : "Lỗi khi cập nhật hợp đồng!";
        }

        public string ThanhLy(int maHopDong, int maPhong, string trangThai)
        {
            if (trangThai != "DangHieuLuc") return "Chỉ thanh lý được hợp đồng đang hiệu lực!";
            return dal.ThanhLy(maHopDong, maPhong) ? "OK" : "Lỗi khi thanh lý hợp đồng!";
        }

        public string Delete(int maHopDong, int maPhong, string trangThai)
        {
            return dal.Delete(maHopDong, maPhong, trangThai) ? "OK" : "Không thể xóa hợp đồng (có thể đã phát sinh hóa đơn)!";
        }
    }
}