using System.Data;
using quanlynhatrothongminh.DAL;
using quanlynhatrothongminh.DTO;

namespace quanlynhatrothongminh.BLL
{
    public class PhongTroBLL
    {
        private PhongTroDAL dal = new PhongTroDAL();

        public DataTable GetAll() => dal.GetAll();
        public DataTable Search(string keyword, string trangThai) => dal.Search(keyword, trangThai);

        public string Insert(PhongTroDTO pt)
        {
            if (pt.MaKhuTro <= 0) return "Vui lòng chọn khu trọ!";
            if (string.IsNullOrWhiteSpace(pt.TenPhong)) return "Tên phòng không được để trống!";
            if (pt.DienTich <= 0) return "Diện tích phải lớn hơn 0!";
            if (pt.GiaThue <= 0) return "Giá thuê phải lớn hơn 0!";
            if (dal.CheckTrungTenPhong(pt.MaKhuTro, pt.TenPhong))
                return "Tên phòng này đã tồn tại trong khu trọ được chọn!";

            return dal.Insert(pt) ? "OK" : "Thêm phòng trọ thất bại!";
        }

        public string Update(PhongTroDTO pt)
        {
            if (pt.MaPhong <= 0) return "Vui lòng chọn phòng cần sửa!";
            if (pt.MaKhuTro <= 0) return "Vui lòng chọn khu trọ!";
            if (string.IsNullOrWhiteSpace(pt.TenPhong)) return "Tên phòng không được để trống!";
            if (pt.DienTich <= 0) return "Diện tích phải lớn hơn 0!";
            if (pt.GiaThue <= 0) return "Giá thuê phải lớn hơn 0!";
            if (dal.CheckTrungTenPhong(pt.MaKhuTro, pt.TenPhong, pt.MaPhong))
                return "Tên phòng này bị trùng với phòng khác trong cùng khu trọ!";

            return dal.Update(pt) ? "OK" : "Cập nhật phòng trọ thất bại!";
        }

        public string Delete(int maPhong, string trangThaiHienTai)
        {
            if (maPhong <= 0) return "Vui lòng chọn phòng cần xóa!";
            if (trangThaiHienTai == "DangThue")
                return "Không thể xóa! Phòng này đang có người thuê.";
            if (dal.HasLienKetDuLieu(maPhong, out string lyDo))
                return lyDo;

            return dal.Delete(maPhong) ? "OK" : "Xóa phòng trọ thất bại!";
        }
    }
}