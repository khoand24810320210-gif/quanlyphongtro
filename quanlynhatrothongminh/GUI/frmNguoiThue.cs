using System;
using System.Data;
using System.Windows.Forms;
using quanlynhatrothongminh.BLL;
using quanlynhatrothongminh.DTO;

namespace quanlynhatrothongminh.GUI
{
    public partial class frmNguoiThue : Form
    {
        private NguoiThueBLL ntBLL = new NguoiThueBLL();
        private PhongTroBLL phongBLL = new PhongTroBLL();

        public frmNguoiThue()
        {
            InitializeComponent();
            InitDefaultsAndEvents();
            LoadComboBoxPhong();
            LoadData();
        }

        private void InitDefaultsAndEvents()
        {
            cboTrangThai.SelectedIndex = 0;
            cboLocTrangThai.SelectedIndex = 0;

            btnThem.Click += BtnThem_Click;
            btnSua.Click += BtnSua_Click;
            btnXoa.Click += BtnXoa_Click;
            btnLamMoi.Click += (s, e) => { ClearInputs(); LoadData(); };
            btnTimKiem.Click += (s, e) => { dgvNguoiThue.DataSource = ntBLL.Search(txtTimKiem.Text.Trim(), cboLocTrangThai.Text); };
            cboLocTrangThai.SelectedIndexChanged += (s, e) => { dgvNguoiThue.DataSource = ntBLL.Search(txtTimKiem.Text.Trim(), cboLocTrangThai.Text); };
            dgvNguoiThue.CellClick += DgvNguoiThue_CellClick;
        }

        private void LoadComboBoxPhong()
        {
            DataTable dtPhong = phongBLL.GetAll();
            DataTable dtCombo = new DataTable();
            dtCombo.Columns.Add("MaPhong", typeof(int));
            dtCombo.Columns.Add("HienThi", typeof(string));

            dtCombo.Rows.Add(0, "-- Chưa xếp phòng --");
            foreach (DataRow r in dtPhong.Rows)
            {
                dtCombo.Rows.Add(r["MaPhong"], r["TenPhong"] + " (" + r["TenKhuTro"] + ")");
            }

            cboPhong.DataSource = dtCombo;
            cboPhong.DisplayMember = "HienThi";
            cboPhong.ValueMember = "MaPhong";
        }

        private void LoadData()
        {
            dgvNguoiThue.DataSource = ntBLL.GetAll();
            if (dgvNguoiThue.Columns["MaPhong"] != null)
                dgvNguoiThue.Columns["MaPhong"].Visible = false;
        }

        private void ClearInputs()
        {
            txtMaNT.Clear();
            txtHoTen.Clear();
            txtCCCD.Clear();
            txtSDT.Clear();
            txtQueQuan.Clear();
            txtTimKiem.Clear();
            cboPhong.SelectedIndex = 0;
            dtpNgayVaoO.Checked = false;
            cboTrangThai.SelectedIndex = 0;
            cboLocTrangThai.SelectedIndex = 0;
        }

        private void DgvNguoiThue_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvNguoiThue.Rows[e.RowIndex];
                txtMaNT.Text = row.Cells["MaNguoiThue"].Value.ToString();
                txtHoTen.Text = row.Cells["HoTen"].Value.ToString();
                txtCCCD.Text = row.Cells["CCCD"].Value.ToString();
                txtSDT.Text = row.Cells["SoDienThoai"].Value.ToString();
                txtQueQuan.Text = row.Cells["QueQuan"].Value?.ToString() ?? "";
                cboTrangThai.Text = row.Cells["TrangThai"].Value.ToString();

                if (row.Cells["MaPhong"].Value == DBNull.Value)
                    cboPhong.SelectedValue = 0;
                else
                    cboPhong.SelectedValue = Convert.ToInt32(row.Cells["MaPhong"].Value);

                if (row.Cells["NgayVaoO"].Value == DBNull.Value)
                    dtpNgayVaoO.Checked = false;
                else
                {
                    dtpNgayVaoO.Checked = true;
                    dtpNgayVaoO.Value = Convert.ToDateTime(row.Cells["NgayVaoO"].Value);
                }
            }
        }

        private void BtnThem_Click(object sender, EventArgs e)
        {
            int maPhongVal = Convert.ToInt32(cboPhong.SelectedValue);
            NguoiThueDTO nt = new NguoiThueDTO
            {
                MaPhong = maPhongVal == 0 ? (int?)null : maPhongVal,
                HoTen = txtHoTen.Text.Trim(),
                CCCD = txtCCCD.Text.Trim(),
                SoDienThoai = txtSDT.Text.Trim(),
                QueQuan = txtQueQuan.Text.Trim(),
                NgayVaoO = dtpNgayVaoO.Checked ? dtpNgayVaoO.Value : (DateTime?)null,
                TrangThai = cboTrangThai.Text
            };
            string res = ntBLL.Insert(nt);
            if (res == "OK") { MessageBox.Show("Thêm người thuê thành công!"); ClearInputs(); LoadData(); }
            else MessageBox.Show(res, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void BtnSua_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtMaNT.Text, out int ma)) { MessageBox.Show("Chọn một người thuê để sửa!"); return; }
            int maPhongVal = Convert.ToInt32(cboPhong.SelectedValue);
            NguoiThueDTO nt = new NguoiThueDTO
            {
                MaNguoiThue = ma,
                MaPhong = maPhongVal == 0 ? (int?)null : maPhongVal,
                HoTen = txtHoTen.Text.Trim(),
                CCCD = txtCCCD.Text.Trim(),
                SoDienThoai = txtSDT.Text.Trim(),
                QueQuan = txtQueQuan.Text.Trim(),
                NgayVaoO = dtpNgayVaoO.Checked ? dtpNgayVaoO.Value : (DateTime?)null,
                TrangThai = cboTrangThai.Text
            };
            string res = ntBLL.Update(nt);
            if (res == "OK") { MessageBox.Show("Cập nhật thông tin thành công!"); ClearInputs(); LoadData(); }
            else MessageBox.Show(res, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void BtnXoa_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtMaNT.Text, out int ma)) { MessageBox.Show("Chọn một người thuê để xóa!"); return; }
            if (MessageBox.Show("Bạn có chắc muốn xóa người thuê này?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                string res = ntBLL.Delete(ma, cboTrangThai.Text);
                if (res == "OK") { MessageBox.Show("Đã xóa người thuê!"); ClearInputs(); LoadData(); }
                else MessageBox.Show(res, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}