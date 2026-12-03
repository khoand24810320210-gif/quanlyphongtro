using quanlynhatrothongminh.DAL;
using quanlynhatrothongminh.DTO;

namespace quanlynhatrothongminh.BLL
{
    public class TaiKhoanBLL
    {
        private TaiKhoanDAL dal = new TaiKhoanDAL();

        public string DangNhap(string tenDangNhap, string matKhau)
        {
            if (string.IsNullOrWhiteSpace(tenDangNhap))
                return "Vui lòng nhập tên đăng nhập!";
            if (string.IsNullOrWhiteSpace(matKhau))
                return "Vui lòng nhập mật khẩu!";

            TaiKhoanDTO tk = dal.DangNhap(tenDangNhap.Trim(), matKhau);
            if (tk == null)
                return "Sai tên đăng nhập hoặc mật khẩu!";

            if (!tk.TrangThai)
                return "Tài khoản này đang bị khóa, không thể đăng nhập!";

            Session.CurrentUser = tk;
            return "OK";
        }
    }
}