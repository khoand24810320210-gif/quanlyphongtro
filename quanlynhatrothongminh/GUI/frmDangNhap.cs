using System;
using System.Windows.Forms;
using quanlynhatrothongminh.BLL;

namespace quanlynhatrothongminh.GUI
{
    public partial class frmDangNhap : Form
    {
        private TaiKhoanBLL tkBLL = new TaiKhoanBLL();

        public frmDangNhap()
        {
            InitializeComponent();
            InitEvents();
        }

        private void InitEvents()
        {
            chkHienMatKhau.CheckedChanged += (s, e) =>
            {
                txtMatKhau.UseSystemPasswordChar = !chkHienMatKhau.Checked;
            };

            btnDangNhap.Click += BtnDangNhap_Click;
            btnThoat.Click += (s, e) =>
            {
                this.DialogResult = DialogResult.Cancel;
                this.Close();
            };
        }

        private void BtnDangNhap_Click(object sender, EventArgs e)
        {
            try
            {
                string res = tkBLL.DangNhap(txtTenDangNhap.Text, txtMatKhau.Text);
                if (res == "OK")
                {
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show(res, "Đăng nhập thất bại", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    if (string.IsNullOrWhiteSpace(txtTenDangNhap.Text))
                        txtTenDangNhap.Focus();
                    else
                        txtMatKhau.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối CSDL: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}