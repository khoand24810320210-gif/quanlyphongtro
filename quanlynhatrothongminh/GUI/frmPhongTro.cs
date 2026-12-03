using System;
using System.Drawing;
using System.Windows.Forms;
using quanlynhatrothongminh.BLL;
using quanlynhatrothongminh.DTO;

namespace quanlynhatrothongminh.GUI
{
    public partial class frmPhongTro : Form
    {
        private PhongTroBLL phongBLL = new PhongTroBLL();
        private KhuTroBLL khuBLL = new KhuTroBLL();

        private TextBox txtMaPhong, txtTenPhong, txtDienTich, txtGiaThue, txtTimKiem;
        private ComboBox cboKhuTro, cboTrangThai, cboLocTrangThai;
        private NumericUpDown numSoNguoi;
        private DataGridView dgvPhongTro;
        private Button btnThem, btnSua, btnXoa, btnLamMoi, btnTimKiem;

        public frmPhongTro()
        {
            InitializeComponent();
            SetupUI();
            LoadComboBoxKhuTro();
            LoadData();
        }

        private void SetupUI()
        {
            this.Text = "Quản Lý Phòng Trọ";
            this.Size = new Size(940, 580);
            this.StartPosition = FormStartPosition.CenterScreen;

            Label lblTitle = new Label { Text = "QUẢN LÝ PHÒNG TRỌ", Font = new Font("Segoe UI", 14, FontStyle.Bold), ForeColor = Color.DarkBlue, Location = new Point(20, 15), AutoSize = true };

            // Hàng 1
            Label lblMa = new Label { Text = "Mã phòng:", Location = new Point(20, 60), AutoSize = true };
            txtMaPhong = new TextBox { Location = new Point(105, 57), Width = 110, ReadOnly = true, BackColor = Color.WhiteSmoke };

            Label lblKhu = new Label { Text = "Khu trọ:", Location = new Point(245, 60), AutoSize = true };
            cboKhuTro = new ComboBox { Location = new Point(315, 57), Width = 280, DropDownStyle = ComboBoxStyle.DropDownList };

            Label lblTenPhong = new Label { Text = "Tên phòng:", Location = new Point(625, 60), AutoSize = true };
            txtTenPhong = new TextBox { Location = new Point(710, 57), Width = 190 };

            // Hàng 2
            Label lblDienTich = new Label { Text = "Diện tích (m²):", Location = new Point(20, 98), AutoSize = true };
            txtDienTich = new TextBox { Location = new Point(105, 95), Width = 110, Text = "25" };

            Label lblGiaThue = new Label { Text = "Giá thuê:", Location = new Point(245, 98), AutoSize = true };
            txtGiaThue = new TextBox { Location = new Point(315, 95), Width = 160, Text = "3500000" };

            Label lblSoNguoi = new Label { Text = "Số người tối đa:", Location = new Point(495, 98), AutoSize = true };
            numSoNguoi = new NumericUpDown { Location = new Point(600, 95), Width = 65, Minimum = 1, Maximum = 10, Value = 2 };

            Label lblTrangThai = new Label { Text = "Trạng thái:", Location = new Point(685, 98), AutoSize = true };
            cboTrangThai = new ComboBox { Location = new Point(760, 95), Width = 140, DropDownStyle = ComboBoxStyle.DropDownList };
            cboTrangThai.Items.AddRange(new string[] { "Trong", "DangThue", "BaoTri" });
            cboTrangThai.SelectedIndex = 0;

            // Hàng 3: Nút bấm + Lọc/Tìm kiếm
            btnThem = new Button { Text = "Thêm", Location = new Point(20, 140), Width = 85, Height = 30 };
            btnSua = new Button { Text = "Sửa", Location = new Point(115, 140), Width = 85, Height = 30 };
            btnXoa = new Button { Text = "Xóa", Location = new Point(210, 140), Width = 85, Height = 30 };
            btnLamMoi = new Button { Text = "Làm mới", Location = new Point(305, 140), Width = 85, Height = 30 };

            Label lblLoc = new Label { Text = "Lọc trạng thái:", Location = new Point(415, 146), AutoSize = true };
            cboLocTrangThai = new ComboBox { Location = new Point(505, 142), Width = 110, DropDownStyle = ComboBoxStyle.DropDownList };
            cboLocTrangThai.Items.AddRange(new string[] { "Tất cả", "Trong", "DangThue", "BaoTri" });
            cboLocTrangThai.SelectedIndex = 0;

            txtTimKiem = new TextBox { Location = new Point(625, 143), Width = 185 };
            btnTimKiem = new Button { Text = "Tìm kiếm", Location = new Point(820, 140), Width = 80, Height = 30 };

            // Bảng dữ liệu
            dgvPhongTro = new DataGridView
            {
                Location = new Point(20, 188),
                Size = new Size(880, 330),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                ReadOnly = true,
                AllowUserToAddRows = false
            };

            btnThem.Click += BtnThem_Click;
            btnSua.Click += BtnSua_Click;
            btnXoa.Click += BtnXoa_Click;
            btnLamMoi.Click += (s, e) => { ClearInputs(); LoadData(); };
            btnTimKiem.Click += (s, e) => { dgvPhongTro.DataSource = phongBLL.Search(txtTimKiem.Text.Trim(), cboLocTrangThai.Text); };
            cboLocTrangThai.SelectedIndexChanged += (s, e) => { dgvPhongTro.DataSource = phongBLL.Search(txtTimKiem.Text.Trim(), cboLocTrangThai.Text); };
            dgvPhongTro.CellClick += DgvPhongTro_CellClick;

            this.Controls.AddRange(new Control[] {
                lblTitle, lblMa, txtMaPhong, lblKhu, cboKhuTro, lblTenPhong, txtTenPhong,
                lblDienTich, txtDienTich, lblGiaThue, txtGiaThue, lblSoNguoi, numSoNguoi, lblTrangThai, cboTrangThai,
                btnThem, btnSua, btnXoa, btnLamMoi, lblLoc, cboLocTrangThai, txtTimKiem, btnTimKiem, dgvPhongTro
            });
        }

        private void LoadComboBoxKhuTro()
        {
            cboKhuTro.DataSource = khuBLL.GetAll();
            cboKhuTro.DisplayMember = "TenKhuTro";
            cboKhuTro.ValueMember = "MaKhuTro";
        }

        private void LoadData()
        {
            dgvPhongTro.DataSource = phongBLL.GetAll();
            if (dgvPhongTro.Columns["MaKhuTro"] != null)
                dgvPhongTro.Columns["MaKhuTro"].Visible = false;
        }

        private void ClearInputs()
        {
            txtMaPhong.Clear();
            txtTenPhong.Clear();
            txtDienTich.Text = "25";
            txtGiaThue.Text = "3500000";
            txtTimKiem.Clear();
            numSoNguoi.Value = 2;
            cboTrangThai.SelectedIndex = 0;
            cboLocTrangThai.SelectedIndex = 0;
        }

        private void DgvPhongTro_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvPhongTro.Rows[e.RowIndex];
                txtMaPhong.Text = row.Cells["MaPhong"].Value.ToString();
                cboKhuTro.SelectedValue = Convert.ToInt32(row.Cells["MaKhuTro"].Value);
                txtTenPhong.Text = row.Cells["TenPhong"].Value.ToString();
                txtDienTich.Text = row.Cells["DienTich"].Value.ToString();
                txtGiaThue.Text = row.Cells["GiaThue"].Value.ToString();
                numSoNguoi.Value = Convert.ToDecimal(row.Cells["SoNguoiToiDa"].Value);
                cboTrangThai.Text = row.Cells["TrangThai"].Value.ToString();
            }
        }

        private void BtnThem_Click(object sender, EventArgs e)
        {
            if (cboKhuTro.SelectedValue == null)
            {
                MessageBox.Show("Chưa có khu trọ nào! Vui lòng thêm Khu trọ trước."); return;
            }
            if (!double.TryParse(txtDienTich.Text, out double dt) || !decimal.TryParse(txtGiaThue.Text, out decimal gia))
            {
                MessageBox.Show("Diện tích và Giá thuê phải là số hợp lệ!"); return;
            }
            PhongTroDTO pt = new PhongTroDTO
            {
                MaKhuTro = Convert.ToInt32(cboKhuTro.SelectedValue),
                TenPhong = txtTenPhong.Text.Trim(),
                DienTich = dt,
                GiaThue = gia,
                SoNguoiToiDa = (int)numSoNguoi.Value,
                TrangThai = cboTrangThai.Text
            };
            string res = phongBLL.Insert(pt);
            if (res == "OK") { MessageBox.Show("Thêm phòng trọ thành công!"); ClearInputs(); LoadData(); }
            else MessageBox.Show(res, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void BtnSua_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtMaPhong.Text, out int ma)) { MessageBox.Show("Chọn một phòng để sửa!"); return; }
            if (cboKhuTro.SelectedValue == null)
            {
                MessageBox.Show("Chưa có khu trọ nào! Vui lòng thêm Khu trọ trước."); return;
            }
            if (!double.TryParse(txtDienTich.Text, out double dt) || !decimal.TryParse(txtGiaThue.Text, out decimal gia))
            {
                MessageBox.Show("Diện tích và Giá thuê phải là số hợp lệ!"); return;
            }
            PhongTroDTO pt = new PhongTroDTO
            {
                MaPhong = ma,
                MaKhuTro = Convert.ToInt32(cboKhuTro.SelectedValue),
                TenPhong = txtTenPhong.Text.Trim(),
                DienTich = dt,
                GiaThue = gia,
                SoNguoiToiDa = (int)numSoNguoi.Value,
                TrangThai = cboTrangThai.Text
            };
            string res = phongBLL.Update(pt);
            if (res == "OK") { MessageBox.Show("Cập nhật phòng thành công!"); ClearInputs(); LoadData(); }
            else MessageBox.Show(res, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void BtnXoa_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtMaPhong.Text, out int ma)) { MessageBox.Show("Chọn một phòng để xóa!"); return; }
            if (MessageBox.Show("Bạn có chắc muốn xóa phòng này?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                string res = phongBLL.Delete(ma, cboTrangThai.Text);
                if (res == "OK") { MessageBox.Show("Đã xóa phòng!"); ClearInputs(); LoadData(); }
                else MessageBox.Show(res, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}