using System;
using System.Windows.Forms;
using quanlynhatrothongminh.BLL;
using quanlynhatrothongminh.DTO;

namespace quanlynhatrothongminh.GUI
{
    public partial class frmDienNuocDichVu : Form
    {
        private bool isSelectingGridRow = false;
        private ChiSoDienNuocBLL csBLL = new ChiSoDienNuocBLL();
        private DichVuBLL dvBLL = new DichVuBLL();

        public frmDienNuocDichVu()
        {
            InitializeComponent();
            InitDefaultsAndEvents();
            LoadPhongDangThue();
            LoadDataChiSo();
            LoadDataDichVu();
        }

        private void InitDefaultsAndEvents()
        {
            numThang.Value = DateTime.Now.Month;
            numNam.Value = DateTime.Now.Year;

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
            if (isSelectingGridRow) return;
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
                isSelectingGridRow = true;
                try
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
                finally
                {
                    isSelectingGridRow = false;
                }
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