using System;
using System.Drawing;
using System.Windows.Forms;

namespace quanlynhatrothongminh.GUI
{
    partial class frmKhuTro
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblTitle;
        private Label lblMa;
        private TextBox txtMa;
        private Label lblTen;
        private TextBox txtTen;
        private Label lblSoTang;
        private NumericUpDown numSoTang;
        private Label lblDiaChi;
        private TextBox txtDiaChi;
        private Label lblGhiChu;
        private TextBox txtGhiChu;
        private Button btnThem;
        private Button btnSua;
        private Button btnXoa;
        private Button btnLamMoi;
        private TextBox txtTimKiem;
        private Button btnTimKiem;
        private DataGridView dgvKhuTro;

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
            this.txtMa = new TextBox();
            this.lblTen = new Label();
            this.txtTen = new TextBox();
            this.lblSoTang = new Label();
            this.numSoTang = new NumericUpDown();
            this.lblDiaChi = new Label();
            this.txtDiaChi = new TextBox();
            this.lblGhiChu = new Label();
            this.txtGhiChu = new TextBox();
            this.btnThem = new Button();
            this.btnSua = new Button();
            this.btnXoa = new Button();
            this.btnLamMoi = new Button();
            this.txtTimKiem = new TextBox();
            this.btnTimKiem = new Button();
            this.dgvKhuTro = new DataGridView();

            ((System.ComponentModel.ISupportInitialize)(this.numSoTang)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKhuTro)).BeginInit();
            this.SuspendLayout();

            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.lblTitle.ForeColor = Color.DarkBlue;
            this.lblTitle.Location = new Point(20, 15);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Text = "QUẢN LÝ KHU TRỌ";

            // lblMa & txtMa
            this.lblMa.AutoSize = true;
            this.lblMa.Location = new Point(20, 60);
            this.lblMa.Name = "lblMa";
            this.lblMa.Text = "Mã khu trọ:";

            this.txtMa.BackColor = Color.WhiteSmoke;
            this.txtMa.Location = new Point(110, 57);
            this.txtMa.Name = "txtMa";
            this.txtMa.ReadOnly = true;
            this.txtMa.Size = new Size(120, 23);

            // lblTen & txtTen
            this.lblTen.AutoSize = true;
            this.lblTen.Location = new Point(260, 60);
            this.lblTen.Name = "lblTen";
            this.lblTen.Text = "Tên khu trọ:";

            this.txtTen.Location = new Point(350, 57);
            this.txtTen.Name = "txtTen";
            this.txtTen.Size = new Size(220, 23);

            // lblSoTang & numSoTang
            this.lblSoTang.AutoSize = true;
            this.lblSoTang.Location = new Point(600, 60);
            this.lblSoTang.Name = "lblSoTang";
            this.lblSoTang.Text = "Số tầng:";

            this.numSoTang.Location = new Point(665, 57);
            this.numSoTang.Maximum = new decimal(new int[] { 50, 0, 0, 0 });
            this.numSoTang.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numSoTang.Name = "numSoTang";
            this.numSoTang.Size = new Size(130, 23);
            this.numSoTang.Value = new decimal(new int[] { 1, 0, 0, 0 });

            // lblDiaChi & txtDiaChi
            this.lblDiaChi.AutoSize = true;
            this.lblDiaChi.Location = new Point(20, 95);
            this.lblDiaChi.Name = "lblDiaChi";
            this.lblDiaChi.Text = "Địa chỉ:";

            this.txtDiaChi.Location = new Point(110, 92);
            this.txtDiaChi.Name = "txtDiaChi";
            this.txtDiaChi.Size = new Size(685, 23);

            // lblGhiChu & txtGhiChu
            this.lblGhiChu.AutoSize = true;
            this.lblGhiChu.Location = new Point(20, 130);
            this.lblGhiChu.Name = "lblGhiChu";
            this.lblGhiChu.Text = "Ghi chú:";

            this.txtGhiChu.Location = new Point(110, 127);
            this.txtGhiChu.Name = "txtGhiChu";
            this.txtGhiChu.Size = new Size(685, 23);

            // Hàng nút bấm & Tìm kiếm
            this.btnThem.Location = new Point(110, 165);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new Size(90, 30);
            this.btnThem.Text = "Thêm";

            this.btnSua.Location = new Point(210, 165);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new Size(90, 30);
            this.btnSua.Text = "Sửa";

            this.btnXoa.Location = new Point(310, 165);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new Size(90, 30);
            this.btnXoa.Text = "Xóa";

            this.btnLamMoi.Location = new Point(410, 165);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Size = new Size(90, 30);
            this.btnLamMoi.Text = "Làm mới";

            this.txtTimKiem.Location = new Point(530, 168);
            this.txtTimKiem.Name = "txtTimKiem";
            this.txtTimKiem.Size = new Size(175, 23);

            this.btnTimKiem.Location = new Point(715, 165);
            this.btnTimKiem.Name = "btnTimKiem";
            this.btnTimKiem.Size = new Size(80, 30);
            this.btnTimKiem.Text = "Tìm kiếm";

            // dgvKhuTro (Tự giãn 4 phía khi phóng to Form)
            this.dgvKhuTro.AllowUserToAddRows = false;
            this.dgvKhuTro.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.dgvKhuTro.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvKhuTro.Location = new Point(20, 210);
            this.dgvKhuTro.Name = "dgvKhuTro";
            this.dgvKhuTro.ReadOnly = true;
            this.dgvKhuTro.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvKhuTro.Size = new Size(775, 290);

            // frmKhuTro
            this.AutoScaleMode = AutoScaleMode.None;
            this.ClientSize = new Size(834, 521);
            this.Controls.AddRange(new Control[] {
                this.lblTitle, this.lblMa, this.txtMa, this.lblTen, this.txtTen, this.lblSoTang, this.numSoTang,
                this.lblDiaChi, this.txtDiaChi, this.lblGhiChu, this.txtGhiChu,
                this.btnThem, this.btnSua, this.btnXoa, this.btnLamMoi, this.txtTimKiem, this.btnTimKiem, this.dgvKhuTro
            });
            this.Name = "frmKhuTro";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Quản Lý Khu Trọ";

            ((System.ComponentModel.ISupportInitialize)(this.numSoTang)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKhuTro)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}