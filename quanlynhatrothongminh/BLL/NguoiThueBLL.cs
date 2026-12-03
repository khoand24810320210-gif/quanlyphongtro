using System.Data;
using quanlynhatrothongminh.DAL;
using quanlynhatrothongminh.DTO;

namespace quanlynhatrothongminh.BLL
{
    public class NguoiThueBLL
    {
        private NguoiThueDAL dal = new NguoiThueDAL();

        public DataTable GetAll() => dal.GetAll();
        public DataTable Search(string keyword, string trangThai) => dal.Search(keyword, trangThai);

        public string Insert(NguoiThueDTO nt)
        {
            if (string.IsNullOrWhiteSpace(nt.HoTen)) return "Họ tên không được để trống!";
            if (string.IsNullOrWhiteSpace(nt.CCCD)) return "Số CCCD không được để trống!";
            if (string.IsNullOrWhiteSpace(nt.SoDienThoai)) return "Số điện thoại không được để trống!";
            if (dal.CheckTrungCCCD(nt.CCCD)) return "Số CCCD này đã tồn tại trong hệ thống!";

            return dal.Insert(nt) ? "OK" : "Thêm người thuê thất bại!";
        }

        public string Update(NguoiThueDTO nt)
        {
            if (nt.MaNguoiThue <= 0) return "Vui lòng chọn người thuê cần sửa!";
            if (string.IsNullOrWhiteSpace(nt.HoTen)) return "Họ tên không được để trống!";
            if (string.IsNullOrWhiteSpace(nt.CCCD)) return "Số CCCD không được để trống!";
            if (string.IsNullOrWhiteSpace(nt.SoDienThoai)) return "Số điện thoại không được để trống!";
            if (dal.CheckTrungCCCD(nt.CCCD, nt.MaNguoiThue)) return "Số CCCD này bị trùng với người thuê khác!";

            return dal.Update(nt) ? "OK" : "Cập nhật thông tin thất bại!";
        }

        public string Delete(int maNguoiThue, string trangThaiHienTai)
        {
            if (maNguoiThue <= 0) return "Vui lòng chọn người thuê cần xóa!";
            if (trangThaiHienTai == "DangO")
                return "Không thể xóa! Người thuê này đang ở (hãy chuyển trạng thái sang DaTraPhong trước).";
            if (dal.HasHopDong(maNguoiThue))
                return "Không thể xóa! Người thuê này đã từng lập hợp đồng trong hệ thống.";

            return dal.Delete(maNguoiThue) ? "OK" : "Xóa người thuê thất bại!";
        }
    }
}