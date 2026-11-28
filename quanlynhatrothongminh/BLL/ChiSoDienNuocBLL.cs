using System.Data;
using quanlynhatrothongminh.DAL;
using quanlynhatrothongminh.DTO;

namespace quanlynhatrothongminh.BLL
{
    public class ChiSoDienNuocBLL
    {
        private ChiSoDienNuocDAL dal = new ChiSoDienNuocDAL();

        public DataTable GetByThangNam(int thang, int nam) => dal.GetByThangNam(thang, nam);
        public DataTable GetPhongDangThue() => dal.GetPhongDangThue();
        public (int dienCu, int nuocCu) GetChiSoThangTruoc(int maPhong, int thang, int nam) => dal.GetChiSoThangTruoc(maPhong, thang, nam);

        public string Insert(ChiSoDienNuocDTO cs)
        {
            if (cs.MaPhong <= 0) return "Vui lòng chọn phòng đang thuê!";
            if (cs.DienMoi < cs.DienCu) return "Chỉ số điện mới phải lớn hơn hoặc bằng điện cũ!";
            if (cs.NuocMoi < cs.NuocCu) return "Chỉ số nước mới phải lớn hơn hoặc bằng nước cũ!";
            if (cs.PhiDichVuKhac < 0) return "Phí dịch vụ khác không được âm!";
            if (dal.CheckTonTai(cs.MaPhong, cs.Thang, cs.Nam))
                return $"Phòng này đã được ghi chỉ số cho tháng {cs.Thang}/{cs.Nam} rồi! Hãy chọn dòng bên dưới để Sửa.";

            return dal.Insert(cs) ? "OK" : "Lỗi khi lưu chỉ số điện nước!";
        }

        public string Update(ChiSoDienNuocDTO cs)
        {
            if (cs.DienMoi < cs.DienCu) return "Chỉ số điện mới phải lớn hơn hoặc bằng điện cũ!";
            if (cs.NuocMoi < cs.NuocCu) return "Chỉ số nước mới phải lớn hơn hoặc bằng nước cũ!";
            if (cs.PhiDichVuKhac < 0) return "Phí dịch vụ khác không được âm!";

            return dal.Update(cs) ? "OK" : "Lỗi khi cập nhật chỉ số!";
        }

        public string Delete(int maChiSo) => dal.Delete(maChiSo) ? "OK" : "Lỗi khi xóa chỉ số!";
    }
}