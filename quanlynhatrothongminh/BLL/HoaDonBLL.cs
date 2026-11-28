using System.Data;
using quanlynhatrothongminh.DAL;

namespace quanlynhatrothongminh.BLL
{
    public class HoaDonBLL
    {
        private HoaDonDAL dal = new HoaDonDAL();

        public DataTable GetByThangNam(int thang, int nam, string trangThai) => dal.GetByThangNam(thang, nam, trangThai);
        public DataTable GetPhongCoHopDongHieuLuc() => dal.GetPhongCoHopDongHieuLuc();

        public string LapHoaDonTuDong(int maHopDong, int thang, int nam)
        {
            if (maHopDong <= 0) return "Vui lòng chọn hợp đồng / phòng cần xuất hóa đơn!";
            return dal.LapHoaDonTuDong(maHopDong, thang, nam);
        }

        public string Delete(int maHoaDon, string trangThai)
        {
            if (trangThai == "DaThanhToan")
                return "Không thể xóa hóa đơn đã thanh toán!";
            return dal.Delete(maHoaDon) ? "OK" : "Lỗi khi xóa hóa đơn!";
        }
    }
}