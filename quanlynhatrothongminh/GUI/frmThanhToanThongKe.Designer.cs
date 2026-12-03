namespace quanlynhatrothongminh.GUI
{
    partial class frmThanhToanThongKe
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.tabControl = new System.Windows.Forms.TabControl();
            this.tabThanhToan = new System.Windows.Forms.TabPage();
            this.dgvLichSu = new System.Windows.Forms.DataGridView();
            this.lblLichSuList = new System.Windows.Forms.Label();
            this.dgvCongNo = new System.Windows.Forms.DataGridView();
            this.lblCongNoList = new System.Windows.Forms.Label();
            this.btnHuyThanhToan = new System.Windows.Forms.Button();
            this.btnLamMoi = new System.Windows.Forms.Button();
            this.txtGhiChu = new System.Windows.Forms.TextBox();
            this.lblGhiChu = new System.Windows.Forms.Label();
            this.btnThanhToan = new System.Windows.Forms.Button();
            this.cboHinhThuc = new System.Windows.Forms.ComboBox();
            this.lblHinhThuc = new System.Windows.Forms.Label();
            this.txtSoTien = new System.Windows.Forms.TextBox();
            this.lblSoTien = new System.Windows.Forms.Label();
            this.txtPhongKhach = new System.Windows.Forms.TextBox();
            this.lblPhongKhach = new System.Windows.Forms.Label();
            this.txtMaHoaDon = new System.Windows.Forms.TextBox();
            this.lblMaHD = new System.Windows.Forms.Label();
            this.lblTongNoValue = new System.Windows.Forms.Label();
            this.lblTongNoTitle = new System.Windows.Forms.Label();
            this.btnTim = new System.Windows.Forms.Button();
            this.txtTimKiem = new System.Windows.Forms.TextBox();
            this.numNam = new System.Windows.Forms.NumericUpDown();
            this.numThang = new System.Windows.Forms.NumericUpDown();
            this.chkLocKy = new System.Windows.Forms.CheckBox();
            this.tabThongKe = new System.Windows.Forms.TabPage();
            this.dgvThongKe = new System.Windows.Forms.DataGridView();
            this.lblBangTK = new System.Windows.Forms.Label();
            this.grpTongQuan = new System.Windows.Forms.GroupBox();
            this.lblCongNoTK = new System.Windows.Forms.Label();
            this.lblDoanhThuTK = new System.Windows.Forms.Label();
            this.lblHopDongTK = new System.Windows.Forms.Label();
            this.lblPhongTK = new System.Windows.Forms.Label();
            this.btnXemTK = new System.Windows.Forms.Button();
            this.numNamTK = new System.Windows.Forms.NumericUpDown();
            this.lblNamTK = new System.Windows.Forms.Label();
            this.tabControl.SuspendLayout();
            this.tabThanhToan.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLichSu)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCongNo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numNam)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numThang)).BeginInit();
            this.tabThongKe.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvThongKe)).BeginInit();
            this.grpTongQuan.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numNamTK)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblTitle.Location = new System.Drawing.Point(20, 12);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(343, 25);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "THANH TOÁN, CÔNG NỢ && THỐNG KÊ";
            // 
            // tabControl
            // 
            this.tabControl.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.tabControl.Controls.Add(this.tabThanhToan);
            this.tabControl.Controls.Add(this.tabThongKe);
            this.tabControl.Location = new System.Drawing.Point(20, 48);
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedIndex = 0;
            this.tabControl.Size = new System.Drawing.Size(924, 505);
            this.tabControl.TabIndex = 1;
            // 
            // tabThanhToan
            // 
            this.tabThanhToan.BackColor = System.Drawing.SystemColors.Control;
            this.tabThanhToan.Controls.Add(this.dgvLichSu);
            this.tabThanhToan.Controls.Add(this.lblLichSuList);
            this.tabThanhToan.Controls.Add(this.dgvCongNo);
            this.tabThanhToan.Controls.Add(this.lblCongNoList);
            this.tabThanhToan.Controls.Add(this.btnHuyThanhToan);
            this.tabThanhToan.Controls.Add(this.btnLamMoi);
            this.tabThanhToan.Controls.Add(this.txtGhiChu);
            this.tabThanhToan.Controls.Add(this.lblGhiChu);
            this.tabThanhToan.Controls.Add(this.btnThanhToan);
            this.tabThanhToan.Controls.Add(this.cboHinhThuc);
            this.tabThanhToan.Controls.Add(this.lblHinhThuc);
            this.tabThanhToan.Controls.Add(this.txtSoTien);
            this.tabThanhToan.Controls.Add(this.lblSoTien);
            this.tabThanhToan.Controls.Add(this.txtPhongKhach);
            this.tabThanhToan.Controls.Add(this.lblPhongKhach);
            this.tabThanhToan.Controls.Add(this.txtMaHoaDon);
            this.tabThanhToan.Controls.Add(this.lblMaHD);
            this.tabThanhToan.Controls.Add(this.lblTongNoValue);
            this.tabThanhToan.Controls.Add(this.lblTongNoTitle);
            this.tabThanhToan.Controls.Add(this.btnTim);
            this.tabThanhToan.Controls.Add(this.txtTimKiem);
            this.tabThanhToan.Controls.Add(this.numNam);
            this.tabThanhToan.Controls.Add(this.numThang);
            this.tabThanhToan.Controls.Add(this.chkLocKy);
            this.tabThanhToan.Location = new System.Drawing.Point(4, 24);
            this.tabThanhToan.Name = "tabThanhToan";
            this.tabThanhToan.Padding = new System.Windows.Forms.Padding(3);
            this.tabThanhToan.Size = new System.Drawing.Size(916, 477);
            this.tabThanhToan.TabIndex = 0;
            this.tabThanhToan.Text = "1. Thanh toán && Quản lý Công nợ";
            // 
            // chkLocKy
            // 
            this.chkLocKy.AutoSize = true;
            this.chkLocKy.Location = new System.Drawing.Point(15, 16);
            this.chkLocKy.Name = "chkLocKy";
            this.chkLocKy.Size = new System.Drawing.Size(142, 19);
            this.chkLocKy.TabIndex = 0;
            this.chkLocKy.Text = "Lọc theo tháng/năm:";
            // 
            // numThang
            // 
            this.numThang.Enabled = false;
            this.numThang.Location = new System.Drawing.Point(165, 13);
            this.numThang.Maximum = new decimal(new int[] { 12, 0, 0, 0 });
            this.numThang.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numThang.Name = "numThang";
            this.numThang.Size = new System.Drawing.Size(50, 23);
            this.numThang.TabIndex = 1;
            this.numThang.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // numNam
            // 
            this.numNam.Enabled = false;
            this.numNam.Location = new System.Drawing.Point(222, 13);
            this.numNam.Maximum = new decimal(new int[] { 2050, 0, 0, 0 });
            this.numNam.Minimum = new decimal(new int[] { 2020, 0, 0, 0 });
            this.numNam.Name = "numNam";
            this.numNam.Size = new System.Drawing.Size(65, 23);
            this.numNam.TabIndex = 2;
            this.numNam.Value = new decimal(new int[] { 2026, 0, 0, 0 });
            // 
            // txtTimKiem
            // 
            this.txtTimKiem.Location = new System.Drawing.Point(298, 13);
            this.txtTimKiem.Name = "txtTimKiem";
            this.txtTimKiem.Size = new System.Drawing.Size(170, 23);
            this.txtTimKiem.TabIndex = 3;
            // 
            // btnTim
            // 
            this.btnTim.Location = new System.Drawing.Point(476, 11);
            this.btnTim.Name = "btnTim";
            this.btnTim.Size = new System.Drawing.Size(75, 27);
            this.btnTim.TabIndex = 4;
            this.btnTim.Text = "Tìm kiếm";
            // 
            // lblTongNoTitle
            // 
            this.lblTongNoTitle.AutoSize = true;
            this.lblTongNoTitle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblTongNoTitle.Location = new System.Drawing.Point(570, 15);
            this.lblTongNoTitle.Name = "lblTongNoTitle";
            this.lblTongNoTitle.Size = new System.Drawing.Size(92, 17);
            this.lblTongNoTitle.TabIndex = 5;
            this.lblTongNoTitle.Text = "Tổng công nợ:";
            // 
            // lblTongNoValue
            // 
            this.lblTongNoValue.AutoSize = true;
            this.lblTongNoValue.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblTongNoValue.ForeColor = System.Drawing.Color.Red;
            this.lblTongNoValue.Location = new System.Drawing.Point(668, 13);
            this.lblTongNoValue.Name = "lblTongNoValue";
            this.lblTongNoValue.Size = new System.Drawing.Size(51, 20);
            this.lblTongNoValue.TabIndex = 6;
            this.lblTongNoValue.Text = "0 VNĐ";
            // 
            // lblMaHD
            // 
            this.lblMaHD.AutoSize = true;
            this.lblMaHD.Location = new System.Drawing.Point(15, 51);
            this.lblMaHD.Name = "lblMaHD";
            this.lblMaHD.Size = new System.Drawing.Size(60, 15);
            this.lblMaHD.TabIndex = 7;
            this.lblMaHD.Text = "Mã HĐơn:";
            // 
            // txtMaHoaDon
            // 
            this.txtMaHoaDon.BackColor = System.Drawing.Color.WhiteSmoke;
            this.txtMaHoaDon.Location = new System.Drawing.Point(80, 48);
            this.txtMaHoaDon.Name = "txtMaHoaDon";
            this.txtMaHoaDon.ReadOnly = true;
            this.txtMaHoaDon.Size = new System.Drawing.Size(55, 23);
            this.txtMaHoaDon.TabIndex = 8;
            // 
            // lblPhongKhach
            // 
            this.lblPhongKhach.AutoSize = true;
            this.lblPhongKhach.Location = new System.Drawing.Point(145, 51);
            this.lblPhongKhach.Name = "lblPhongKhach";
            this.lblPhongKhach.Size = new System.Drawing.Size(82, 15);
            this.lblPhongKhach.TabIndex = 9;
            this.lblPhongKhach.Text = "Phòng/Khách:";
            // 
            // txtPhongKhach
            // 
            this.txtPhongKhach.BackColor = System.Drawing.Color.WhiteSmoke;
            this.txtPhongKhach.Location = new System.Drawing.Point(232, 48);
            this.txtPhongKhach.Name = "txtPhongKhach";
            this.txtPhongKhach.ReadOnly = true;
            this.txtPhongKhach.Size = new System.Drawing.Size(185, 23);
            this.txtPhongKhach.TabIndex = 10;
            // 
            // lblSoTien
            // 
            this.lblSoTien.AutoSize = true;
            this.lblSoTien.Location = new System.Drawing.Point(428, 51);
            this.lblSoTien.Name = "lblSoTien";
            this.lblSoTien.Size = new System.Drawing.Size(48, 15);
            this.lblSoTien.TabIndex = 11;
            this.lblSoTien.Text = "Số tiền:";
            // 
            // txtSoTien
            // 
            this.txtSoTien.BackColor = System.Drawing.Color.WhiteSmoke;
            this.txtSoTien.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.txtSoTien.Location = new System.Drawing.Point(482, 48);
            this.txtSoTien.Name = "txtSoTien";
            this.txtSoTien.ReadOnly = true;
            this.txtSoTien.Size = new System.Drawing.Size(100, 23);
            this.txtSoTien.TabIndex = 12;
            // 
            // lblHinhThuc
            // 
            this.lblHinhThuc.AutoSize = true;
            this.lblHinhThuc.Location = new System.Drawing.Point(592, 51);
            this.lblHinhThuc.Name = "lblHinhThuc";
            this.lblHinhThuc.Size = new System.Drawing.Size(62, 15);
            this.lblHinhThuc.TabIndex = 13;
            this.lblHinhThuc.Text = "Hình thức:";
            // 
            // cboHinhThuc
            // 
            this.cboHinhThuc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboHinhThuc.Items.AddRange(new object[] { "Tiền mặt", "Chuyển khoản" });
            this.cboHinhThuc.Location = new System.Drawing.Point(660, 48);
            this.cboHinhThuc.Name = "cboHinhThuc";
            this.cboHinhThuc.Size = new System.Drawing.Size(115, 23);
            this.cboHinhThuc.TabIndex = 14;
            // 
            // btnThanhToan
            // 
            this.btnThanhToan.BackColor = System.Drawing.Color.LightGreen;
            this.btnThanhToan.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnThanhToan.Location = new System.Drawing.Point(785, 45);
            this.btnThanhToan.Name = "btnThanhToan";
            this.btnThanhToan.Size = new System.Drawing.Size(118, 30);
            this.btnThanhToan.TabIndex = 15;
            this.btnThanhToan.Text = "Xác nhận Thu tiền";
            this.btnThanhToan.UseVisualStyleBackColor = false;
            // 
            // lblGhiChu
            // 
            this.lblGhiChu.AutoSize = true;
            this.lblGhiChu.Location = new System.Drawing.Point(15, 87);
            this.lblGhiChu.Name = "lblGhiChu";
            this.lblGhiChu.Size = new System.Drawing.Size(50, 15);
            this.lblGhiChu.TabIndex = 16;
            this.lblGhiChu.Text = "Ghi chú:";
            // 
            // txtGhiChu
            // 
            this.txtGhiChu.Location = new System.Drawing.Point(80, 84);
            this.txtGhiChu.Name = "txtGhiChu";
            this.txtGhiChu.Size = new System.Drawing.Size(337, 23);
            this.txtGhiChu.TabIndex = 17;
            // 
            // btnLamMoi
            // 
            this.btnLamMoi.Location = new System.Drawing.Point(428, 82);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Size = new System.Drawing.Size(90, 28);
            this.btnLamMoi.TabIndex = 18;
            this.btnLamMoi.Text = "Làm mới";
            // 
            // btnHuyThanhToan
            // 
            this.btnHuyThanhToan.BackColor = System.Drawing.Color.MistyRose;
            this.btnHuyThanhToan.Location = new System.Drawing.Point(528, 82);
            this.btnHuyThanhToan.Name = "btnHuyThanhToan";
            this.btnHuyThanhToan.Size = new System.Drawing.Size(175, 28);
            this.btnHuyThanhToan.TabIndex = 19;
            this.btnHuyThanhToan.Text = "Hoàn tác giao dịch đã chọn";
            this.btnHuyThanhToan.UseVisualStyleBackColor = false;
            // 
            // lblCongNoList
            // 
            this.lblCongNoList.AutoSize = true;
            this.lblCongNoList.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblCongNoList.ForeColor = System.Drawing.Color.DarkRed;
            this.lblCongNoList.Location = new System.Drawing.Point(15, 120);
            this.lblCongNoList.Name = "lblCongNoList";
            this.lblCongNoList.Size = new System.Drawing.Size(222, 15);
            this.lblCongNoList.TabIndex = 20;
            this.lblCongNoList.Text = "Danh sách hóa đơn CHƯA thanh toán:";
            // 
            // dgvCongNo
            // 
            this.dgvCongNo.AllowUserToAddRows = false;
            this.dgvCongNo.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvCongNo.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCongNo.Location = new System.Drawing.Point(15, 142);
            this.dgvCongNo.Name = "dgvCongNo";
            this.dgvCongNo.ReadOnly = true;
            this.dgvCongNo.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCongNo.Size = new System.Drawing.Size(888, 150);
            this.dgvCongNo.TabIndex = 21;
            // 
            // lblLichSuList
            // 
            this.lblLichSuList.AutoSize = true;
            this.lblLichSuList.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblLichSuList.ForeColor = System.Drawing.Color.DarkGreen;
            this.lblLichSuList.Location = new System.Drawing.Point(15, 300);
            this.lblLichSuList.Name = "lblLichSuList";
            this.lblLichSuList.Size = new System.Drawing.Size(147, 15);
            this.lblLichSuList.TabIndex = 22;
            this.lblLichSuList.Text = "Lịch sử ĐÃ thanh toán:";
            // 
            // dgvLichSu
            // 
            this.dgvLichSu.AllowUserToAddRows = false;
            this.dgvLichSu.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvLichSu.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvLichSu.Location = new System.Drawing.Point(15, 322);
            this.dgvLichSu.Name = "dgvLichSu";
            this.dgvLichSu.ReadOnly = true;
            this.dgvLichSu.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvLichSu.Size = new System.Drawing.Size(888, 142);
            this.dgvLichSu.TabIndex = 23;
            // 
            // tabThongKe
            // 
            this.tabThongKe.BackColor = System.Drawing.SystemColors.Control;
            this.tabThongKe.Controls.Add(this.dgvThongKe);
            this.tabThongKe.Controls.Add(this.lblBangTK);
            this.tabThongKe.Controls.Add(this.grpTongQuan);
            this.tabThongKe.Controls.Add(this.btnXemTK);
            this.tabThongKe.Controls.Add(this.numNamTK);
            this.tabThongKe.Controls.Add(this.lblNamTK);
            this.tabThongKe.Location = new System.Drawing.Point(4, 24);
            this.tabThongKe.Name = "tabThongKe";
            this.tabThongKe.Padding = new System.Windows.Forms.Padding(3);
            this.tabThongKe.Size = new System.Drawing.Size(916, 477);
            this.tabThongKe.TabIndex = 1;
            this.tabThongKe.Text = "2. Thống kê Doanh thu && Phòng";
            // 
            // lblNamTK
            // 
            this.lblNamTK.AutoSize = true;
            this.lblNamTK.Location = new System.Drawing.Point(15, 18);
            this.lblNamTK.Name = "lblNamTK";
            this.lblNamTK.Size = new System.Drawing.Size(37, 15);
            this.lblNamTK.TabIndex = 0;
            this.lblNamTK.Text = "Năm:";
            // 
            // numNamTK
            // 
            this.numNamTK.Location = new System.Drawing.Point(60, 15);
            this.numNamTK.Maximum = new decimal(new int[] { 2050, 0, 0, 0 });
            this.numNamTK.Minimum = new decimal(new int[] { 2020, 0, 0, 0 });
            this.numNamTK.Name = "numNamTK";
            this.numNamTK.Size = new System.Drawing.Size(75, 23);
            this.numNamTK.TabIndex = 1;
            this.numNamTK.Value = new decimal(new int[] { 2026, 0, 0, 0 });
            // 
            // btnXemTK
            // 
            this.btnXemTK.BackColor = System.Drawing.Color.LightSkyBlue;
            this.btnXemTK.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnXemTK.Location = new System.Drawing.Point(148, 12);
            this.btnXemTK.Name = "btnXemTK";
            this.btnXemTK.Size = new System.Drawing.Size(120, 28);
            this.btnXemTK.TabIndex = 2;
            this.btnXemTK.Text = "Xem thống kê";
            this.btnXemTK.UseVisualStyleBackColor = false;
            // 
            // grpTongQuan
            // 
            this.grpTongQuan.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.grpTongQuan.Controls.Add(this.lblCongNoTK);
            this.grpTongQuan.Controls.Add(this.lblDoanhThuTK);
            this.grpTongQuan.Controls.Add(this.lblHopDongTK);
            this.grpTongQuan.Controls.Add(this.lblPhongTK);
            this.grpTongQuan.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.grpTongQuan.Location = new System.Drawing.Point(15, 50);
            this.grpTongQuan.Name = "grpTongQuan";
            this.grpTongQuan.Size = new System.Drawing.Size(888, 105);
            this.grpTongQuan.TabIndex = 3;
            this.grpTongQuan.TabStop = false;
            this.grpTongQuan.Text = "Tổng quan hệ thống";
            // 
            // lblPhongTK
            // 
            this.lblPhongTK.AutoSize = true;
            this.lblPhongTK.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblPhongTK.Location = new System.Drawing.Point(20, 30);
            this.lblPhongTK.Name = "lblPhongTK";
            this.lblPhongTK.Size = new System.Drawing.Size(340, 19);
            this.lblPhongTK.TabIndex = 0;
            this.lblPhongTK.Text = "Tình trạng phòng: Tổng 0 | Đang thuê: 0 | Trống: 0 | Bảo trì: 0";
            // 
            // lblHopDongTK
            // 
            this.lblHopDongTK.AutoSize = true;
            this.lblHopDongTK.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblHopDongTK.Location = new System.Drawing.Point(20, 64);
            this.lblHopDongTK.Name = "lblHopDongTK";
            this.lblHopDongTK.Size = new System.Drawing.Size(218, 19);
            this.lblHopDongTK.TabIndex = 1;
            this.lblHopDongTK.Text = "Hợp đồng đang hiệu lực: 0 hợp đồng";
            // 
            // lblDoanhThuTK
            // 
            this.lblDoanhThuTK.AutoSize = true;
            this.lblDoanhThuTK.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblDoanhThuTK.ForeColor = System.Drawing.Color.DarkGreen;
            this.lblDoanhThuTK.Location = new System.Drawing.Point(480, 30);
            this.lblDoanhThuTK.Name = "lblDoanhThuTK";
            this.lblDoanhThuTK.Size = new System.Drawing.Size(230, 19);
            this.lblDoanhThuTK.TabIndex = 2;
            this.lblDoanhThuTK.Text = "Doanh thu đã thu năm: 0 VNĐ";
            // 
            // lblCongNoTK
            // 
            this.lblCongNoTK.AutoSize = true;
            this.lblCongNoTK.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblCongNoTK.ForeColor = System.Drawing.Color.Red;
            this.lblCongNoTK.Location = new System.Drawing.Point(480, 64);
            this.lblCongNoTK.Name = "lblCongNoTK";
            this.lblCongNoTK.Size = new System.Drawing.Size(215, 19);
            this.lblCongNoTK.TabIndex = 3;
            this.lblCongNoTK.Text = "Tổng công nợ chưa thu: 0 VNĐ";
            // 
            // lblBangTK
            // 
            this.lblBangTK.AutoSize = true;
            this.lblBangTK.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblBangTK.Location = new System.Drawing.Point(15, 168);
            this.lblBangTK.Name = "lblBangTK";
            this.lblBangTK.Size = new System.Drawing.Size(277, 17);
            this.lblBangTK.TabIndex = 4;
            this.lblBangTK.Text = "Chi tiết doanh thu theo từng tháng trong năm:";
            // 
            // dgvThongKe
            // 
            this.dgvThongKe.AllowUserToAddRows = false;
            this.dgvThongKe.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvThongKe.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvThongKe.Location = new System.Drawing.Point(15, 192);
            this.dgvThongKe.Name = "dgvThongKe";
            this.dgvThongKe.ReadOnly = true;
            this.dgvThongKe.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvThongKe.Size = new System.Drawing.Size(888, 270);
            this.dgvThongKe.TabIndex = 5;
            // 
            // frmThanhToanThongKe
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(964, 571);
            this.Controls.Add(this.tabControl);
            this.Controls.Add(this.lblTitle);
            this.Name = "frmThanhToanThongKe";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Thanh Toán, Công Nợ & Thống Kê";
            this.tabControl.ResumeLayout(false);
            this.tabThanhToan.ResumeLayout(false);
            this.tabThanhToan.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLichSu)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCongNo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numNam)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numThang)).EndInit();
            this.tabThongKe.ResumeLayout(false);
            this.tabThongKe.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvThongKe)).EndInit();
            this.grpTongQuan.ResumeLayout(false);
            this.grpTongQuan.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numNamTK)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.TabPage tabThanhToan;
        private System.Windows.Forms.TabPage tabThongKe;
        private System.Windows.Forms.CheckBox chkLocKy;
        private System.Windows.Forms.NumericUpDown numThang;
        private System.Windows.Forms.NumericUpDown numNam;
        private System.Windows.Forms.TextBox txtTimKiem;
        private System.Windows.Forms.Button btnTim;
        private System.Windows.Forms.Label lblTongNoTitle;
        private System.Windows.Forms.Label lblTongNoValue;
        private System.Windows.Forms.Label lblMaHD;
        private System.Windows.Forms.TextBox txtMaHoaDon;
        private System.Windows.Forms.Label lblPhongKhach;
        private System.Windows.Forms.TextBox txtPhongKhach;
        private System.Windows.Forms.Label lblSoTien;
        private System.Windows.Forms.TextBox txtSoTien;
        private System.Windows.Forms.Label lblHinhThuc;
        private System.Windows.Forms.ComboBox cboHinhThuc;
        private System.Windows.Forms.Button btnThanhToan;
        private System.Windows.Forms.Label lblGhiChu;
        private System.Windows.Forms.TextBox txtGhiChu;
        private System.Windows.Forms.Button btnLamMoi;
        private System.Windows.Forms.Button btnHuyThanhToan;
        private System.Windows.Forms.Label lblCongNoList;
        private System.Windows.Forms.DataGridView dgvCongNo;
        private System.Windows.Forms.Label lblLichSuList;
        private System.Windows.Forms.DataGridView dgvLichSu;
        private System.Windows.Forms.Label lblNamTK;
        private System.Windows.Forms.NumericUpDown numNamTK;
        private System.Windows.Forms.Button btnXemTK;
        private System.Windows.Forms.GroupBox grpTongQuan;
        private System.Windows.Forms.Label lblPhongTK;
        private System.Windows.Forms.Label lblHopDongTK;
        private System.Windows.Forms.Label lblDoanhThuTK;
        private System.Windows.Forms.Label lblCongNoTK;
        private System.Windows.Forms.Label lblBangTK;
        private System.Windows.Forms.DataGridView dgvThongKe;
    }
}