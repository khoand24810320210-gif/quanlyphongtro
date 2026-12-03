using System.Data;
using quanlynhatrothongminh.DAL;
using quanlynhatrothongminh.DTO;

namespace quanlynhatrothongminh.BLL
{
    public class ThanhToanThongKeBLL
    {
        private ThanhToanThongKeDAL dal = new ThanhToanThongKeDAL();

        public DataTable GetHoaDonChuaThanhToan(int? thang, int? nam, string tuKhoa)
            => dal.GetHoaDonChuaThanhToan(thang, nam, tuKhoa);

        public DataTable GetLichSuThanhToan(int? thang, int? nam)
            => dal.GetLichSuThanhToan(thang, nam);

        public string XacNhanThanhToan(ThanhToanDTO tt)
        {
            if (tt.MaHoaDon <= 0)
                return "Vui lòng chọn một hóa đơn chưa thanh toán!";
            if (string.IsNullOrWhiteSpace(tt.HinhThuc))
                return "Vui lòng chọn hình thức thanh toán!";

            return dal.XacNhanThanhToan(tt);
        }

        public string HuyThanhToan(int maThanhToan, int maHoaDon)
        {
            if (maThanhToan <= 0 || maHoaDon <= 0)
                return "Vui lòng chọn một giao dịch trong lịch sử đã thanh toán!";
            return dal.HuyThanhToan(maThanhToan, maHoaDon) ? "OK" : "Lỗi khi hoàn tác thanh toán!";
        }

        public ThongKeTongQuanDTO GetThongKeTongQuan(int nam) => dal.GetThongKeTongQuan(nam);

        public DataTable GetDoanhThuTheoThang(int nam) => dal.GetDoanhThuTheoThang(nam);
    }
}