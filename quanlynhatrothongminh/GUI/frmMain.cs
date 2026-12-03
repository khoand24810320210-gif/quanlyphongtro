using System;
using System.Drawing;
using System.Windows.Forms;
using quanlynhatrothongminh.DTO;

namespace quanlynhatrothongminh.GUI
{
    public partial class frmMain : Form
    {
        private Form activeForm = null;
        private Button currentButton = null;

        public bool IsLogout { get; private set; } = false;

        private readonly Color colorMenuDefault = Color.FromArgb(30, 41, 59);
        private readonly Color colorMenuActive = Color.FromArgb(37, 99, 235);

        public frmMain()
        {
            InitializeComponent();
            LoadUserInfo();
            InitEvents();

            // Mở mặc định trang Thanh toán & Thống kê (hoặc đổi sang frmPhongTro nếu muốn)
            OpenChildForm(new frmThanhToanThongKe(), btnThanhToan, "THANH TOÁN, CÔNG NỢ && THỐNG KÊ");
        }

        private void LoadUserInfo()
        {
            if (Session.CurrentUser != null)
            {
                lblUserInfo.Text = $"Xin chào: {Session.CurrentUser.HoTen} ({Session.CurrentUser.VaiTro})";
            }
            else
            {
                lblUserInfo.Text = "Chưa đăng nhập";
            }
            lblUserInfo.Left = pnlHeader.Width - lblUserInfo.Width - 20;
        }

        private void InitEvents()
        {
            pnlHeader.Resize += (s, e) =>
            {
                lblUserInfo.Left = pnlHeader.Width - lblUserInfo.Width - 20;
            };

            btnKhuTro.Click += (s, e) => OpenChildForm(new frmKhuTro(), btnKhuTro, "QUẢN LÝ KHU TRỌ");
            btnPhongTro.Click += (s, e) => OpenChildForm(new frmPhongTro(), btnPhongTro, "QUẢN LÝ PHÒNG TRỌ");
            btnNguoiThue.Click += (s, e) => OpenChildForm(new frmNguoiThue(), btnNguoiThue, "QUẢN LÝ NGƯỜI THUÊ");
            btnHopDong.Click += (s, e) => OpenChildForm(new frmHopDong(), btnHopDong, "QUẢN LÝ HỢP ĐỒNG");
            btnDienNuoc.Click += (s, e) => OpenChildForm(new frmDienNuocDichVu(), btnDienNuoc, "ĐIỆN, NƯỚC && DỊCH VỤ");
            btnHoaDon.Click += (s, e) => OpenChildForm(new frmHoaDon(), btnHoaDon, "QUẢN LÝ HÓA ĐƠN");
            btnThanhToan.Click += (s, e) => OpenChildForm(new frmThanhToanThongKe(), btnThanhToan, "THANH TOÁN, CÔNG NỢ && THỐNG KÊ");

            btnDangXuat.Click += (s, e) =>
            {
                if (MessageBox.Show("Bạn có chắc muốn đăng xuất?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    Session.Clear();
                    IsLogout = true;
                    this.Close();
                }
            };

            btnThoat.Click += (s, e) =>
            {
                if (MessageBox.Show("Thoát chương trình?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    IsLogout = false;
                    this.Close();
                }
            };
        }

        private void ActivateButton(Button btn)
        {
            if (currentButton != null)
                currentButton.BackColor = colorMenuDefault;

            currentButton = btn;
            currentButton.BackColor = colorMenuActive;
        }

        private void OpenChildForm(Form childForm, Button btnSender, string title)
        {
            if (activeForm != null)
            {
                activeForm.Close();
                activeForm.Dispose();
            }

            ActivateButton(btnSender);
            lblPageTitle.Text = title;

            activeForm = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;

            pnlContent.Controls.Clear();
            pnlContent.Controls.Add(childForm);
            childForm.Show();
        }
    }
}