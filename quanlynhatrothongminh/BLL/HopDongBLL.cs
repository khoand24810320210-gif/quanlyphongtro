using System.Data;
using quanlynhatrothongminh.DAL;
using quanlynhatrothongminh.DTO;

namespace quanlynhatrothongminh.BLL
{
    public class HopDongBLL
    {
        private HopDongDAL dal = new HopDongDAL();

        public DataTable GetAll() => dal.GetAll();
        public DataTable Search(string keyword, string trangThai) => dal.Search(keyword, trangThai);
        public DataTable GetPhongTrong() => dal.GetPhongTrong();
        public DataTable GetNguoiThueChuaCoPhong() => dal.GetNguoiThueChuaCoPhong();

        public string Insert(HopDongDTO hd)
        {
            if (hd.MaPhong <= 0) return "Vui lòng chọn phòng trọ còn trống!";
            if (hd.MaNguoiThue <= 0) return "Vui lòng chọn người thuê!";
            if (hd.NgayKetThuc <= hd.NgayBatDau) return "Ngày kết thúc phải lớn hơn ngày bắt đầu!";
            if (hd.TienCoc < 0 || hd.GiaThueThoaThuan <= 0) return "Tiền cọc và giá thuê phải hợp lệ!";

            return dal.Insert(hd) ? "OK" : "Lỗi khi tạo hợp đồng thuê phòng!";
        }

        public string Update(HopDongDTO hd)
        {
            if (hd.NgayKetThuc <= hd.NgayBatDau) return "Ngày kết thúc phải lớn hơn ngày bắt đầu!";
            if (hd.TienCoc < 0 || hd.GiaThueThoaThuan <= 0) return "Tiền cọc và giá thuê phải hợp lệ!";

            return dal.Update(hd) ? "OK" : "Lỗi khi cập nhật hợp đồng!";
        }

        public string ThanhLy(int maHopDong, int maPhong, int maNguoiThue, string trangThaiHienTai)
        {
            if (trangThaiHienTai == "DaThanhLy")
                return "Hợp đồng này đã được thanh lý trước đó!";

            return dal.ThanhLyHopDong(maHopDong, maPhong, maNguoiThue) ? "OK" : "Lỗi khi thanh lý hợp đồng!";
        }

        public string Delete(int maHopDong, string trangThai)
        {
            if (trangThai == "DangHieuLuc")
                return "Không thể xóa hợp đồng đang hiệu lực! Hãy bấm 'Thanh lý' trước.";

            return dal.Delete(maHopDong) ? "OK" : "Không thể xóa hợp đồng (có thể đã phát sinh hóa đơn)!";
        }
    }
}