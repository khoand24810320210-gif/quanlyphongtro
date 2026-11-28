using System;
using System.Drawing;
using System.Windows.Forms;
using quanlynhatrothongminh.BLL;

namespace quanlynhatrothongminh.GUI
{
    public partial class frmHoaDon : Form
    {
        private HoaDonBLL hdBLL = new HoaDonBLL();

        private NumericUpDown numThang, numNam;
        private ComboBox cboHopDong, cboLocTrangThai;
        private TextBox txtMaHoaDon, txtTienPhong, txtTienDien, txtTienNuoc, txtTienDichVu;
        private Label lblTongTienValue;
        private DataGridView dgvHoaDon;
        private Button btnLapHoaDon, btnXoaHoaDon, btnLamMoi;

        private string selectedTrangThai = "";

        public frmHoaDon()
        {
            InitializeComponent();
            SetupUI();
            LoadComboHopDong();
            LoadData();
        }

        private void SetupUI()
        {
            this.Text = "Quản Lý Hóa Đơn Hàng Tháng";
            this.Size = new Size(980, 610);
            this.StartPosition = FormStartPosition.CenterScreen;

            Label lblTitle = new Label { Text = "QUẢN LÝ HÓA ĐƠN HÀNG THÁNG", Font = new Font("Segoe UI", 14, FontStyle.Bold), ForeColor = Color.DarkBlue, Location = new Point(20, 15), AutoSize = true };

            // Hàng 1: Chọn kỳ hóa đơn & Hợp đồng
            Label lblThang = new Label { Text = "Tháng:", Location = new Point(20, 60), AutoSize = true };
            numThang = new NumericUpDown { Location = new Point(70, 57), Width = 55, Minimum = 1, Maximum = 12, Value = DateTime.Now.Month };

            Label lblNam = new Label { Text = "Năm:", Location = new Point(140, 60), AutoSize = true };
            numNam = new NumericUpDown { Location = new Point(180, 57), Width = 70, Minimum = 2020, Maximum = 2050, Value = DateTime.Now.Year };

            Label lblHD = new Label { Text = "Chọn Phòng / Hợp đồng:", Location = new Point(270, 60), AutoSize = true };
            cboHopDong = new ComboBox { Location = new Point(420, 57), Width = 340, DropDownStyle = ComboBoxStyle.DropDownList };

            btnLapHoaDon = new Button { Text = "Tính & Xuất Hóa Đơn", Location = new Point(775, 54), Width = 165, Height = 30, BackColor = Color.LightSkyBlue, Font = new Font("Segoe UI", 9, FontStyle.Bold) };

            // Hàng 2: Chi tiết các khoản tiền của hóa đơn đang chọn
            Label lblMa = new Label { Text = "Mã HĐơn:", Location = new Point(20, 102), AutoSize = true };
            txtMaHoaDon = new TextBox { Location = new Point(85, 99), Width = 65, ReadOnly = true, BackColor = Color.WhiteSmoke };

            Label lblPhong = new Label { Text = "Tiền phòng:", Location = new Point(165, 102), AutoSize = true };
            txtTienPhong = new TextBox { Location = new Point(238, 99), Width = 105, ReadOnly = true, BackColor = Color.WhiteSmoke };

            Label lblDien = new Label { Text = "Tiền điện:", Location = new Point(355, 102), AutoSize = true };
            txtTienDien = new TextBox { Location = new Point(418, 99), Width = 95, ReadOnly = true, BackColor = Color.WhiteSmoke };

            Label lblNuoc = new Label { Text = "Tiền nước:", Location = new Point(525, 102), AutoSize = true };
            txtTienNuoc = new TextBox { Location = new Point(592, 99), Width = 95, ReadOnly = true, BackColor = Color.WhiteSmoke };

            Label lblDV = new Label { Text = "Tiền DV:", Location = new Point(700, 102), AutoSize = true };
            txtTienDichVu = new TextBox { Location = new Point(755, 99), Width = 95, ReadOnly = true, BackColor = Color.WhiteSmoke };

            // Hàng 3: Tổng tiền + Nút xóa + Lọc
            Label lblTong = new Label { Text = "TỔNG CỘNG:", Font = new Font("Segoe UI", 10, FontStyle.Bold), Location = new Point(20, 145), AutoSize = true };
            lblTongTienValue = new Label { Text = "0 VNĐ", Font = new Font("Segoe UI", 12, FontStyle.Bold), ForeColor = Color.Red, Location = new Point(120, 142), AutoSize = true };

            btnXoaHoaDon = new Button { Text = "Xóa hóa đơn", Location = new Point(340, 140), Width = 105, Height = 30 };
            btnLamMoi = new Button { Text = "Làm mới", Location = new Point(455, 140), Width = 85, Height = 30 };

            Label lblLoc = new Label { Text = "Lọc trạng thái:", Location = new Point(660, 146), AutoSize = true };
            cboLocTrangThai = new ComboBox { Location = new Point(755, 142), Width = 185, DropDownStyle = ComboBoxStyle.DropDownList };
            cboLocTrangThai.Items.AddRange(new string[] { "Tất cả", "ChuaThanhToan", "DaThanhToan" });
            cboLocTrangThai.SelectedIndex = 0;

            // Bảng danh sách hóa đơn
            dgvHoaDon = new DataGridView
            {
                Location = new Point(20, 188),
                Size = new Size(920, 360),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                ReadOnly = true,
                AllowUserToAddRows = false
            };

            // Sự kiện
            numThang.ValueChanged += (s, e) => LoadData();
            numNam.ValueChanged += (s, e) => LoadData();
            cboLocTrangThai.SelectedIndexChanged += (s, e) => LoadData();
            btnLapHoaDon.Click += BtnLapHoaDon_Click;
            btnXoaHoaDon.Click += BtnXoaHoaDon_Click;
            btnLamMoi.Click += (s, e) => { ClearInputs(); LoadComboHopDong(); LoadData(); };
            dgvHoaDon.CellClick += DgvHoaDon_CellClick;

            this.Controls.AddRange(new Control[] {
                lblTitle, lblThang, numThang, lblNam, numNam, lblHD, cboHopDong, btnLapHoaDon,
                lblMa, txtMaHoaDon, lblPhong, txtTienPhong, lblDien, txtTienDien, lblNuoc, txtTienNuoc, lblDV, txtTienDichVu,
                lblTong, lblTongTienValue, btnXoaHoaDon, btnLamMoi, lblLoc, cboLocTrangThai, dgvHoaDon
            });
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