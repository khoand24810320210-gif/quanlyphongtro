using System;
using System.Data;
using System.Windows.Forms;
using quanlynhatrothongminh.BLL;
using quanlynhatrothongminh.DTO;

namespace quanlynhatrothongminh.GUI
{
    public partial class frmHopDong : Form
    {
        private System.Windows.Forms.Label lblDangChon;
        private HopDongBLL hdBLL = new HopDongBLL();
        private int selectedMaPhong = 0;

        public frmHopDong()
        {
            InitializeComponent();
            
            lblDangChon = new System.Windows.Forms.Label
            {
                AutoSize = true,
                Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold),
                ForeColor = System.Drawing.Color.DarkGreen,
                Location = new System.Drawing.Point(370, 20),
                Text = ""
            };
            this.Controls.Add(lblDangChon);

            InitDefaultsAndEvents();
            LoadCombos();
            LoadData();
        }

        private void InitDefaultsAndEvents()
        {
            dtpNgayKetThuc.Value = DateTime.Now.AddMonths(6);
            cboTrangThai.SelectedIndex = 0;
            cboLocTrangThai.SelectedIndex = 1;

            cboPhongTrong.SelectedIndexChanged += CboPhongTrong_SelectedIndexChanged;
            btnLapHD.Click += BtnLapHD_Click;
            btnSuaHD.Click += BtnSuaHD_Click;
            btnThanhLy.Click += BtnThanhLy_Click;
            btnXoa.Click += BtnXoa_Click;
            btnLamMoi.Click += (s, e) => { ClearInputs(); LoadCombos(); LoadData(); };
            btnTim.Click += (s, e) => LoadData();
            cboLocTrangThai.SelectedIndexChanged += (s, e) => LoadData();
            dgvHopDong.CellClick += DgvHopDong_CellClick;
        }

        private void LoadCombos()
        {
            cboPhongTrong.DataSource = hdBLL.GetPhongTrong();
            cboPhongTrong.DisplayMember = "HienThiPhong";
            cboPhongTrong.ValueMember = "MaPhong";

            cboNguoiThue.DataSource = hdBLL.GetNguoiThue();
            cboNguoiThue.DisplayMember = "HienThiNguoiThue";
            cboNguoiThue.ValueMember = "MaNguoiThue";
        }

        private void CboPhongTrong_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboPhongTrong.SelectedItem is DataRowView drv)
            {
                txtGiaThue.Text = drv["GiaThue"].ToString();
                txtTienCoc.Text = drv["GiaThue"].ToString();
            }
        }

        private void LoadData()
        {
            dgvHopDong.DataSource = hdBLL.GetAll(cboLocTrangThai.Text, txtTimKiem.Text.Trim());
            if (dgvHopDong.Columns["MaPhong"] != null) dgvHopDong.Columns["MaPhong"].Visible = false;
            if (dgvHopDong.Columns["MaNguoiThue"] != null) dgvHopDong.Columns["MaNguoiThue"].Visible = false;
        }

        private void ClearInputs()
        {
            txtMaHD.Clear();
            txtTimKiem.Clear();
            dtpNgayBatDau.Value = DateTime.Now;
            dtpNgayKetThuc.Value = DateTime.Now.AddMonths(6);
            cboTrangThai.SelectedIndex = 0;
            selectedMaPhong = 0;
            lblDangChon.Text = "";
        }

        private void DgvHopDong_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvHopDong.Rows[e.RowIndex];
                txtMaHD.Text = row.Cells["MaHopDong"].Value.ToString();
                selectedMaPhong = Convert.ToInt32(row.Cells["MaPhong"].Value);
                cboNguoiThue.SelectedValue = Convert.ToInt32(row.Cells["MaNguoiThue"].Value);
                dtpNgayBatDau.Value = Convert.ToDateTime(row.Cells["NgayBatDau"].Value);
                dtpNgayKetThuc.Value = Convert.ToDateTime(row.Cells["NgayKetThuc"].Value);
                txtTienCoc.Text = row.Cells["TienCoc"].Value.ToString();
                txtGiaThue.Text = row.Cells["GiaThueThoaThuan"].Value.ToString();
                cboTrangThai.Text = row.Cells["TrangThai"].Value.ToString();
                lblDangChon.Text = $"Đang chọn: HĐ #{txtMaHD.Text} | {row.Cells["TenKhuTro"].Value} - {row.Cells["TenPhong"].Value} ({row.Cells["TrangThai"].Value})";
            }
        }

        private void BtnLapHD_Click(object sender, EventArgs e)
        {
            if (cboPhongTrong.SelectedValue == null || cboNguoiThue.SelectedValue == null)
            {
                MessageBox.Show("Phải có đủ phòng trống và người thuê!");
                return;
            }
            if (!decimal.TryParse(txtTienCoc.Text, out decimal coc) || !decimal.TryParse(txtGiaThue.Text, out decimal gia))
            {
                MessageBox.Show("Tiền cọc và giá thuê phải là số!");
                return;
            }

            HopDongDTO hd = new HopDongDTO
            {
                MaPhong = Convert.ToInt32(cboPhongTrong.SelectedValue),
                MaNguoiThue = Convert.ToInt32(cboNguoiThue.SelectedValue),
                NgayBatDau = dtpNgayBatDau.Value,
                NgayKetThuc = dtpNgayKetThuc.Value,
                TienCoc = coc,
                GiaThueThoaThuan = gia
            };

            string res = hdBLL.Insert(hd);
            if (res == "OK")
            {
                MessageBox.Show("Lập hợp đồng thành công!");
                ClearInputs();
                LoadCombos();
                LoadData();
            }
            else MessageBox.Show(res, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void BtnSuaHD_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtMaHD.Text, out int maHD)) { MessageBox.Show("Chọn hợp đồng cần sửa!"); return; }
            if (!decimal.TryParse(txtTienCoc.Text, out decimal coc) || !decimal.TryParse(txtGiaThue.Text, out decimal gia))
            {
                MessageBox.Show("Tiền cọc và giá thuê phải là số!");
                return;
            }

            HopDongDTO hd = new HopDongDTO
            {
                MaHopDong = maHD,
                NgayBatDau = dtpNgayBatDau.Value,
                NgayKetThuc = dtpNgayKetThuc.Value,
                TienCoc = coc,
                GiaThueThoaThuan = gia
            };

            string res = hdBLL.Update(hd);
            if (res == "OK") { MessageBox.Show("Cập nhật hợp đồng thành công!"); ClearInputs(); LoadData(); }
            else MessageBox.Show(res, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void BtnThanhLy_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtMaHD.Text, out int maHD)) { MessageBox.Show("Chọn hợp đồng cần thanh lý!"); return; }
            if (MessageBox.Show("Xác nhận thanh lý hợp đồng và trả phòng về trạng thái trống?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                string res = hdBLL.ThanhLy(maHD, selectedMaPhong, cboTrangThai.Text);
                if (res == "OK") { MessageBox.Show("Thanh lý thành công!"); ClearInputs(); LoadCombos(); LoadData(); }
                else MessageBox.Show(res, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnXoa_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtMaHD.Text, out int maHD)) { MessageBox.Show("Chọn hợp đồng cần xóa!"); return; }
            if (MessageBox.Show("Xác nhận xóa hợp đồng này?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                string res = hdBLL.Delete(maHD, selectedMaPhong, cboTrangThai.Text);
                if (res == "OK") { MessageBox.Show("Xóa thành công!"); ClearInputs(); LoadCombos(); LoadData(); }
                else MessageBox.Show(res, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}