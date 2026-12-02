using System;
using System.Windows.Forms;
using quanlynhatrothongminh.BLL;
using quanlynhatrothongminh.DTO;

namespace quanlynhatrothongminh.GUI
{
    public partial class frmKhuTro : Form
    {
        private KhuTroBLL bll = new KhuTroBLL();

        public frmKhuTro()
        {
            InitializeComponent();
            InitEvents();
            LoadData();
        }

        private void InitEvents()
        {
            btnThem.Click += BtnThem_Click;
            btnSua.Click += BtnSua_Click;
            btnXoa.Click += BtnXoa_Click;
            btnLamMoi.Click += (s, e) => { ClearInputs(); LoadData(); };
            btnTimKiem.Click += (s, e) => { dgvKhuTro.DataSource = bll.Search(txtTimKiem.Text.Trim()); };
            dgvKhuTro.CellClick += DgvKhuTro_CellClick;
        }

        private void LoadData()
        {
            dgvKhuTro.DataSource = bll.GetAll();
        }

        private void ClearInputs()
        {
            txtMa.Clear();
            txtTen.Clear();
            txtDiaChi.Clear();
            txtGhiChu.Clear();
            txtTimKiem.Clear();
            numSoTang.Value = 1;
        }

        private void DgvKhuTro_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvKhuTro.Rows[e.RowIndex];
                txtMa.Text = row.Cells["MaKhuTro"].Value.ToString();
                txtTen.Text = row.Cells["TenKhuTro"].Value.ToString();
                txtDiaChi.Text = row.Cells["DiaChi"].Value.ToString();
                numSoTang.Value = Convert.ToDecimal(row.Cells["SoTang"].Value);
                txtGhiChu.Text = row.Cells["GhiChu"].Value?.ToString() ?? "";
            }
        }

        private void BtnThem_Click(object sender, EventArgs e)
        {
            KhuTroDTO kt = new KhuTroDTO
            {
                TenKhuTro = txtTen.Text.Trim(),
                DiaChi = txtDiaChi.Text.Trim(),
                SoTang = (int)numSoTang.Value,
                GhiChu = txtGhiChu.Text.Trim()
            };
            string res = bll.Insert(kt);
            if (res == "OK") { MessageBox.Show("Thêm khu trọ thành công!"); ClearInputs(); LoadData(); }
            else MessageBox.Show(res, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void BtnSua_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtMa.Text, out int ma)) { MessageBox.Show("Chọn một khu trọ để sửa!"); return; }
            KhuTroDTO kt = new KhuTroDTO
            {
                MaKhuTro = ma,
                TenKhuTro = txtTen.Text.Trim(),
                DiaChi = txtDiaChi.Text.Trim(),
                SoTang = (int)numSoTang.Value,
                GhiChu = txtGhiChu.Text.Trim()
            };
            string res = bll.Update(kt);
            if (res == "OK") { MessageBox.Show("Cập nhật thành công!"); ClearInputs(); LoadData(); }
            else MessageBox.Show(res, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void BtnXoa_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtMa.Text, out int ma)) { MessageBox.Show("Chọn một khu trọ để xóa!"); return; }
            if (MessageBox.Show("Bạn có chắc muốn xóa khu trọ này?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                string res = bll.Delete(ma);
                if (res == "OK") { MessageBox.Show("Đã xóa khu trọ!"); ClearInputs(); LoadData(); }
                else MessageBox.Show(res, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}