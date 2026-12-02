using System;
using System.Drawing;
using System.Windows.Forms;

namespace quanlynhatrothongminh.GUI
{
    partial class frmHoaDon
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblTitle;
        private Label lblThang;
        private NumericUpDown numThang;
        private Label lblNam;
        private NumericUpDown numNam;
        private Label lblHD;
        private ComboBox cboHopDong;
        private Button btnLapHoaDon;
        private Label lblMa;
        private TextBox txtMaHoaDon;
        private Label lblPhong;
        private TextBox txtTienPhong;
        private Label lblDien;
        private TextBox txtTienDien;
        private Label lblNuoc;
        private TextBox txtTienNuoc;
        private Label lblDV;
        private TextBox txtTienDichVu;
        private Label lblTong;
        private Label lblTongTienValue;
        private Button btnXoaHoaDon;
        private Button btnLamMoi;
        private Label lblLoc;
        private ComboBox cboLocTrangThai;
        private DataGridView dgvHoaDon;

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
            this.lblThang = new Label();
            this.numThang = new NumericUpDown();
            this.lblNam = new Label();
            this.numNam = new NumericUpDown();
            this.lblHD = new Label();
            this.cboHopDong = new ComboBox();
            this.btnLapHoaDon = new Button();
            this.lblMa = new Label();
            this.txtMaHoaDon = new TextBox();
            this.lblPhong = new Label();
            this.txtTienPhong = new TextBox();
            this.lblDien = new Label();
            this.txtTienDien = new TextBox();
            this.lblNuoc = new Label();
            this.txtTienNuoc = new TextBox();
            this.lblDV = new Label();
            this.txtTienDichVu = new TextBox();
            this.lblTong = new Label();
            this.lblTongTienValue = new Label();
            this.btnXoaHoaDon = new Button();
            this.btnLamMoi = new Button();
            this.lblLoc = new Label();
            this.cboLocTrangThai = new ComboBox();
            this.dgvHoaDon = new DataGridView();

            ((System.ComponentModel.ISupportInitialize)(this.numThang)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numNam)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHoaDon)).BeginInit();
            this.SuspendLayout();

            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.lblTitle.ForeColor = Color.DarkBlue;
            this.lblTitle.Location = new Point(20, 15);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Text = "QUẢN LÝ HÓA ĐƠN HÀNG THÁNG";

            // Hàng 1: Chọn kỳ hóa đơn & Hợp đồng
            this.lblThang.AutoSize = true;
            this.lblThang.Location = new Point(20, 60);
            this.lblThang.Name = "lblThang";
            this.lblThang.Text = "Tháng:";

            this.numThang.Location = new Point(70, 57);
            this.numThang.Maximum = new decimal(new int[] { 12, 0, 0, 0 });
            this.numThang.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numThang.Name = "numThang";
            this.numThang.Size = new Size(55, 23);
            this.numThang.Value = new decimal(new int[] { 1, 0, 0, 0 });

            this.lblNam.AutoSize = true;
            this.lblNam.Location = new Point(140, 60);
            this.lblNam.Name = "lblNam";
            this.lblNam.Text = "Năm:";

            this.numNam.Location = new Point(180, 57);
            this.numNam.Maximum = new decimal(new int[] { 2050, 0, 0, 0 });
            this.numNam.Minimum = new decimal(new int[] { 2020, 0, 0, 0 });
            this.numNam.Name = "numNam";
            this.numNam.Size = new Size(70, 23);
            this.numNam.Value = new decimal(new int[] { 2026, 0, 0, 0 });

            this.lblHD.AutoSize = true;
            this.lblHD.Location = new Point(270, 60);
            this.lblHD.Name = "lblHD";
            this.lblHD.Text = "Chọn Phòng / Hợp đồng:";

            this.cboHopDong.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboHopDong.Location = new Point(420, 57);
            this.cboHopDong.Name = "cboHopDong";
            this.cboHopDong.Size = new Size(340, 23);

            this.btnLapHoaDon.BackColor = Color.LightSkyBlue;
            this.btnLapHoaDon.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnLapHoaDon.Location = new Point(775, 54);
            this.btnLapHoaDon.Name = "btnLapHoaDon";
            this.btnLapHoaDon.Size = new Size(165, 30);
            this.btnLapHoaDon.Text = "Tính && Xuất Hóa Đơn";

            // Hàng 2: Chi tiết các khoản tiền
            this.lblMa.AutoSize = true;
            this.lblMa.Location = new Point(20, 102);
            this.lblMa.Name = "lblMa";
            this.lblMa.Text = "Mã HĐơn:";

            this.txtMaHoaDon.BackColor = Color.WhiteSmoke;
            this.txtMaHoaDon.Location = new Point(85, 99);
            this.txtMaHoaDon.Name = "txtMaHoaDon";
            this.txtMaHoaDon.ReadOnly = true;
            this.txtMaHoaDon.Size = new Size(65, 23);

            this.lblPhong.AutoSize = true;
            this.lblPhong.Location = new Point(165, 102);
            this.lblPhong.Name = "lblPhong";
            this.lblPhong.Text = "Tiền phòng:";

            this.txtTienPhong.BackColor = Color.WhiteSmoke;
            this.txtTienPhong.Location = new Point(238, 99);
            this.txtTienPhong.Name = "txtTienPhong";
            this.txtTienPhong.ReadOnly = true;
            this.txtTienPhong.Size = new Size(105, 23);

            this.lblDien.AutoSize = true;
            this.lblDien.Location = new Point(355, 102);
            this.lblDien.Name = "lblDien";
            this.lblDien.Text = "Tiền điện:";

            this.txtTienDien.BackColor = Color.WhiteSmoke;
            this.txtTienDien.Location = new Point(418, 99);
            this.txtTienDien.Name = "txtTienDien";
            this.txtTienDien.ReadOnly = true;
            this.txtTienDien.Size = new Size(95, 23);

            this.lblNuoc.AutoSize = true;
            this.lblNuoc.Location = new Point(525, 102);
            this.lblNuoc.Name = "lblNuoc";
            this.lblNuoc.Text = "Tiền nước:";

            this.txtTienNuoc.BackColor = Color.WhiteSmoke;
            this.txtTienNuoc.Location = new Point(592, 99);
            this.txtTienNuoc.Name = "txtTienNuoc";
            this.txtTienNuoc.ReadOnly = true;
            this.txtTienNuoc.Size = new Size(95, 23);

            this.lblDV.AutoSize = true;
            this.lblDV.Location = new Point(700, 102);
            this.lblDV.Name = "lblDV";
            this.lblDV.Text = "Tiền DV:";

            this.txtTienDichVu.BackColor = Color.WhiteSmoke;
            this.txtTienDichVu.Location = new Point(755, 99);
            this.txtTienDichVu.Name = "txtTienDichVu";
            this.txtTienDichVu.ReadOnly = true;
            this.txtTienDichVu.Size = new Size(95, 23);

            // Hàng 3: Tổng tiền + Nút xóa + Lọc
            this.lblTong.AutoSize = true;
            this.lblTong.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.lblTong.Location = new Point(20, 145);
            this.lblTong.Name = "lblTong";
            this.lblTong.Text = "TỔNG CỘNG:";

            this.lblTongTienValue.AutoSize = true;
            this.lblTongTienValue.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.lblTongTienValue.ForeColor = Color.Red;
            this.lblTongTienValue.Location = new Point(120, 142);
            this.lblTongTienValue.Name = "lblTongTienValue";
            this.lblTongTienValue.Text = "0 VNĐ";

            this.btnXoaHoaDon.Location = new Point(340, 140);
            this.btnXoaHoaDon.Name = "btnXoaHoaDon";
            this.btnXoaHoaDon.Size = new Size(105, 30);
            this.btnXoaHoaDon.Text = "Xóa hóa đơn";

            this.btnLamMoi.Location = new Point(455, 140);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Size = new Size(85, 30);
            this.btnLamMoi.Text = "Làm mới";

            this.lblLoc.AutoSize = true;
            this.lblLoc.Location = new Point(660, 146);
            this.lblLoc.Name = "lblLoc";
            this.lblLoc.Text = "Lọc trạng thái:";

            this.cboLocTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboLocTrangThai.Items.AddRange(new object[] { "Tất cả", "ChuaThanhToan", "DaThanhToan" });
            this.cboLocTrangThai.Location = new Point(755, 142);
            this.cboLocTrangThai.Name = "cboLocTrangThai";
            this.cboLocTrangThai.Size = new Size(185, 23);

            // dgvHoaDon (Tự giãn 4 phía khi phóng to Form)
            this.dgvHoaDon.AllowUserToAddRows = false;
            this.dgvHoaDon.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.dgvHoaDon.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvHoaDon.Location = new Point(20, 188);
            this.dgvHoaDon.Name = "dgvHoaDon";
            this.dgvHoaDon.ReadOnly = true;
            this.dgvHoaDon.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvHoaDon.Size = new Size(920, 360);

            // frmHoaDon
            this.AutoScaleMode = AutoScaleMode.None;
            this.ClientSize = new Size(964, 571);
            this.Controls.AddRange(new Control[] {
                this.lblTitle, this.lblThang, this.numThang, this.lblNam, this.numNam, this.lblHD, this.cboHopDong, this.btnLapHoaDon,
                this.lblMa, this.txtMaHoaDon, this.lblPhong, this.txtTienPhong, this.lblDien, this.txtTienDien, this.lblNuoc, this.txtTienNuoc, this.lblDV, this.txtTienDichVu,
                this.lblTong, this.lblTongTienValue, this.btnXoaHoaDon, this.btnLamMoi, this.lblLoc, this.cboLocTrangThai, this.dgvHoaDon
            });
            this.Name = "frmHoaDon";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Quản Lý Hóa Đơn Hàng Tháng";

            ((System.ComponentModel.ISupportInitialize)(this.numThang)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numNam)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHoaDon)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}