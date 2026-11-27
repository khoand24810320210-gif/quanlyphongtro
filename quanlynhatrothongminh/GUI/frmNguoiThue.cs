using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using quanlynhatrothongminh.BLL;
using quanlynhatrothongminh.DTO;

namespace quanlynhatrothongminh.GUI
{
    public partial class frmNguoiThue : Form
    {
        private NguoiThueBLL ntBLL = new NguoiThueBLL();
        private PhongTroBLL phongBLL = new PhongTroBLL();

        private TextBox txtMaNT, txtHoTen, txtCCCD, txtSDT, txtQueQuan, txtTimKiem;
        private ComboBox cboPhong, cboTrangThai, cboLocTrangThai;
        private DateTimePicker dtpNgayVaoO;
        private DataGridView dgvNguoiThue;
        private Button btnThem, btnSua, btnXoa, btnLamMoi, btnTimKiem;

        public frmNguoiThue()
        {
            InitializeComponent();
            SetupUI();
            LoadComboBoxPhong();
            LoadData();
        }

        private void SetupUI()
        {
            this.Text = "Quản Lý Người Thuê";
            this.Size = new Size(960, 600);
            this.StartPosition = FormStartPosition.CenterScreen;

            Label lblTitle = new Label { Text = "QUẢN LÝ NGƯỜI THUÊ", Font = new Font("Segoe UI", 14, FontStyle.Bold), ForeColor = Color.DarkBlue, Location = new Point(20, 15), AutoSize = true };

            // Hàng 1
            Label lblMa = new Label { Text = "Mã NT:", Location = new Point(20, 60), AutoSize = true };
            txtMaNT = new TextBox { Location = new Point(95, 57), Width = 80, ReadOnly = true, BackColor = Color.WhiteSmoke };

            Label lblHoTen = new Label { Text = "Họ tên:", Location = new Point(200, 60), AutoSize = true };
            txtHoTen = new TextBox { Location = new Point(260, 57), Width = 220 };

            Label lblCCCD = new Label { Text = "CCCD:", Location = new Point(505, 60), AutoSize = true };
            txtCCCD = new TextBox { Location = new Point(560, 57), Width = 140 };

            Label lblSDT = new Label { Text = "SĐT:", Location = new Point(720, 60), AutoSize = true };
            txtSDT = new TextBox { Location = new Point(765, 57), Width = 155 };

            // Hàng 2
            Label lblPhong = new Label { Text = "Phòng trọ:", Location = new Point(20, 98), AutoSize = true };
            cboPhong = new ComboBox { Location = new Point(95, 95), Width = 175, DropDownStyle = ComboBoxStyle.DropDownList };

            Label lblQue = new Label { Text = "Quê quán:", Location = new Point(290, 98), AutoSize = true };
            txtQueQuan = new TextBox { Location = new Point(365, 95), Width = 175 };

            Label lblNgay = new Label { Text = "Ngày vào ở:", Location = new Point(560, 98), AutoSize = true };
            dtpNgayVaoO = new DateTimePicker { Location = new Point(645, 95), Width = 115, Format = DateTimePickerFormat.Short, ShowCheckBox = true, Checked = false };

            Label lblTT = new Label { Text = "Trạng thái:", Location = new Point(775, 98), AutoSize = true };
            cboTrangThai = new ComboBox { Location = new Point(845, 95), Width = 95, DropDownStyle = ComboBoxStyle.DropDownList };
            cboTrangThai.Items.AddRange(new string[] { "DangO", "DaTraPhong" });
            cboTrangThai.SelectedIndex = 0;

            // Hàng 3: Nút bấm + Tìm kiếm/Lọc
            btnThem = new Button { Text = "Thêm", Location = new Point(20, 140), Width = 85, Height = 30 };
            btnSua = new Button { Text = "Sửa", Location = new Point(115, 140), Width = 85, Height = 30 };
            btnXoa = new Button { Text = "Xóa", Location = new Point(210, 140), Width = 85, Height = 30 };
            btnLamMoi = new Button { Text = "Làm mới", Location = new Point(305, 140), Width = 85, Height = 30 };

            Label lblLoc = new Label { Text = "Lọc trạng thái:", Location = new Point(415, 146), AutoSize = true };
            cboLocTrangThai = new ComboBox { Location = new Point(505, 142), Width = 110, DropDownStyle = ComboBoxStyle.DropDownList };
            cboLocTrangThai.Items.AddRange(new string[] { "Tất cả", "DangO", "DaTraPhong" });
            cboLocTrangThai.SelectedIndex = 0;

            txtTimKiem = new TextBox { Location = new Point(625, 143), Width = 205 };
            btnTimKiem = new Button { Text = "Tìm kiếm", Location = new Point(840, 140), Width = 80, Height = 30 };

            // Bảng dữ liệu
            dgvNguoiThue = new DataGridView
            {
                Location = new Point(20, 188),
                Size = new Size(900, 350),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                ReadOnly = true,
                AllowUserToAddRows = false
            };

            btnThem.Click += BtnThem_Click;
            btnSua.Click += BtnSua_Click;
            btnXoa.Click += BtnXoa_Click;
            btnLamMoi.Click += (s, e) => { ClearInputs(); LoadData(); };
            btnTimKiem.Click += (s, e) => { dgvNguoiThue.DataSource = ntBLL.Search(txtTimKiem.Text.Trim(), cboLocTrangThai.Text); };
            cboLocTrangThai.SelectedIndexChanged += (s, e) => { dgvNguoiThue.DataSource = ntBLL.Search(txtTimKiem.Text.Trim(), cboLocTrangThai.Text); };
            dgvNguoiThue.CellClick += DgvNguoiThue_CellClick;

            this.Controls.AddRange(new Control[] {
                lblTitle, lblMa, txtMaNT, lblHoTen, txtHoTen, lblCCCD, txtCCCD, lblSDT, txtSDT,
                lblPhong, cboPhong, lblQue, txtQueQuan, lblNgay, dtpNgayVaoO, lblTT, cboTrangThai,
                btnThem, btnSua, btnXoa, btnLamMoi, lblLoc, cboLocTrangThai, txtTimKiem, btnTimKiem, dgvNguoiThue
            });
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