using System;
using System.Data;
using System.Windows.Forms;
using quanlynhatrothongminh.BLL;
using quanlynhatrothongminh.DTO;

namespace quanlynhatrothongminh.GUI
{
    public partial class frmThanhToanThongKe : Form
    {
        private ThanhToanThongKeBLL bll = new ThanhToanThongKeBLL();
        private decimal selectedSoTien = 0;
        private int selectedMaThanhToan = 0;
        private int selectedMaHoaDonLichSu = 0;

        public frmThanhToanThongKe()
        {
            InitializeComponent();
            InitDefaultsAndEvents();
            LoadTabThanhToan();
            LoadTabThongKe();
        }

        private void InitDefaultsAndEvents()
        {
            numThang.Value = DateTime.Now.Month;
            numNam.Value = DateTime.Now.Year;
            numNamTK.Value = DateTime.Now.Year;
            cboHinhThuc.SelectedIndex = 0;

            chkLocKy.CheckedChanged += (s, e) =>
            {
                numThang.Enabled = chkLocKy.Checked;
                numNam.Enabled = chkLocKy.Checked;
                LoadTabThanhToan();
            };

            numThang.ValueChanged += (s, e) => { if (chkLocKy.Checked) LoadTabThanhToan(); };
            numNam.ValueChanged += (s, e) => { if (chkLocKy.Checked) LoadTabThanhToan(); };
            btnTim.Click += (s, e) => LoadTabThanhToan();
            btnLamMoi.Click += (s, e) => { ClearInputs(); LoadTabThanhToan(); LoadTabThongKe(); };

            dgvCongNo.CellClick += DgvCongNo_CellClick;
            dgvLichSu.CellClick += DgvLichSu_CellClick;
            btnThanhToan.Click += BtnThanhToan_Click;
            btnHuyThanhToan.Click += BtnHuyThanhToan_Click;

            btnXemTK.Click += (s, e) => LoadTabThongKe();
            numNamTK.ValueChanged += (s, e) => LoadTabThongKe();
        }

        private void ClearInputs()
        {
            txtMaHoaDon.Clear();
            txtPhongKhach.Clear();
            txtSoTien.Clear();
            txtGhiChu.Clear();
            txtTimKiem.Clear();
            cboHinhThuc.SelectedIndex = 0;
            selectedSoTien = 0;
            selectedMaThanhToan = 0;
            selectedMaHoaDonLichSu = 0;
        }

        private void LoadTabThanhToan()
        {
            int? thang = chkLocKy.Checked ? (int?)numThang.Value : null;
            int? nam = chkLocKy.Checked ? (int?)numNam.Value : null;

            DataTable dtCongNo = bll.GetHoaDonChuaThanhToan(thang, nam, txtTimKiem.Text.Trim());
            dgvCongNo.DataSource = dtCongNo;
            FormatMoneyColumns(dgvCongNo, new[] { "TienPhong", "TienDien", "TienNuoc", "TienDichVu", "TongTien" });

            decimal tongNo = 0;
            foreach (DataRow row in dtCongNo.Rows)
            {
                tongNo += Convert.ToDecimal(row["TongTien"]);
            }
            lblTongNoValue.Text = tongNo.ToString("N0") + " VNĐ";

            DataTable dtLichSu = bll.GetLichSuThanhToan(thang, nam);
            dgvLichSu.DataSource = dtLichSu;
            FormatMoneyColumns(dgvLichSu, new[] { "SoTien" });
        }

        private void LoadTabThongKe()
        {
            int nam = (int)numNamTK.Value;
            ThongKeTongQuanDTO tk = bll.GetThongKeTongQuan(nam);

            lblPhongTK.Text = $"Tình trạng phòng: Tổng {tk.TongSoPhong} | Đang thuê: {tk.PhongDangThue} | Trống: {tk.PhongTrong} | Bảo trì: {tk.PhongBaoTri}";
            lblHopDongTK.Text = $"Hợp đồng đang hiệu lực: {tk.HopDongHieuLuc} hợp đồng";
            lblDoanhThuTK.Text = $"Doanh thu đã thu năm {nam}: {tk.DoanhThuNam:N0} VNĐ";
            lblCongNoTK.Text = $"Tổng công nợ chưa thu: {tk.TongCongNo:N0} VNĐ";

            dgvThongKe.DataSource = bll.GetDoanhThuTheoThang(nam);
            FormatMoneyColumns(dgvThongKe, new[] { "TienPhong", "TienDien", "TienNuoc", "TienDichVu", "DaThu", "ChuaThu", "TongPhatSinh" });
        }

        private void FormatMoneyColumns(DataGridView dgv, string[] colNames)
        {
            foreach (string col in colNames)
            {
                if (dgv.Columns[col] != null)
                {
                    dgv.Columns[col].DefaultCellStyle.Format = "N0";
                }
            }
        }

        private void DgvCongNo_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvCongNo.Rows[e.RowIndex];
                txtMaHoaDon.Text = row.Cells["MaHoaDon"].Value.ToString();
                txtPhongKhach.Text = $"{row.Cells["TenPhong"].Value} - {row.Cells["TenNguoiThue"].Value} (T{row.Cells["Thang"].Value}/{row.Cells["Nam"].Value})";
                selectedSoTien = Convert.ToDecimal(row.Cells["TongTien"].Value);
                txtSoTien.Text = selectedSoTien.ToString("N0") + " VNĐ";
            }
        }

        private void DgvLichSu_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvLichSu.Rows[e.RowIndex];
                selectedMaThanhToan = Convert.ToInt32(row.Cells["MaThanhToan"].Value);
                selectedMaHoaDonLichSu = Convert.ToInt32(row.Cells["MaHoaDon"].Value);
            }
        }

        private void BtnThanhToan_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtMaHoaDon.Text, out int maHD))
            {
                MessageBox.Show("Vui lòng chọn một hóa đơn ở bảng 'Hóa đơn CHƯA thanh toán'!");
                return;
            }

            if (MessageBox.Show($"Xác nhận thu {txtSoTien.Text} cho hóa đơn #{maHD}?", "Xác nhận thanh toán",
                                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                ThanhToanDTO tt = new ThanhToanDTO
                {
                    MaHoaDon = maHD,
                    SoTien = selectedSoTien,
                    HinhThuc = cboHinhThuc.Text,
                    NguoiThu = Session.CurrentUser != null ? Session.CurrentUser.HoTen : "Admin",
                    GhiChu = txtGhiChu.Text.Trim()
                };

                string res = bll.XacNhanThanhToan(tt);
                if (res == "OK")
                {
                    MessageBox.Show("Thanh toán thành công!");
                    ClearInputs();
                    LoadTabThanhToan();
                    LoadTabThongKe();
                }
                else
                {
                    MessageBox.Show(res, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void BtnHuyThanhToan_Click(object sender, EventArgs e)
        {
            if (selectedMaThanhToan <= 0)
            {
                MessageBox.Show("Vui lòng chọn một dòng trong bảng 'Lịch sử ĐÃ thanh toán' để hoàn tác!");
                return;
            }

            if (MessageBox.Show($"Hoàn tác thanh toán #{selectedMaThanhToan} và chuyển hóa đơn #{selectedMaHoaDonLichSu} về lại 'ChuaThanhToan'?",
                                "Xác nhận hoàn tác", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                string res = bll.HuyThanhToan(selectedMaThanhToan, selectedMaHoaDonLichSu);
                if (res == "OK")
                {
                    MessageBox.Show("Đã hoàn tác thanh toán!");
                    ClearInputs();
                    LoadTabThanhToan();
                    LoadTabThongKe();
                }
                else
                {
                    MessageBox.Show(res, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}