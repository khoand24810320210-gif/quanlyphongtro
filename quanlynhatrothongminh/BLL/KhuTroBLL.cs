using System;
using System.Data;
using quanlynhatrothongminh.DAL;
using quanlynhatrothongminh.DTO;

namespace quanlynhatrothongminh.BLL
{
    public class KhuTroBLL
    {
        private KhuTroDAL dal = new KhuTroDAL();

        public DataTable GetAll() => dal.GetAll();
        public DataTable Search(string keyword) => dal.Search(keyword);

        public string Insert(KhuTroDTO kt)
        {
            if (string.IsNullOrWhiteSpace(kt.TenKhuTro))
                return "Tên khu trọ không được để trống!";
            if (string.IsNullOrWhiteSpace(kt.DiaChi))
                return "Địa chỉ không được để trống!";
            if (kt.SoTang <= 0)
                return "Số tầng phải lớn hơn 0!";

            return dal.Insert(kt) ? "OK" : "Thêm khu trọ thất bại!";
        }

        public string Update(KhuTroDTO kt)
        {
            if (kt.MaKhuTro <= 0)
                return "Vui lòng chọn khu trọ cần sửa!";
            if (string.IsNullOrWhiteSpace(kt.TenKhuTro))
                return "Tên khu trọ không được để trống!";
            if (string.IsNullOrWhiteSpace(kt.DiaChi))
                return "Địa chỉ không được để trống!";
            if (kt.SoTang <= 0)
                return "Số tầng phải lớn hơn 0!";

            return dal.Update(kt) ? "OK" : "Cập nhật khu trọ thất bại!";
        }

        public string Delete(int maKhuTro)
        {
            if (maKhuTro <= 0)
                return "Vui lòng chọn khu trọ cần xóa!";
            if (dal.HasPhongTro(maKhuTro))
                return "Không thể xóa! Khu trọ này đang có phòng trọ bên trong.";

            return dal.Delete(maKhuTro) ? "OK" : "Xóa khu trọ thất bại!";
        }
    }
}