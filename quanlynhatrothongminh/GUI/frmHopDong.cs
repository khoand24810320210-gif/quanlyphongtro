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
        private ComboBox cboPhong, cboNguoiThue, cboTrangThai, cboLocTrangThai;
        private DateTimePicker dtpNgayBatDau, dtpNgayKetThuc;
        private DataGridView dgvHopDong;
        private Button btnThem, btnSua, btnThanhLy, btnXoa, btnLamMoi, btnTimKiem;

        private int selectedMaPhong = 0;
        private int selectedMaNguoiThue = 0;

        public frmHopDong()
        {
            InitializeComponent();
            SetupUI();
            LoadComboBoxes();
            LoadData();
        }

        private void SetupUI()
        {
            this.Text = "Quản Lý Hợp Đồng Thuê Phòng";
            this.Size = new Size(980, 600);
            this.StartPosition = FormStartPosition.CenterScreen;

            Label lblTitle = new Label { Text = "QUẢN LÝ HỢP ĐỒNG THUÊ PHÒNG", Font = new Font("Segoe UI", 14, FontStyle.Bold), ForeColor = Color.DarkBlue, Location = new Point(20, 15), AutoSize = true };

            // Hàng 1
            Label lblMa = new Label { Text = "Mã HĐ:", Location = new Point(20, 60), AutoSize = true };
            txtMaHD = new TextBox { Location = new Point(105, 57), Width = 100, ReadOnly = true, BackColor = Color.WhiteSmoke };

            Label lblPhong = new Label { Text = "Phòng trống:", Location = new Point(225, 60), AutoSize = true };
            cboPhong = new ComboBox { Location = new Point(310, 57), Width = 260, DropDownStyle = ComboBoxStyle.DropDownList };
            cboPhong.SelectedIndexChanged += CboPhong_SelectedIndexChanged;

            Label lblKhach = new Label { Text = "Người thuê:", Location = new Point(590, 60), AutoSize = true };
            cboNguoiThue = new ComboBox { Location = new Point(675, 57), Width = 265, DropDownStyle = ComboBoxStyle.DropDownList };

            // Hàng 2
            Label lblNgayBD = new Label { Text = "Ngày bắt đầu:", Location = new Point(20, 98), AutoSize = true };
            dtpNgayBatDau = new DateTimePicker { Location = new Point(105, 95), Width = 130, Format = DateTimePickerFormat.Short };

            Label lblNgayKT = new Label { Text = "Ngày kết thúc:", Location = new Point(250, 98), AutoSize = true };
            dtpNgayKetThuc = new DateTimePicker { Location = new Point(340, 95), Width = 130, Format = DateTimePickerFormat.Short, Value = DateTime.Now.AddMonths(6) };

            Label lblCoc = new Label { Text = "Tiền cọc:", Location = new Point(485, 98), AutoSize = true };
            txtTienCoc = new TextBox { Location = new Point(545, 95), Width = 120, Text = "3500000" };

            Label lblGia = new Label { Text = "Giá thuê:", Location = new Point(680, 98), AutoSize = true };
            txtGiaThue = new TextBox { Location = new Point(740, 95), Width = 110, Text = "3500000" };

            cboTrangThai = new ComboBox { Location = new Point(860, 95), Width = 80, DropDownStyle = ComboBoxStyle.DropDownList, Enabled = false };
            cboTrangThai.Items.AddRange(new string[] { "DangHieuLuc", "DaThanhLy" });
            cboTrangThai.SelectedIndex = 0;

            // Hàng 3: Nút bấm + Tìm kiếm
            btnThem = new Button { Text = "Lập HĐ", Location = new Point(20, 140), Width = 85, Height = 30 };
            btnSua = new Button { Text = "Gia hạn/Sửa", Location = new Point(112, 140), Width = 95, Height = 30 };
            btnThanhLy = new Button { Text = "Thanh lý HĐ", Location = new Point(214, 140), Width = 95, Height = 30, BackColor = Color.MistyRose };
            btnXoa = new Button { Text = "Xóa", Location = new Point(316, 140), Width = 70, Height = 30 };
            btnLamMoi = new Button { Text = "Làm mới", Location = new Point(393, 140), Width = 80, Height = 30 };

            Label lblLoc = new Label { Text = "Trạng thái:", Location = new Point(490, 146), AutoSize = true };
            cboLocTrangThai = new ComboBox { Location = new Point(558, 142), Width = 115, DropDownStyle = ComboBoxStyle.DropDownList };
            cboLocTrangThai.Items.AddRange(new string[] { "Tất cả", "DangHieuLuc", "DaThanhLy" });
            cboLocTrangThai.SelectedIndex = 0;

            txtTimKiem = new TextBox { Location = new Point(682, 143), Width = 175 };
            btnTimKiem = new Button { Text = "Tìm kiếm", Location = new Point(865, 140), Width = 75, Height = 30 };

            // Bảng dữ liệu
            dgvHopDong = new DataGridView
            {
                Location = new Point(20, 188),
                Size = new Size(920, 350),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                ReadOnly = true,
                AllowUserToAddRows = false
            };

            btnThem.Click += BtnThem_Click;
            btnSua.Click += BtnSua_Click;
            btnThanhLy.Click += BtnThanhLy_Click;
            btnXoa.Click += BtnXoa_Click;
            btnLamMoi.Click += (s, e) => { ClearInputs(); LoadComboBoxes(); LoadData(); };
            btnTimKiem.Click += (s, e) => { dgvHopDong.DataSource = hdBLL.Search(txtTimKiem.Text.Trim(), cboLocTrangThai.Text); };
            cboLocTrangThai.SelectedIndexChanged += (s, e) => { dgvHopDong.DataSource = hdBLL.Search(txtTimKiem.Text.Trim(), cboLocTrangThai.Text); };
            dgvHopDong.CellClick += DgvHopDong_CellClick;

            this.Controls.AddRange(new Control[] {
                lblTitle, lblMa, txtMaHD, lblPhong, cboPhong, lblKhach, cboNguoiThue,
                lblNgayBD, dtpNgayBatDau, lblNgayKT, dtpNgayKetThuc, lblCoc, txtTienCoc, lblGia, txtGiaThue, cboTrangThai,
                btnThem, btnSua, btnThanhLy, btnXoa, btnLamMoi, lblLoc, cboLocTrangThai, txtTimKiem, btnTimKiem, dgvHopDong
            });
        }

        private void LoadComboBoxes()
        {
            DataTable dtPhong = hdBLL.GetPhongTrong();
            cboPhong.DataSource = dtPhong;
            cboPhong.DisplayMember = "HienThiPhong";
            cboPhong.ValueMember = "MaPhong";

            DataTable dtKhach = hdBLL.GetNguoiThueChuaCoPhong();
            cboNguoiThue.DataSource = dtKhach;
            cboNguoiThue.DisplayMember = "HienThiKhach";
            cboNguoiThue.ValueMember = "MaNguoiThue";
        }

        private void CboPhong_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboPhong.SelectedItem is DataRowView drv)
            {
                txtGiaThue.Text = drv["GiaThue"].ToString();
                txtTienCoc.Text = drv["GiaThue"].ToString();
            }
        }

        private void LoadData()
        {
            dgvHopDong.DataSource = hdBLL.GetAll();
            if (dgvHopDong.Columns["MaPhong"] != null) dgvHopDong.Columns["MaPhong"].Visible = false;
            if (dgvHopDong.Columns["MaNguoiThue"] != null) dgvHopDong.Columns["MaNguoiThue"].Visible = false;
        }

        private void ClearInputs()
        {
            txtMaHD.Clear();
            selectedMaPhong = 0;
            selectedMaNguoiThue = 0;
            dtpNgayBatDau.Value = DateTime.Now;
            dtpNgayKetThuc.Value = DateTime.Now.AddMonths(6);
            txtTienCoc.Text = "3500000";
            txtGiaThue.Text = "3500000";
            txtTimKiem.Clear();
            cboTrangThai.SelectedIndex = 0;
            cboPhong.Enabled = true;
            cboNguoiThue.Enabled = true;
        }

        private void DgvHopDong_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvHopDong.Rows[e.RowIndex];
                txtMaHD.Text = row.Cells["MaHopDong"].Value.ToString();
                selectedMaPhong = Convert.ToInt32(row.Cells["MaPhong"].Value);
                selectedMaNguoiThue = Convert.ToInt32(row.Cells["MaNguoiThue"].Value);
                dtpNgayBatDau.Value = Convert.ToDateTime(row.Cells["NgayBatDau"].Value);
                dtpNgayKetThuc.Value = Convert.ToDateTime(row.Cells["NgayKetThuc"].Value);
                txtTienCoc.Text = row.Cells["TienCoc"].Value.ToString();
                txtGiaThue.Text = row.Cells["GiaThueThoaThuan"].Value.ToString();
                cboTrangThai.Text = row.Cells["TrangThai"].Value.ToString();

                // Khóa chọn phòng/khách khi đang xem hợp đồng cũ
                cboPhong.Enabled = false;
                cboNguoiThue.Enabled = false;
            }
        }

        private void BtnThem_Click(object sender, EventArgs e)
        {
            if (cboPhong.SelectedValue == null || cboNguoiThue.SelectedValue == null)
            {
                MessageBox.Show("Cần có phòng trống và người thuê chưa xếp phòng để lập hợp đồng!");
                return;
            }
            if (!decimal.TryParse(txtTienCoc.Text, out decimal coc) || !decimal.TryParse(txtGiaThue.Text, out decimal gia))
            {
                MessageBox.Show("Tiền cọc và giá thuê phải là số hợp lệ!");
                return;
            }

            HopDongDTO hd = new HopDongDTO
            {
                MaPhong = Convert.ToInt32(cboPhong.SelectedValue),
                MaNguoiThue = Convert.ToInt32(cboNguoiThue.SelectedValue),
                NgayBatDau = dtpNgayBatDau.Value,
                NgayKetThuc = dtpNgayKetThuc.Value,
                TienCoc = coc,
                GiaThueThoaThuan = gia
            };

            string res = hdBLL.Insert(hd);
            if (res == "OK")
            {
                MessageBox.Show("Lập hợp đồng thành công! Phòng đã chuyển sang trạng thái 'DangThue'.");
                ClearInputs();
                LoadComboBoxes();
                LoadData();
            }
            else MessageBox.Show(res, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void BtnSua_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtMaHD.Text, out int maHD)) { MessageBox.Show("Vui lòng chọn hợp đồng cần sửa!"); return; }
            if (!decimal.TryParse(txtTienCoc.Text, out decimal coc) || !decimal.TryParse(txtGiaThue.Text, out decimal gia))
            {
                MessageBox.Show("Tiền cọc và giá thuê phải là số hợp lệ!"); return;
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
            if (!int.TryParse(txtMaHD.Text, out int maHD)) { MessageBox.Show("Vui lòng chọn hợp đồng cần thanh lý!"); return; }

            if (MessageBox.Show("Xác nhận thanh lý hợp đồng này và trả phòng về trạng thái 'Trong'?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                string res = hdBLL.ThanhLy(maHD, selectedMaPhong, selectedMaNguoiThue, cboTrangThai.Text);
                if (res == "OK")
                {
                    MessageBox.Show("Đã thanh lý hợp đồng và trả phòng trống!");
                    ClearInputs();
                    LoadComboBoxes();
                    LoadData();
                }
                else MessageBox.Show(res, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnXoa_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtMaHD.Text, out int maHD)) { MessageBox.Show("Chọn một hợp đồng để xóa!"); return; }
            if (MessageBox.Show("Bạn có chắc muốn xóa hợp đồng đã thanh lý này?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                string res = hdBLL.Delete(maHD, cboTrangThai.Text);
                if (res == "OK") { MessageBox.Show("Đã xóa hợp đồng!"); ClearInputs(); LoadData(); }
                else MessageBox.Show(res, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}