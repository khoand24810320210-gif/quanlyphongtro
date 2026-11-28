using System;
using System.Drawing;
using System.Windows.Forms;
using quanlynhatrothongminh.BLL;
using quanlynhatrothongminh.DTO;

namespace quanlynhatrothongminh.GUI
{
    public partial class frmDienNuocDichVu : Form
    {
        private ChiSoDienNuocBLL csBLL = new ChiSoDienNuocBLL();
        private DichVuBLL dvBLL = new DichVuBLL();

        // Controls Tab 1: Chỉ số điện nước
        private NumericUpDown numThang, numNam;
        private ComboBox cboPhong;
        private TextBox txtMaChiSo, txtDienCu, txtDienMoi, txtNuocCu, txtNuocMoi, txtPhiDVKhac;
        private DataGridView dgvChiSo;
        private Button btnLuuCS, btnSuaCS, btnXoaCS, btnLamMoiCS;

        // Controls Tab 2: Đơn giá dịch vụ
        private TextBox txtMaDV, txtTenDV, txtDonGia, txtDonViTinh;
        private DataGridView dgvDichVu;
        private Button btnThemDV, btnSuaDV, btnXoaDV, btnLamMoiDV;

        public frmDienNuocDichVu()
        {
            InitializeComponent();
            SetupUI();
            LoadPhongDangThue();
            LoadDataChiSo();
            LoadDataDichVu();
        }

        private void SetupUI()
        {
            this.Text = "Quản Lý Điện, Nước & Dịch Vụ";
            this.Size = new Size(980, 610);
            this.StartPosition = FormStartPosition.CenterScreen;

            Label lblTitle = new Label { Text = "QUẢN LÝ ĐIỆN, NƯỚC & DỊCH VỤ", Font = new Font("Segoe UI", 14, FontStyle.Bold), ForeColor = Color.DarkBlue, Location = new Point(20, 12), AutoSize = true };

            TabControl tabControl = new TabControl { Location = new Point(20, 50), Size = new Size(925, 505) };

            // ================= TAB 1: GHI CHỈ SỐ ĐIỆN NƯỚC =================
            TabPage tabChiSo = new TabPage("1. Ghi chỉ số Điện - Nước hàng tháng");

            Label lblThang = new Label { Text = "Tháng:", Location = new Point(15, 20), AutoSize = true };
            numThang = new NumericUpDown { Location = new Point(65, 17), Width = 55, Minimum = 1, Maximum = 12, Value = DateTime.Now.Month };

            Label lblNam = new Label { Text = "Năm:", Location = new Point(135, 20), AutoSize = true };
            numNam = new NumericUpDown { Location = new Point(175, 17), Width = 70, Minimum = 2020, Maximum = 2050, Value = DateTime.Now.Year };

            Label lblPhong = new Label { Text = "Phòng đang thuê:", Location = new Point(265, 20), AutoSize = true };
            cboPhong = new ComboBox { Location = new Point(375, 17), Width = 280, DropDownStyle = ComboBoxStyle.DropDownList };

            Label lblMaCS = new Label { Text = "Mã CS:", Location = new Point(680, 20), AutoSize = true };
            txtMaChiSo = new TextBox { Location = new Point(730, 17), Width = 80, ReadOnly = true, BackColor = Color.WhiteSmoke };

            // Hàng 2 Tab 1
            Label lblDienCu = new Label { Text = "Điện cũ:", Location = new Point(15, 58), AutoSize = true };
            txtDienCu = new TextBox { Location = new Point(75, 55), Width = 85, Text = "0" };

            Label lblDienMoi = new Label { Text = "Điện mới:", Location = new Point(175, 58), AutoSize = true };
            txtDienMoi = new TextBox { Location = new Point(240, 55), Width = 85, Text = "0" };

            Label lblNuocCu = new Label { Text = "Nước cũ:", Location = new Point(345, 58), AutoSize = true };
            txtNuocCu = new TextBox { Location = new Point(405, 55), Width = 85, Text = "0" };

            Label lblNuocMoi = new Label { Text = "Nước mới:", Location = new Point(505, 58), AutoSize = true };
            txtNuocMoi = new TextBox { Location = new Point(575, 55), Width = 85, Text = "0" };

            Label lblPhiDV = new Label { Text = "Phí DV khác (Wifi/Rác):", Location = new Point(675, 58), AutoSize = true };
            txtPhiDVKhac = new TextBox { Location = new Point(810, 55), Width = 95, Text = "130000" };

            // Hàng 3 Tab 1: Nút bấm
            btnLuuCS = new Button { Text = "Lưu chỉ số", Location = new Point(15, 98), Width = 95, Height = 30 };
            btnSuaCS = new Button { Text = "Cập nhật", Location = new Point(120, 98), Width = 95, Height = 30 };
            btnXoaCS = new Button { Text = "Xóa", Location = new Point(225, 98), Width = 80, Height = 30 };
            btnLamMoiCS = new Button { Text = "Làm mới", Location = new Point(315, 98), Width = 85, Height = 30 };

            dgvChiSo = new DataGridView
            {
                Location = new Point(15, 142),
                Size = new Size(890, 320),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                ReadOnly = true,
                AllowUserToAddRows = false
            };

            tabChiSo.Controls.AddRange(new Control[] {
                lblThang, numThang, lblNam, numNam, lblPhong, cboPhong, lblMaCS, txtMaChiSo,
                lblDienCu, txtDienCu, lblDienMoi, txtDienMoi, lblNuocCu, txtNuocCu, lblNuocMoi, txtNuocMoi, lblPhiDV, txtPhiDVKhac,
                btnLuuCS, btnSuaCS, btnXoaCS, btnLamMoiCS, dgvChiSo
            });

            // ================= TAB 2: DANH MỤC & ĐƠN GIÁ DỊCH VỤ =================
            TabPage tabDichVu = new TabPage("2. Bảng đơn giá Dịch vụ");

            Label lblMaDV = new Label { Text = "Mã DV:", Location = new Point(15, 22), AutoSize = true };
            txtMaDV = new TextBox { Location = new Point(70, 19), Width = 70, ReadOnly = true, BackColor = Color.WhiteSmoke };

            Label lblTenDV = new Label { Text = "Tên dịch vụ:", Location = new Point(160, 22), AutoSize = true };
            txtTenDV = new TextBox { Location = new Point(240, 19), Width = 220 };

            Label lblDonGia = new Label { Text = "Đơn giá:", Location = new Point(480, 22), AutoSize = true };
            txtDonGia = new TextBox { Location = new Point(540, 19), Width = 130 };

            Label lblDVT = new Label { Text = "Đơn vị tính:", Location = new Point(690, 22), AutoSize = true };
            txtDonViTinh = new TextBox { Location = new Point(765, 19), Width = 135 };

            btnThemDV = new Button { Text = "Thêm DV", Location = new Point(15, 62), Width = 90, Height = 30 };
            btnSuaDV = new Button { Text = "Sửa DV", Location = new Point(115, 62), Width = 90, Height = 30 };
            btnXoaDV = new Button { Text = "Xóa DV", Location = new Point(215, 62), Width = 90, Height = 30 };
            btnLamMoiDV = new Button { Text = "Làm mới", Location = new Point(315, 62), Width = 90, Height = 30 };

            dgvDichVu = new DataGridView
            {
                Location = new Point(15, 105),
                Size = new Size(890, 355),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                ReadOnly = true,
                AllowUserToAddRows = false
            };

            tabDichVu.Controls.AddRange(new Control[] {
                lblMaDV, txtMaDV, lblTenDV, txtTenDV, lblDonGia, txtDonGia, lblDVT, txtDonViTinh,
                btnThemDV, btnSuaDV, btnXoaDV, btnLamMoiDV, dgvDichVu
            });

            tabControl.TabPages.Add(tabChiSo);
            tabControl.TabPages.Add(tabDichVu);
            this.Controls.AddRange(new Control[] { lblTitle, tabControl });

            // Sự kiện Tab 1
            numThang.ValueChanged += (s, e) => { LoadDataChiSo(); TuDongDienChiSoCu(); };
            numNam.ValueChanged += (s, e) => { LoadDataChiSo(); TuDongDienChiSoCu(); };
            cboPhong.SelectedIndexChanged += (s, e) => TuDongDienChiSoCu();
            btnLuuCS.Click += BtnLuuCS_Click;
            btnSuaCS.Click += BtnSuaCS_Click;
            btnXoaCS.Click += BtnXoaCS_Click;
            btnLamMoiCS.Click += (s, e) => { ClearCS(); LoadPhongDangThue(); LoadDataChiSo(); };
            dgvChiSo.CellClick += DgvChiSo_CellClick;

            // Sự kiện Tab 2
            btnThemDV.Click += BtnThemDV_Click;
            btnSuaDV.Click += BtnSuaDV_Click;
            btnXoaDV.Click += BtnXoaDV_Click;
            btnLamMoiDV.Click += (s, e) => { ClearDV(); LoadDataDichVu(); };
            dgvDichVu.CellClick += DgvDichVu_CellClick;
        }

        // --- XỬ LÝ TAB 1 ---
        private void LoadPhongDangThue()
        {
            cboPhong.DataSource = csBLL.GetPhongDangThue();
            cboPhong.DisplayMember = "HienThiPhong";
            cboPhong.ValueMember = "MaPhong";
            TuDongDienChiSoCu();
        }

        private void TuDongDienChiSoCu()
        {
            if (cboPhong.SelectedValue != null && int.TryParse(cboPhong.SelectedValue.ToString(), out int maPhong))
            {
                var (dienCu, nuocCu) = csBLL.GetChiSoThangTruoc(maPhong, (int)numThang.Value, (int)numNam.Value);
                txtDienCu.Text = dienCu.ToString();
                txtNuocCu.Text = nuocCu.ToString();
            }
        }

        private void LoadDataChiSo()
        {
            dgvChiSo.DataSource = csBLL.GetByThangNam((int)numThang.Value, (int)numNam.Value);
            if (dgvChiSo.Columns["MaPhong"] != null) dgvChiSo.Columns["MaPhong"].Visible = false;
        }

        private void ClearCS()
        {
            txtMaChiSo.Clear();
            txtDienMoi.Text = "0";
            txtNuocMoi.Text = "0";
            txtPhiDVKhac.Text = "130000";
            TuDongDienChiSoCu();
        }

        private void DgvChiSo_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvChiSo.Rows[e.RowIndex];
                txtMaChiSo.Text = row.Cells["MaChiSo"].Value.ToString();
                cboPhong.SelectedValue = Convert.ToInt32(row.Cells["MaPhong"].Value);
                txtDienCu.Text = row.Cells["DienCu"].Value.ToString();
                txtDienMoi.Text = row.Cells["DienMoi"].Value.ToString();
                txtNuocCu.Text = row.Cells["NuocCu"].Value.ToString();
                txtNuocMoi.Text = row.Cells["NuocMoi"].Value.ToString();
                txtPhiDVKhac.Text = row.Cells["PhiDichVuKhac"].Value.ToString();
            }
        }

        private void BtnLuuCS_Click(object sender, EventArgs e)
        {
            if (cboPhong.SelectedValue == null) { MessageBox.Show("Chưa có phòng nào đang thuê!"); return; }
            if (!int.TryParse(txtDienCu.Text, out int dCu) || !int.TryParse(txtDienMoi.Text, out int dMoi) ||
                !int.TryParse(txtNuocCu.Text, out int nCu) || !int.TryParse(txtNuocMoi.Text, out int nMoi) ||
                !decimal.TryParse(txtPhiDVKhac.Text, out decimal phiDV))
            {
                MessageBox.Show("Các chỉ số điện, nước và phí dịch vụ phải là số!"); return;
            }

            ChiSoDienNuocDTO cs = new ChiSoDienNuocDTO
            {
                MaPhong = Convert.ToInt32(cboPhong.SelectedValue),
                Thang = (int)numThang.Value,
                Nam = (int)numNam.Value,
                DienCu = dCu,
                DienMoi = dMoi,
                NuocCu = nCu,
                NuocMoi = nMoi,
                PhiDichVuKhac = phiDV
            };

            string res = csBLL.Insert(cs);
            if (res == "OK") { MessageBox.Show("Lưu chỉ số điện nước thành công!"); ClearCS(); LoadDataChiSo(); }
            else MessageBox.Show(res, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void BtnSuaCS_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtMaChiSo.Text, out int maCS)) { MessageBox.Show("Chọn một dòng chỉ số để sửa!"); return; }
            if (!int.TryParse(txtDienCu.Text, out int dCu) || !int.TryParse(txtDienMoi.Text, out int dMoi) ||
                !int.TryParse(txtNuocCu.Text, out int nCu) || !int.TryParse(txtNuocMoi.Text, out int nMoi) ||
                !decimal.TryParse(txtPhiDVKhac.Text, out decimal phiDV))
            {
                MessageBox.Show("Các chỉ số điện, nước và phí dịch vụ phải là số!"); return;
            }

            ChiSoDienNuocDTO cs = new ChiSoDienNuocDTO
            {
                MaChiSo = maCS,
                DienCu = dCu,
                DienMoi = dMoi,
                NuocCu = nCu,
                NuocMoi = nMoi,
                PhiDichVuKhac = phiDV
            };

            string res = csBLL.Update(cs);
            if (res == "OK") { MessageBox.Show("Cập nhật chỉ số thành công!"); ClearCS(); LoadDataChiSo(); }
            else MessageBox.Show(res, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void BtnXoaCS_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtMaChiSo.Text, out int maCS)) { MessageBox.Show("Chọn một dòng chỉ số để xóa!"); return; }
            if (MessageBox.Show("Xác nhận xóa bản ghi chỉ số này?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                string res = csBLL.Delete(maCS);
                if (res == "OK") { MessageBox.Show("Đã xóa!"); ClearCS(); LoadDataChiSo(); }
                else MessageBox.Show(res);
            }
        }

        // --- XỬ LÝ TAB 2 ---
        private void LoadDataDichVu() => dgvDichVu.DataSource = dvBLL.GetAll();

        private void ClearDV()
        {
            txtMaDV.Clear();
            txtTenDV.Clear();
            txtDonGia.Clear();
            txtDonViTinh.Clear();
        }

        private void DgvDichVu_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvDichVu.Rows[e.RowIndex];
                txtMaDV.Text = row.Cells["MaDichVu"].Value.ToString();
                txtTenDV.Text = row.Cells["TenDichVu"].Value.ToString();
                txtDonGia.Text = row.Cells["DonGia"].Value.ToString();
                txtDonViTinh.Text = row.Cells["DonViTinh"].Value.ToString();
            }
        }

        private void BtnThemDV_Click(object sender, EventArgs e)
        {
            if (!decimal.TryParse(txtDonGia.Text, out decimal gia)) { MessageBox.Show("Đơn giá phải là số!"); return; }
            DichVuDTO dv = new DichVuDTO { TenDichVu = txtTenDV.Text.Trim(), DonGia = gia, DonViTinh = txtDonViTinh.Text.Trim() };
            string res = dvBLL.Insert(dv);
            if (res == "OK") { MessageBox.Show("Thêm dịch vụ thành công!"); ClearDV(); LoadDataDichVu(); }
            else MessageBox.Show(res);
        }

        private void BtnSuaDV_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtMaDV.Text, out int ma)) { MessageBox.Show("Chọn dịch vụ cần sửa!"); return; }
            if (!decimal.TryParse(txtDonGia.Text, out decimal gia)) { MessageBox.Show("Đơn giá phải là số!"); return; }
            DichVuDTO dv = new DichVuDTO { MaDichVu = ma, TenDichVu = txtTenDV.Text.Trim(), DonGia = gia, DonViTinh = txtDonViTinh.Text.Trim() };
            string res = dvBLL.Update(dv);
            if (res == "OK") { MessageBox.Show("Cập nhật dịch vụ thành công!"); ClearDV(); LoadDataDichVu(); }
            else MessageBox.Show(res);
        }

        private void BtnXoaDV_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtMaDV.Text, out int ma)) { MessageBox.Show("Chọn dịch vụ cần xóa!"); return; }
            if (MessageBox.Show("Xóa dịch vụ này?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                string res = dvBLL.Delete(ma);
                if (res == "OK") { MessageBox.Show("Đã xóa!"); ClearDV(); LoadDataDichVu(); }
                else MessageBox.Show(res);
            }
        }
    }
}