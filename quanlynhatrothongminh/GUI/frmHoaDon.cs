using System;
using System.Windows.Forms;
using quanlynhatrothongminh.BLL;

namespace quanlynhatrothongminh.GUI
{
    public partial class frmHoaDon : Form
    {
        private HoaDonBLL hdBLL = new HoaDonBLL();
        private string selectedTrangThai = "";

        public frmHoaDon()
        {
            InitializeComponent();
            InitDefaultsAndEvents();
            LoadComboHopDong();
            LoadData();
        }

        private void InitDefaultsAndEvents()
        {
            numThang.Value = DateTime.Now.Month;
            numNam.Value = DateTime.Now.Year;
            cboLocTrangThai.SelectedIndex = 0;

            numThang.ValueChanged += (s, e) => LoadData();
            numNam.ValueChanged += (s, e) => LoadData();
            cboLocTrangThai.SelectedIndexChanged += (s, e) => LoadData();
            btnLapHoaDon.Click += BtnLapHoaDon_Click;
            btnXoaHoaDon.Click += BtnXoaHoaDon_Click;
            btnLamMoi.Click += (s, e) => { ClearInputs(); LoadComboHopDong(); LoadData(); };
            dgvHoaDon.CellClick += DgvHoaDon_CellClick;
        }

        private void LoadComboHopDong()
        {
            cboHopDong.DataSource = hdBLL.GetPhongCoHopDongHieuLuc();
            cboHopDong.DisplayMember = "HienThi";
            cboHopDong.ValueMember = "MaHopDong";
        }

        private void LoadData()
        {
            dgvHoaDon.DataSource = hdBLL.GetByThangNam((int)numThang.Value, (int)numNam.Value, cboLocTrangThai.Text);
        }

        private void ClearInputs()
        {
            txtMaHoaDon.Clear();
            txtTienPhong.Clear();
            txtTienDien.Clear();
            txtTienNuoc.Clear();
            txtTienDichVu.Clear();
            lblTongTienValue.Text = "0 VNĐ";
            selectedTrangThai = "";
        }

        private void DgvHoaDon_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvHoaDon.Rows[e.RowIndex];
                txtMaHoaDon.Text = row.Cells["MaHoaDon"].Value.ToString();
                txtTienPhong.Text = Convert.ToDecimal(row.Cells["TienPhong"].Value).ToString("N0");
                txtTienDien.Text = Convert.ToDecimal(row.Cells["TienDien"].Value).ToString("N0");
                txtTienNuoc.Text = Convert.ToDecimal(row.Cells["TienNuoc"].Value).ToString("N0");
                txtTienDichVu.Text = Convert.ToDecimal(row.Cells["TienDichVu"].Value).ToString("N0");
                lblTongTienValue.Text = Convert.ToDecimal(row.Cells["TongTien"].Value).ToString("N0") + " VNĐ";
                selectedTrangThai = row.Cells["TrangThai"].Value.ToString();
            }
        }

        private void BtnLapHoaDon_Click(object sender, EventArgs e)
        {
            if (cboHopDong.SelectedValue == null)
            {
                MessageBox.Show("Chưa có phòng nào đang có hợp đồng hiệu lực!");
                return;
            }

            int maHD = Convert.ToInt32(cboHopDong.SelectedValue);
            string res = hdBLL.LapHoaDonTuDong(maHD, (int)numThang.Value, (int)numNam.Value);

            if (res == "OK")
            {
                MessageBox.Show("Tính tiền và xuất hóa đơn thành công!");
                LoadData();
            }
            else
            {
                MessageBox.Show(res, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnXoaHoaDon_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtMaHoaDon.Text, out int maHoaDon))
            {
                MessageBox.Show("Vui lòng chọn một hóa đơn để xóa!");
                return;
            }

            if (MessageBox.Show("Xác nhận xóa hóa đơn này?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                string res = hdBLL.Delete(maHoaDon, selectedTrangThai);
                if (res == "OK")
                {
                    MessageBox.Show("Đã xóa hóa đơn!");
                    ClearInputs();
                    LoadData();
                }
                else
                {
                    MessageBox.Show(res, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}