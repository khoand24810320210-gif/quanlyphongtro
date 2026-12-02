using System;
using System.Drawing;
using System.Windows.Forms;

namespace quanlynhatrothongminh.GUI
{
    partial class frmNguoiThue
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblTitle;
        private Label lblMa;
        private TextBox txtMaNT;
        private Label lblHoTen;
        private TextBox txtHoTen;
        private Label lblCCCD;
        private TextBox txtCCCD;
        private Label lblSDT;
        private TextBox txtSDT;
        private Label lblPhong;
        private ComboBox cboPhong;
        private Label lblQue;
        private TextBox txtQueQuan;
        private Label lblNgay;
        private DateTimePicker dtpNgayVaoO;
        private Label lblTT;
        private ComboBox cboTrangThai;
        private Button btnThem;
        private Button btnSua;
        private Button btnXoa;
        private Button btnLamMoi;
        private Label lblLoc;
        private ComboBox cboLocTrangThai;
        private TextBox txtTimKiem;
        private Button btnTimKiem;
        private DataGridView dgvNguoiThue;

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
            this.txtMaNT = new TextBox();
            this.lblHoTen = new Label();
            this.txtHoTen = new TextBox();
            this.lblCCCD = new Label();
            this.txtCCCD = new TextBox();
            this.lblSDT = new Label();
            this.txtSDT = new TextBox();
            this.lblPhong = new Label();
            this.cboPhong = new ComboBox();
            this.lblQue = new Label();
            this.txtQueQuan = new TextBox();
            this.lblNgay = new Label();
            this.dtpNgayVaoO = new DateTimePicker();
            this.lblTT = new Label();
            this.cboTrangThai = new ComboBox();
            this.btnThem = new Button();
            this.btnSua = new Button();
            this.btnXoa = new Button();
            this.btnLamMoi = new Button();
            this.lblLoc = new Label();
            this.cboLocTrangThai = new ComboBox();
            this.txtTimKiem = new TextBox();
            this.btnTimKiem = new Button();
            this.dgvNguoiThue = new DataGridView();

            ((System.ComponentModel.ISupportInitialize)(this.dgvNguoiThue)).BeginInit();
            this.SuspendLayout();

            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.lblTitle.ForeColor = Color.DarkBlue;
            this.lblTitle.Location = new Point(20, 15);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Text = "QUẢN LÝ NGƯỜI THUÊ";

            // Hàng 1
            this.lblMa.AutoSize = true;
            this.lblMa.Location = new Point(20, 60);
            this.lblMa.Name = "lblMa";
            this.lblMa.Text = "Mã NT:";

            this.txtMaNT.BackColor = Color.WhiteSmoke;
            this.txtMaNT.Location = new Point(95, 57);
            this.txtMaNT.Name = "txtMaNT";
            this.txtMaNT.ReadOnly = true;
            this.txtMaNT.Size = new Size(80, 23);

            this.lblHoTen.AutoSize = true;
            this.lblHoTen.Location = new Point(200, 60);
            this.lblHoTen.Name = "lblHoTen";
            this.lblHoTen.Text = "Họ tên:";

            this.txtHoTen.Location = new Point(260, 57);
            this.txtHoTen.Name = "txtHoTen";
            this.txtHoTen.Size = new Size(220, 23);

            this.lblCCCD.AutoSize = true;
            this.lblCCCD.Location = new Point(505, 60);
            this.lblCCCD.Name = "lblCCCD";
            this.lblCCCD.Text = "CCCD:";

            this.txtCCCD.Location = new Point(560, 57);
            this.txtCCCD.Name = "txtCCCD";
            this.txtCCCD.Size = new Size(140, 23);

            this.lblSDT.AutoSize = true;
            this.lblSDT.Location = new Point(720, 60);
            this.lblSDT.Name = "lblSDT";
            this.lblSDT.Text = "SĐT:";

            this.txtSDT.Location = new Point(765, 57);
            this.txtSDT.Name = "txtSDT";
            this.txtSDT.Size = new Size(155, 23);

            // Hàng 2
            this.lblPhong.AutoSize = true;
            this.lblPhong.Location = new Point(20, 98);
            this.lblPhong.Name = "lblPhong";
            this.lblPhong.Text = "Phòng trọ:";

            this.cboPhong.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboPhong.Location = new Point(95, 95);
            this.cboPhong.Name = "cboPhong";
            this.cboPhong.Size = new Size(175, 23);

            this.lblQue.AutoSize = true;
            this.lblQue.Location = new Point(290, 98);
            this.lblQue.Name = "lblQue";
            this.lblQue.Text = "Quê quán:";

            this.txtQueQuan.Location = new Point(365, 95);
            this.txtQueQuan.Name = "txtQueQuan";
            this.txtQueQuan.Size = new Size(175, 23);

            this.lblNgay.AutoSize = true;
            this.lblNgay.Location = new Point(560, 98);
            this.lblNgay.Name = "lblNgay";
            this.lblNgay.Text = "Ngày vào ở:";

            this.dtpNgayVaoO.Checked = false;
            this.dtpNgayVaoO.Format = DateTimePickerFormat.Short;
            this.dtpNgayVaoO.Location = new Point(645, 95);
            this.dtpNgayVaoO.Name = "dtpNgayVaoO";
            this.dtpNgayVaoO.ShowCheckBox = true;
            this.dtpNgayVaoO.Size = new Size(115, 23);

            this.lblTT.AutoSize = true;
            this.lblTT.Location = new Point(775, 98);
            this.lblTT.Name = "lblTT";
            this.lblTT.Text = "Trạng thái:";

            this.cboTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboTrangThai.Items.AddRange(new object[] { "DangO", "DaTraPhong" });
            this.cboTrangThai.Location = new Point(845, 95);
            this.cboTrangThai.Name = "cboTrangThai";
            this.cboTrangThai.Size = new Size(95, 23);

            // Hàng 3: Nút bấm + Tìm kiếm/Lọc
            this.btnThem.Location = new Point(20, 140);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new Size(85, 30);
            this.btnThem.Text = "Thêm";

            this.btnSua.Location = new Point(115, 140);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new Size(85, 30);
            this.btnSua.Text = "Sửa";

            this.btnXoa.Location = new Point(210, 140);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new Size(85, 30);
            this.btnXoa.Text = "Xóa";

            this.btnLamMoi.Location = new Point(305, 140);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Size = new Size(85, 30);
            this.btnLamMoi.Text = "Làm mới";

            this.lblLoc.AutoSize = true;
            this.lblLoc.Location = new Point(415, 146);
            this.lblLoc.Name = "lblLoc";
            this.lblLoc.Text = "Lọc trạng thái:";

            this.cboLocTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboLocTrangThai.Items.AddRange(new object[] { "Tất cả", "DangO", "DaTraPhong" });
            this.cboLocTrangThai.Location = new Point(505, 142);
            this.cboLocTrangThai.Name = "cboLocTrangThai";
            this.cboLocTrangThai.Size = new Size(110, 23);

            this.txtTimKiem.Location = new Point(625, 143);
            this.txtTimKiem.Name = "txtTimKiem";
            this.txtTimKiem.Size = new Size(205, 23);

            this.btnTimKiem.Location = new Point(840, 140);
            this.btnTimKiem.Name = "btnTimKiem";
            this.btnTimKiem.Size = new Size(80, 30);
            this.btnTimKiem.Text = "Tìm kiếm";

            // dgvNguoiThue (Tự giãn 4 phía khi phóng to Form)
            this.dgvNguoiThue.AllowUserToAddRows = false;
            this.dgvNguoiThue.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.dgvNguoiThue.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvNguoiThue.Location = new Point(20, 188);
            this.dgvNguoiThue.Name = "dgvNguoiThue";
            this.dgvNguoiThue.ReadOnly = true;
            this.dgvNguoiThue.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvNguoiThue.Size = new Size(900, 350);

            // frmNguoiThue
            this.AutoScaleMode = AutoScaleMode.None;
            this.ClientSize = new Size(944, 561);
            this.Controls.AddRange(new Control[] {
                this.lblTitle, this.lblMa, this.txtMaNT, this.lblHoTen, this.txtHoTen, this.lblCCCD, this.txtCCCD, this.lblSDT, this.txtSDT,
                this.lblPhong, this.cboPhong, this.lblQue, this.txtQueQuan, this.lblNgay, this.dtpNgayVaoO, this.lblTT, this.cboTrangThai,
                this.btnThem, this.btnSua, this.btnXoa, this.btnLamMoi, this.lblLoc, this.cboLocTrangThai, this.txtTimKiem, this.btnTimKiem, this.dgvNguoiThue
            });
            this.Name = "frmNguoiThue";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Quản Lý Người Thuê";

            ((System.ComponentModel.ISupportInitialize)(this.dgvNguoiThue)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}