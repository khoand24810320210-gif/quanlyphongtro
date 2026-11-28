using System.Data;
using quanlynhatrothongminh.DAL;
using quanlynhatrothongminh.DTO;

namespace quanlynhatrothongminh.BLL
{
    public class DichVuBLL
    {
        private DichVuDAL dal = new DichVuDAL();

        public DataTable GetAll() => dal.GetAll();

        public string Insert(DichVuDTO dv)
        {
            if (string.IsNullOrWhiteSpace(dv.TenDichVu)) return "Tên dịch vụ không được để trống!";
            if (dv.DonGia < 0) return "Đơn giá không được âm!";
            if (string.IsNullOrWhiteSpace(dv.DonViTinh)) return "Đơn vị tính không được để trống!";
            return dal.Insert(dv) ? "OK" : "Lỗi khi thêm dịch vụ!";
        }

        public string Update(DichVuDTO dv)
        {
            if (string.IsNullOrWhiteSpace(dv.TenDichVu)) return "Tên dịch vụ không được để trống!";
            if (dv.DonGia < 0) return "Đơn giá không được âm!";
            return dal.Update(dv) ? "OK" : "Lỗi khi cập nhật dịch vụ!";
        }

        public string Delete(int maDV) => dal.Delete(maDV) ? "OK" : "Không thể xóa dịch vụ này!";
    }
}