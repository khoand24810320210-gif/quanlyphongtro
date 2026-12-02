using System;
using System.Drawing;
using System.Windows.Forms;

namespace quanlynhatrothongminh.GUI
{
    partial class frmDienNuocDichVu
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblTitle;
        private TabControl tabControl;
        private TabPage tabChiSo;
        private TabPage tabDichVu;

        // Controls Tab 1: Chỉ số điện nước
        private Label lblThang;
        private NumericUpDown numThang;
        private Label lblNam;
        private NumericUpDown numNam;
        private Label lblPhong;
        private ComboBox cboPhong;
        private Label lblMaCS;
        private TextBox txtMaChiSo;
        private Label lblDienCu;
        private TextBox txtDienCu;
        private Label lblDienMoi;
        private TextBox txtDienMoi;
        private Label lblNuocCu;
        private TextBox txtNuocCu;
        private Label lblNuocMoi;
        private TextBox txtNuocMoi;
        private Label lblPhiDV;
        private TextBox txtPhiDVKhac;
        private Button btnLuuCS;
        private Button btnSuaCS;
        private Button btnXoaCS;
        private Button btnLamMoiCS;
        private DataGridView dgvChiSo;

        // Controls Tab 2: Đơn giá dịch vụ
        private Label lblMaDV;
        private TextBox txtMaDV;
        private Label lblTenDV;
        private TextBox txtTenDV;
        private Label lblDonGia;
        private TextBox txtDonGia;
        private Label lblDVT;
        private TextBox txtDonViTinh;
        private Button btnThemDV;
        private Button btnSuaDV;
        private Button btnXoaDV;
        private Button btnLamMoiDV;
        private DataGridView dgvDichVu;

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
            this.tabControl = new TabControl();
            this.tabChiSo = new TabPage();
            this.tabDichVu = new TabPage();

            this.lblThang = new Label();
            this.numThang = new NumericUpDown();
            this.lblNam = new Label();
            this.numNam = new NumericUpDown();
            this.lblPhong = new Label();
            this.cboPhong = new ComboBox();
            this.lblMaCS = new Label();
            this.txtMaChiSo = new TextBox();
            this.lblDienCu = new Label();
            this.txtDienCu = new TextBox();
            this.lblDienMoi = new Label();
            this.txtDienMoi = new TextBox();
            this.lblNuocCu = new Label();
            this.txtNuocCu = new TextBox();
            this.lblNuocMoi = new Label();
            this.txtNuocMoi = new TextBox();
            this.lblPhiDV = new Label();
            this.txtPhiDVKhac = new TextBox();
            this.btnLuuCS = new Button();
            this.btnSuaCS = new Button();
            this.btnXoaCS = new Button();
            this.btnLamMoiCS = new Button();
            this.dgvChiSo = new DataGridView();

            this.lblMaDV = new Label();
            this.txtMaDV = new TextBox();
            this.lblTenDV = new Label();
            this.txtTenDV = new TextBox();
            this.lblDonGia = new Label();
            this.txtDonGia = new TextBox();
            this.lblDVT = new Label();
            this.txtDonViTinh = new TextBox();
            this.btnThemDV = new Button();
            this.btnSuaDV = new Button();
            this.btnXoaDV = new Button();
            this.btnLamMoiDV = new Button();
            this.dgvDichVu = new DataGridView();

            this.tabControl.SuspendLayout();
            this.tabChiSo.SuspendLayout();
            this.tabDichVu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numThang)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numNam)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvChiSo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDichVu)).BeginInit();
            this.SuspendLayout();

            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.lblTitle.ForeColor = Color.DarkBlue;
            this.lblTitle.Location = new Point(20, 12);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Text = "QUẢN LÝ ĐIỆN, NƯỚC & DỊCH VỤ";

            // tabControl
            this.tabControl.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.tabControl.Controls.Add(this.tabChiSo);
            this.tabControl.Controls.Add(this.tabDichVu);
            this.tabControl.Location = new Point(20, 50);
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedIndex = 0;
            this.tabControl.Size = new Size(925, 505);

            // ================= TAB 1: GHI CHỈ SỐ ĐIỆN NƯỚC =================
            this.tabChiSo.BackColor = SystemColors.Control;
            this.tabChiSo.Location = new Point(4, 24);
            this.tabChiSo.Name = "tabChiSo";
            this.tabChiSo.Padding = new Padding(3);
            this.tabChiSo.Size = new Size(917, 477);
            this.tabChiSo.Text = "1. Ghi chỉ số Điện - Nước hàng tháng";

            this.lblThang.AutoSize = true;
            this.lblThang.Location = new Point(15, 20);
            this.lblThang.Name = "lblThang";
            this.lblThang.Text = "Tháng:";

            this.numThang.Location = new Point(65, 17);
            this.numThang.Maximum = new decimal(new int[] { 12, 0, 0, 0 });
            this.numThang.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numThang.Name = "numThang";
            this.numThang.Size = new Size(55, 23);
            this.numThang.Value = new decimal(new int[] { 1, 0, 0, 0 });

            this.lblNam.AutoSize = true;
            this.lblNam.Location = new Point(135, 20);
            this.lblNam.Name = "lblNam";
            this.lblNam.Text = "Năm:";

            this.numNam.Location = new Point(175, 17);
            this.numNam.Maximum = new decimal(new int[] { 2050, 0, 0, 0 });
            this.numNam.Minimum = new decimal(new int[] { 2020, 0, 0, 0 });
            this.numNam.Name = "numNam";
            this.numNam.Size = new Size(70, 23);
            this.numNam.Value = new decimal(new int[] { 2026, 0, 0, 0 });

            this.lblPhong.AutoSize = true;
            this.lblPhong.Location = new Point(265, 20);
            this.lblPhong.Name = "lblPhong";
            this.lblPhong.Text = "Phòng đang thuê:";

            this.cboPhong.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboPhong.Location = new Point(375, 17);
            this.cboPhong.Name = "cboPhong";
            this.cboPhong.Size = new Size(280, 23);

            this.lblMaCS.AutoSize = true;
            this.lblMaCS.Location = new Point(680, 20);
            this.lblMaCS.Name = "lblMaCS";
            this.lblMaCS.Text = "Mã CS:";

            this.txtMaChiSo.BackColor = Color.WhiteSmoke;
            this.txtMaChiSo.Location = new Point(730, 17);
            this.txtMaChiSo.Name = "txtMaChiSo";
            this.txtMaChiSo.ReadOnly = true;
            this.txtMaChiSo.Size = new Size(80, 23);

            this.lblDienCu.AutoSize = true;
            this.lblDienCu.Location = new Point(15, 58);
            this.lblDienCu.Name = "lblDienCu";
            this.lblDienCu.Text = "Điện cũ:";

            this.txtDienCu.Location = new Point(75, 55);
            this.txtDienCu.Name = "txtDienCu";
            this.txtDienCu.Size = new Size(85, 23);
            this.txtDienCu.Text = "0";

            this.lblDienMoi.AutoSize = true;
            this.lblDienMoi.Location = new Point(175, 58);
            this.lblDienMoi.Name = "lblDienMoi";
            this.lblDienMoi.Text = "Điện mới:";

            this.txtDienMoi.Location = new Point(240, 55);
            this.txtDienMoi.Name = "txtDienMoi";
            this.txtDienMoi.Size = new Size(85, 23);
            this.txtDienMoi.Text = "0";

            this.lblNuocCu.AutoSize = true;
            this.lblNuocCu.Location = new Point(345, 58);
            this.lblNuocCu.Name = "lblNuocCu";
            this.lblNuocCu.Text = "Nước cũ:";

            this.txtNuocCu.Location = new Point(405, 55);
            this.txtNuocCu.Name = "txtNuocCu";
            this.txtNuocCu.Size = new Size(85, 23);
            this.txtNuocCu.Text = "0";

            this.lblNuocMoi.AutoSize = true;
            this.lblNuocMoi.Location = new Point(505, 58);
            this.lblNuocMoi.Name = "lblNuocMoi";
            this.lblNuocMoi.Text = "Nước mới:";

            this.txtNuocMoi.Location = new Point(575, 55);
            this.txtNuocMoi.Name = "txtNuocMoi";
            this.txtNuocMoi.Size = new Size(85, 23);
            this.txtNuocMoi.Text = "0";

            this.lblPhiDV.AutoSize = true;
            this.lblPhiDV.Location = new Point(675, 58);
            this.lblPhiDV.Name = "lblPhiDV";
            this.lblPhiDV.Text = "Phí DV khác (Wifi/Rác):";

            this.txtPhiDVKhac.Location = new Point(810, 55);
            this.txtPhiDVKhac.Name = "txtPhiDVKhac";
            this.txtPhiDVKhac.Size = new Size(95, 23);
            this.txtPhiDVKhac.Text = "130000";

            this.btnLuuCS.Location = new Point(15, 98);
            this.btnLuuCS.Name = "btnLuuCS";
            this.btnLuuCS.Size = new Size(95, 30);
            this.btnLuuCS.Text = "Lưu chỉ số";

            this.btnSuaCS.Location = new Point(120, 98);
            this.btnSuaCS.Name = "btnSuaCS";
            this.btnSuaCS.Size = new Size(95, 30);
            this.btnSuaCS.Text = "Cập nhật";

            this.btnXoaCS.Location = new Point(225, 98);
            this.btnXoaCS.Name = "btnXoaCS";
            this.btnXoaCS.Size = new Size(80, 30);
            this.btnXoaCS.Text = "Xóa";

            this.btnLamMoiCS.Location = new Point(315, 98);
            this.btnLamMoiCS.Name = "btnLamMoiCS";
            this.btnLamMoiCS.Size = new Size(85, 30);
            this.btnLamMoiCS.Text = "Làm mới";

            this.dgvChiSo.AllowUserToAddRows = false;
            this.dgvChiSo.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.dgvChiSo.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvChiSo.Location = new Point(15, 142);
            this.dgvChiSo.Name = "dgvChiSo";
            this.dgvChiSo.ReadOnly = true;
            this.dgvChiSo.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvChiSo.Size = new Size(890, 320);

            this.tabChiSo.Controls.AddRange(new Control[] {
                this.lblThang, this.numThang, this.lblNam, this.numNam, this.lblPhong, this.cboPhong, this.lblMaCS, this.txtMaChiSo,
                this.lblDienCu, this.txtDienCu, this.lblDienMoi, this.txtDienMoi, this.lblNuocCu, this.txtNuocCu, this.lblNuocMoi, this.txtNuocMoi, this.lblPhiDV, this.txtPhiDVKhac,
                this.btnLuuCS, this.btnSuaCS, this.btnXoaCS, this.btnLamMoiCS, this.dgvChiSo
            });

            // ================= TAB 2: BẢNG ĐƠN GIÁ DỊCH VỤ =================
            this.tabDichVu.BackColor = SystemColors.Control;
            this.tabDichVu.Location = new Point(4, 24);
            this.tabDichVu.Name = "tabDichVu";
            this.tabDichVu.Padding = new Padding(3);
            this.tabDichVu.Size = new Size(917, 477);
            this.tabDichVu.Text = "2. Bảng đơn giá Dịch vụ";

            this.lblMaDV.AutoSize = true;
            this.lblMaDV.Location = new Point(15, 22);
            this.lblMaDV.Name = "lblMaDV";
            this.lblMaDV.Text = "Mã DV:";

            this.txtMaDV.BackColor = Color.WhiteSmoke;
            this.txtMaDV.Location = new Point(70, 19);
            this.txtMaDV.Name = "txtMaDV";
            this.txtMaDV.ReadOnly = true;
            this.txtMaDV.Size = new Size(70, 23);

            this.lblTenDV.AutoSize = true;
            this.lblTenDV.Location = new Point(160, 22);
            this.lblTenDV.Name = "lblTenDV";
            this.lblTenDV.Text = "Tên dịch vụ:";

            this.txtTenDV.Location = new Point(240, 19);
            this.txtTenDV.Name = "txtTenDV";
            this.txtTenDV.Size = new Size(220, 23);

            this.lblDonGia.AutoSize = true;
            this.lblDonGia.Location = new Point(480, 22);
            this.lblDonGia.Name = "lblDonGia";
            this.lblDonGia.Text = "Đơn giá:";

            this.txtDonGia.Location = new Point(540, 19);
            this.txtDonGia.Name = "txtDonGia";
            this.txtDonGia.Size = new Size(130, 23);

            this.lblDVT.AutoSize = true;
            this.lblDVT.Location = new Point(690, 22);
            this.lblDVT.Name = "lblDVT";
            this.lblDVT.Text = "Đơn vị tính:";

            this.txtDonViTinh.Location = new Point(765, 19);
            this.txtDonViTinh.Name = "txtDonViTinh";
            this.txtDonViTinh.Size = new Size(135, 23);

            this.btnThemDV.Location = new Point(15, 62);
            this.btnThemDV.Name = "btnThemDV";
            this.btnThemDV.Size = new Size(90, 30);
            this.btnThemDV.Text = "Thêm DV";

            this.btnSuaDV.Location = new Point(115, 62);
            this.btnSuaDV.Name = "btnSuaDV";
            this.btnSuaDV.Size = new Size(90, 30);
            this.btnSuaDV.Text = "Sửa DV";

            this.btnXoaDV.Location = new Point(215, 62);
            this.btnXoaDV.Name = "btnXoaDV";
            this.btnXoaDV.Size = new Size(90, 30);
            this.btnXoaDV.Text = "Xóa DV";

            this.btnLamMoiDV.Location = new Point(315, 62);
            this.btnLamMoiDV.Name = "btnLamMoiDV";
            this.btnLamMoiDV.Size = new Size(90, 30);
            this.btnLamMoiDV.Text = "Làm mới";

            this.dgvDichVu.AllowUserToAddRows = false;
            this.dgvDichVu.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.dgvDichVu.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDichVu.Location = new Point(15, 105);
            this.dgvDichVu.Name = "dgvDichVu";
            this.dgvDichVu.ReadOnly = true;
            this.dgvDichVu.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvDichVu.Size = new Size(890, 355);

            this.tabDichVu.Controls.AddRange(new Control[] {
                this.lblMaDV, this.txtMaDV, this.lblTenDV, this.txtTenDV, this.lblDonGia, this.txtDonGia, this.lblDVT, this.txtDonViTinh,
                this.btnThemDV, this.btnSuaDV, this.btnXoaDV, this.btnLamMoiDV, this.dgvDichVu
            });

            // frmDienNuocDichVu
            this.AutoScaleMode = AutoScaleMode.None;
            this.ClientSize = new Size(964, 571);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.tabControl);
            this.Name = "frmDienNuocDichVu";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Quản Lý Điện, Nước & Dịch Vụ";

            this.tabControl.ResumeLayout(false);
            this.tabChiSo.ResumeLayout(false);
            this.tabChiSo.PerformLayout();
            this.tabDichVu.ResumeLayout(false);
            this.tabDichVu.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numThang)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numNam)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvChiSo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDichVu)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}