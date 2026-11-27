using System;
using System.Drawing;
using System.Windows.Forms;
using quanlynhatrothongminh.BLL;
using quanlynhatrothongminh.DTO;

namespace quanlynhatrothongminh.GUI
{
    public partial class frmKhuTro : Form
    {
        private KhuTroBLL bll = new KhuTroBLL();
        private TextBox txtMa, txtTen, txtDiaChi, txtGhiChu, txtTimKiem;
        private NumericUpDown numSoTang;
        private DataGridView dgvKhuTro;
        private Button btnThem, btnSua, btnXoa, btnLamMoi, btnTimKiem;

        public frmKhuTro()
        {
            InitializeComponent();
            SetupUI();
            LoadData();
        }

        private void SetupUI()
        {
            this.Text = "Quản Lý Khu Trọ";
            this.Size = new Size(850, 560);
            this.StartPosition = FormStartPosition.CenterScreen;

            Label lblTitle = new Label { Text = "QUẢN LÝ KHU TRỌ", Font = new Font("Segoe UI", 14, FontStyle.Bold), ForeColor = Color.DarkBlue, Location = new Point(20, 15), AutoSize = true };

            Label lblMa = new Label { Text = "Mã khu trọ:", Location = new Point(20, 60), AutoSize = true };
            txtMa = new TextBox { Location = new Point(110, 57), Width = 120, ReadOnly = true, BackColor = Color.WhiteSmoke };

            Label lblTen = new Label { Text = "Tên khu trọ:", Location = new Point(260, 60), AutoSize = true };
            txtTen = new TextBox { Location = new Point(350, 57), Width = 220 };

            Label lblSoTang = new Label { Text = "Số tầng:", Location = new Point(600, 60), AutoSize = true };
            numSoTang = new NumericUpDown { Location = new Point(665, 57), Width = 130, Minimum = 1, Maximum = 50, Value = 1 };

            Label lblDiaChi = new Label { Text = "Địa chỉ:", Location = new Point(20, 95), AutoSize = true };
            txtDiaChi = new TextBox { Location = new Point(110, 92), Width = 685 };

            Label lblGhiChu = new Label { Text = "Ghi chú:", Location = new Point(20, 130), AutoSize = true };
            txtGhiChu = new TextBox { Location = new Point(110, 127), Width = 685 };

            btnThem = new Button { Text = "Thêm", Location = new Point(110, 165), Width = 90, Height = 30 };
            btnSua = new Button { Text = "Sửa", Location = new Point(210, 165), Width = 90, Height = 30 };
            btnXoa = new Button { Text = "Xóa", Location = new Point(310, 165), Width = 90, Height = 30 };
            btnLamMoi = new Button { Text = "Làm mới", Location = new Point(410, 165), Width = 90, Height = 30 };

            txtTimKiem = new TextBox { Location = new Point(530, 168), Width = 175 };
            btnTimKiem = new Button { Text = "Tìm kiếm", Location = new Point(715, 165), Width = 80, Height = 30 };

            dgvKhuTro = new DataGridView
            {
                Location = new Point(20, 210),
                Size = new Size(775, 290),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                ReadOnly = true,
                AllowUserToAddRows = false
            };

            btnThem.Click += BtnThem_Click;
            btnSua.Click += BtnSua_Click;
            btnXoa.Click += BtnXoa_Click;
            btnLamMoi.Click += (s, e) => { ClearInputs(); LoadData(); };
            btnTimKiem.Click += (s, e) => { dgvKhuTro.DataSource = bll.Search(txtTimKiem.Text.Trim()); };
            dgvKhuTro.CellClick += DgvKhuTro_CellClick;

            this.Controls.AddRange(new Control[] {
                lblTitle, lblMa, txtMa, lblTen, txtTen, lblSoTang, numSoTang,
                lblDiaChi, txtDiaChi, lblGhiChu, txtGhiChu,
                btnThem, btnSua, btnXoa, btnLamMoi, txtTimKiem, btnTimKiem, dgvKhuTro
            });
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