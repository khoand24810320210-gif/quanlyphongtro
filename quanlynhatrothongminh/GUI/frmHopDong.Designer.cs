using System;
using System.Drawing;
using System.Windows.Forms;

namespace quanlynhatrothongminh.GUI
{
    partial class frmHopDong
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblTitle;
        private Label lblMa;
        private TextBox txtMaHD;
        private Label lblPhong;
        private ComboBox cboPhongTrong;
        private Label lblNT;
        private ComboBox cboNguoiThue;
        private Label lblBD;
        private DateTimePicker dtpNgayBatDau;
        private Label lblKT;
        private DateTimePicker dtpNgayKetThuc;
        private Label lblCoc;
        private TextBox txtTienCoc;
        private Label lblGia;
        private TextBox txtGiaThue;
        private ComboBox cboTrangThai;
        private Button btnLapHD;
        private Button btnSuaHD;
        private Button btnThanhLy;
        private Button btnXoa;
        private Button btnLamMoi;
        private Label lblLoc;
        private ComboBox cboLocTrangThai;
        private TextBox txtTimKiem;
        private Button btnTim;
        private DataGridView dgvHopDong;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitle = new Label();
            this.lblMa = new Label();
            this.txtMaHD = new TextBox();
            this.lblPhong = new Label();
            this.cboPhongTrong = new ComboBox();
            this.lblNT = new Label();
            this.cboNguoiThue = new ComboBox();
            this.lblBD = new Label();
            this.dtpNgayBatDau = new DateTimePicker();
            this.lblKT = new Label();
            this.dtpNgayKetThuc = new DateTimePicker();
            this.lblCoc = new Label();
            this.txtTienCoc = new TextBox();
            this.lblGia = new Label();
            this.txtGiaThue = new TextBox();
            this.cboTrangThai = new ComboBox();
            this.btnLapHD = new Button();
            this.btnSuaHD = new Button();
            this.btnThanhLy = new Button();
            this.btnXoa = new Button();
            this.btnLamMoi = new Button();
            this.lblLoc = new Label();
            this.cboLocTrangThai = new ComboBox();
            this.txtTimKiem = new TextBox();
            this.btnTim = new Button();
            this.dgvHopDong = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHopDong)).BeginInit();
            this.SuspendLayout();

            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.lblTitle.ForeColor = Color.DarkBlue;
            this.lblTitle.Location = new Point(20, 15);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Text = "QUẢN LÝ HỢP ĐỒNG THUÊ PHÒNG";

            // lblMa & txtMaHD
            this.lblMa.AutoSize = true;
            this.lblMa.Location = new Point(20, 60);
            this.lblMa.Name = "lblMa";
            this.lblMa.Text = "Mã HĐ:";

            this.txtMaHD.BackColor = Color.WhiteSmoke;
            this.txtMaHD.Location = new Point(80, 57);
            this.txtMaHD.Name = "txtMaHD";
            this.txtMaHD.ReadOnly = true;
            this.txtMaHD.Size = new Size(80, 23);

            // lblPhong & cboPhongTrong
            this.lblPhong.AutoSize = true;
            this.lblPhong.Location = new Point(180, 60);
            this.lblPhong.Name = "lblPhong";
            this.lblPhong.Text = "Phòng trống:";

            this.cboPhongTrong.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboPhongTrong.Location = new Point(265, 57);
            this.cboPhongTrong.Name = "cboPhongTrong";
            this.cboPhongTrong.Size = new Size(240, 23);

            // lblNT & cboNguoiThue
            this.lblNT.AutoSize = true;
            this.lblNT.Location = new Point(525, 60);
            this.lblNT.Name = "lblNT";
            this.lblNT.Text = "Người thuê:";

            this.cboNguoiThue.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboNguoiThue.Location = new Point(605, 57);
            this.cboNguoiThue.Name = "cboNguoiThue";
            this.cboNguoiThue.Size = new Size(335, 23);

            // lblBD & dtpNgayBatDau
            this.lblBD.AutoSize = true;
            this.lblBD.Location = new Point(20, 98);
            this.lblBD.Name = "lblBD";
            this.lblBD.Text = "Ngày bắt đầu:";

            this.dtpNgayBatDau.Format = DateTimePickerFormat.Short;
            this.dtpNgayBatDau.Location = new Point(108, 95);
            this.dtpNgayBatDau.Name = "dtpNgayBatDau";
            this.dtpNgayBatDau.Size = new Size(120, 23);

            // lblKT & dtpNgayKetThuc
            this.lblKT.AutoSize = true;
            this.lblKT.Location = new Point(245, 98);
            this.lblKT.Name = "lblKT";
            this.lblKT.Text = "Ngày kết thúc:";

            this.dtpNgayKetThuc.Format = DateTimePickerFormat.Short;
            this.dtpNgayKetThuc.Location = new Point(338, 95);
            this.dtpNgayKetThuc.Name = "dtpNgayKetThuc";
            this.dtpNgayKetThuc.Size = new Size(120, 23);

            // lblCoc & txtTienCoc
            this.lblCoc.AutoSize = true;
            this.lblCoc.Location = new Point(475, 98);
            this.lblCoc.Name = "lblCoc";
            this.lblCoc.Text = "Tiền cọc:";

            this.txtTienCoc.Location = new Point(535, 95);
            this.txtTienCoc.Name = "txtTienCoc";
            this.txtTienCoc.Size = new Size(115, 23);
            this.txtTienCoc.Text = "0";

            // lblGia & txtGiaThue
            this.lblGia.AutoSize = true;
            this.lblGia.Location = new Point(665, 98);
            this.lblGia.Name = "lblGia";
            this.lblGia.Text = "Giá thuê:";

            this.txtGiaThue.Location = new Point(725, 95);
            this.txtGiaThue.Name = "txtGiaThue";
            this.txtGiaThue.Size = new Size(115, 23);
            this.txtGiaThue.Text = "0";

            // cboTrangThai
            this.cboTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboTrangThai.Enabled = false;
            this.cboTrangThai.Items.AddRange(new object[] { "DangHieuLuc", "DaThanhLy" });
            this.cboTrangThai.Location = new Point(850, 95);
            this.cboTrangThai.Name = "cboTrangThai";
            this.cboTrangThai.Size = new Size(90, 23);

            // Hàng nút bấm
            this.btnLapHD.Location = new Point(20, 140);
            this.btnLapHD.Name = "btnLapHD";
            this.btnLapHD.Size = new Size(80, 30);
            this.btnLapHD.Text = "Lập HĐ";

            this.btnSuaHD.Location = new Point(108, 140);
            this.btnSuaHD.Name = "btnSuaHD";
            this.btnSuaHD.Size = new Size(95, 30);
            this.btnSuaHD.Text = "Gia hạn/Sửa";

            this.btnThanhLy.BackColor = Color.MistyRose;
            this.btnThanhLy.Location = new Point(211, 140);
            this.btnThanhLy.Name = "btnThanhLy";
            this.btnThanhLy.Size = new Size(95, 30);
            this.btnThanhLy.Text = "Thanh lý HĐ";

            this.btnXoa.Location = new Point(314, 140);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new Size(65, 30);
            this.btnXoa.Text = "Xóa";

            this.btnLamMoi.Location = new Point(387, 140);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Size = new Size(80, 30);
            this.btnLamMoi.Text = "Làm mới";

            // Lọc & Tìm kiếm
            this.lblLoc.AutoSize = true;
            this.lblLoc.Location = new Point(490, 146);
            this.lblLoc.Name = "lblLoc";
            this.lblLoc.Text = "Trạng thái:";

            this.cboLocTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboLocTrangThai.Items.AddRange(new object[] { "Tất cả", "DangHieuLuc", "DaThanhLy" });
            this.cboLocTrangThai.Location = new Point(558, 142);
            this.cboLocTrangThai.Name = "cboLocTrangThai";
            this.cboLocTrangThai.Size = new Size(115, 23);

            this.txtTimKiem.Location = new Point(682, 142);
            this.txtTimKiem.Name = "txtTimKiem";
            this.txtTimKiem.Size = new Size(180, 23);

            this.btnTim.Location = new Point(870, 140);
            this.btnTim.Name = "btnTim";
            this.btnTim.Size = new Size(70, 30);
            this.btnTim.Text = "Tìm kiếm";

            // dgvHopDong (Tự giãn 4 phía khi phóng to Form)
            this.dgvHopDong.AllowUserToAddRows = false;
            this.dgvHopDong.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.dgvHopDong.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvHopDong.Location = new Point(20, 185);
            this.dgvHopDong.Name = "dgvHopDong";
            this.dgvHopDong.ReadOnly = true;
            this.dgvHopDong.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvHopDong.Size = new Size(920, 365);

            // frmHopDong
            this.AutoScaleMode = AutoScaleMode.None;
            this.ClientSize = new Size(964, 571);
            this.Controls.AddRange(new Control[] {
                this.lblTitle, this.lblMa, this.txtMaHD, this.lblPhong, this.cboPhongTrong, this.lblNT, this.cboNguoiThue,
                this.lblBD, this.dtpNgayBatDau, this.lblKT, this.dtpNgayKetThuc, this.lblCoc, this.txtTienCoc, this.lblGia, this.txtGiaThue, this.cboTrangThai,
                this.btnLapHD, this.btnSuaHD, this.btnThanhLy, this.btnXoa, this.btnLamMoi, this.lblLoc, this.cboLocTrangThai, this.txtTimKiem, this.btnTim, this.dgvHopDong
            });
            this.Name = "frmHopDong";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Quản Lý Hợp Đồng Thuê Phòng";
            ((System.ComponentModel.ISupportInitialize)(this.dgvHopDong)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}