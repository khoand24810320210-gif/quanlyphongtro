using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using quanlynhatrothongminh.BLL;
using quanlynhatrothongminh.DTO;

namespace quanlynhatrothongminh.GUI
{
    public partial class frmHopDong : Form
    {
        private HopDongBLL hdBLL = new HopDongBLL();

        private TextBox txtMaHD, txtTienCoc, txtGiaThue, txtTimKiem;
        private ComboBox cboPhongTrong, cboNguoiThue, cboTrangThai, cboLocTrangThai;
        private DateTimePicker dtpNgayBatDau, dtpNgayKetThuc;
        private Button btnLapHD, btnSuaHD, btnThanhLy, btnXoa, btnLamMoi, btnTim;
        private DataGridView dgvHopDong;

        private int selectedMaPhong = 0;

        public frmHopDong()
        {
            InitializeComponent();
            SetupUI();
            LoadCombos();
            LoadData();
        }

        private void SetupUI()
        {
            this.Text = "Quản Lý Hợp Đồng Thuê Phòng";
            this.Size = new Size(980, 610);
            this.StartPosition = FormStartPosition.CenterScreen;

            Label lblTitle = new Label { Text = "QUẢN LÝ HỢP ĐỒNG THUÊ PHÒNG", Font = new Font("Segoe UI", 14, FontStyle.Bold), ForeColor = Color.DarkBlue, Location = new Point(20, 15), AutoSize = true };

            // Hàng 1
            Label lblMa = new Label { Text = "Mã HĐ:", Location = new Point(20, 60), AutoSize = true };
            txtMaHD = new TextBox { Location = new Point(80, 57), Width = 80, ReadOnly = true, BackColor = Color.WhiteSmoke };

            Label lblPhong = new Label { Text = "Phòng trống:", Location = new Point(180, 60), AutoSize = true };
            cboPhongTrong = new ComboBox { Location = new Point(265, 57), Width = 240, DropDownStyle = ComboBoxStyle.DropDownList };

            Label lblNT = new Label { Text = "Người thuê:", Location = new Point(525, 60), AutoSize = true };
            cboNguoiThue = new ComboBox { Location = new Point(605, 57), Width = 335, DropDownStyle = ComboBoxStyle.DropDownList };

            // Hàng 2
            Label lblBD = new Label { Text = "Ngày bắt đầu:", Location = new Point(20, 98), AutoSize = true };
            dtpNgayBatDau = new DateTimePicker { Location = new Point(108, 95), Width = 120, Format = DateTimePickerFormat.Short };

            Label lblKT = new Label { Text = "Ngày kết thúc:", Location = new Point(245, 98), AutoSize = true };
            dtpNgayKetThuc = new DateTimePicker { Location = new Point(338, 95), Width = 120, Format = DateTimePickerFormat.Short, Value = DateTime.Now.AddMonths(6) };

            Label lblCoc = new Label { Text = "Tiền cọc:", Location = new Point(475, 98), AutoSize = true };
            txtTienCoc = new TextBox { Location = new Point(535, 95), Width = 115, Text = "0" };

            Label lblGia = new Label { Text = "Giá thuê:", Location = new Point(665, 98), AutoSize = true };
            txtGiaThue = new TextBox { Location = new Point(725, 95), Width = 115, Text = "0" };

            cboTrangThai = new ComboBox { Location = new Point(850, 95), Width = 90, DropDownStyle = ComboBoxStyle.DropDownList, Enabled = false };
            cboTrangThai.Items.AddRange(new string[] { "DangHieuLuc", "DaThanhLy" });
            cboTrangThai.SelectedIndex = 0;

            // Hàng 3: Nút bấm + Tìm kiếm
            btnLapHD = new Button { Text = "Lập HĐ", Location = new Point(20, 140), Width = 80, Height = 30 };
            btnSuaHD = new Button { Text = "Gia hạn/Sửa", Location = new Point(108, 140), Width = 95, Height = 30 };
            btnThanhLy = new Button { Text = "Thanh lý HĐ", Location = new Point(211, 140), Width = 95, Height = 30, BackColor = Color.MistyRose };
            btnXoa = new Button { Text = "Xóa", Location = new Point(314, 140), Width = 65, Height = 30 };
            btnLamMoi = new Button { Text = "Làm mới", Location = new Point(387, 140), Width = 80, Height = 30 };

            Label lblLoc = new Label { Text = "Trạng thái:", Location = new Point(490, 146), AutoSize = true };
            cboLocTrangThai = new ComboBox { Location = new Point(558, 142), Width = 115, DropDownStyle = ComboBoxStyle.DropDownList };
            cboLocTrangThai.Items.AddRange(new string[] { "Tất cả", "DangHieuLuc", "DaThanhLy" });
            cboLocTrangThai.SelectedIndex = 1;

            txtTimKiem = new TextBox { Location = new Point(682, 142), Width = 180 };
            btnTim = new Button { Text = "Tìm kiếm", Location = new Point(870, 140), Width = 70, Height = 30 };

            // DataGridView
            dgvHopDong = new DataGridView
            {
                Location = new Point(20, 185),
                Size = new Size(920, 365),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                ReadOnly = true,
                AllowUserToAddRows = false
            };

            // Sự kiện
            cboPhongTrong.SelectedIndexChanged += CboPhongTrong_SelectedIndexChanged;
            btnLapHD.Click += BtnLapHD_Click;
            btnSuaHD.Click += BtnSuaHD_Click;
            btnThanhLy.Click += BtnThanhLy_Click;
            btnXoa.Click += BtnXoa_Click;
            btnLamMoi.Click += (s, e) => { ClearInputs(); LoadCombos(); LoadData(); };
            btnTim.Click += (s, e) => LoadData();
            cboLocTrangThai.SelectedIndexChanged += (s, e) => LoadData();
            dgvHopDong.CellClick += DgvHopDong_CellClick;

            this.Controls.AddRange(new Control[] {
                lblTitle, lblMa, txtMaHD, lblPhong, cboPhongTrong, lblNT, cboNguoiThue,
                lblBD, dtpNgayBatDau, lblKT, dtpNgayKetThuc, lblCoc, txtTienCoc, lblGia, txtGiaThue, cboTrangThai,
                btnLapHD, btnSuaHD, btnThanhLy, btnXoa, btnLamMoi, lblLoc, cboLocTrangThai, txtTimKiem, btnTim, dgvHopDong
            });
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