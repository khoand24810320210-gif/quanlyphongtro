# Xây Dựng Và Quản Lý Phòng trọ
 ## I. Giới thiệu đề tài

- Hệ thống Quản lý Phòng trọ và Nhà cho thuê thông minh là ứng dụng được xây dựng nhằm số hóa và tự động hóa toàn diện quy trình vận hành các khu nhà trọ, chung cư mini quy mô vừa và nhỏ.
- Thay thế hoàn toàn phương pháp ghi chép sổ sách giấy hoặc quản lý rời rạc trên Excel, hệ thống giúp chủ trọ và nhân viên quản lý theo dõi chính xác trạng thái phòng theo thời gian thực, lưu trữ hồ sơ cư dân, quản lý hợp đồng thuê, tự động tính toán chỉ số điện nước tiêu thụ hàng tháng, phát hành hóa đơn và thống kê dòng tiền doanh thu minh bạch.


## II. Thông tin nhóm thực hiện & Phân công chức năng

Trường: Đại học Điện lực (Electric Power University)

Khoa: Điện toán và Công nghệ số Năng lượng

Ngành / Chuyên ngành: Công nghệ thông tin – Quản trị và An ninh mạng

Lớp: D19QTANM1 (Khóa học: 2024 – 2029)

Giảng viên hướng dẫn: ThS. Cấn Đức Điệp

STT	Họ và tên sinh viên	Mã sinh viên	Phân công chức năng  
1	Nguyễn Đăng Khoa	24810320210	
Nhóm chức năng nền tảng : 
   - Quản lý Khu trọ (frmKhuTro)

   - Quản lý Phòng trọ (frmPhongTro

   - Quản lý Người thuê (frmNguoiThue)


                          

2	Nguyễn Hải Long	24810320154
Nhóm chức năng nghiệp vụ vận hành : 
   - Quản lý Hợp đồng thuê phòng (frmHopDong)
     
   - Quản lý Điện, Nước & Dịch vụ (frmDienNuocDichVu)
  
   - Quản lý Hóa đơn hàng tháng (frmHoaDon)

                                    

                                  

3	Nguyễn Khánh Đức	Đang cập nhật	
Nhóm chức năng hệ thống & tài chính : 
 - Đăng nhập & Phân quyền hệ thống (frmDangNhap, frmMain)
 
 - Thanh toán & Thu tiền hóa đơn (frmThanhToanThongke)

 - Thống kê doanh thu & Báo cáo (frmThanhToanThongKe)

                                      





 ## IV. Các chức năng chính của hệ thống
Quản lý Khu trọ: Thêm, sửa, xóa, tìm kiếm thông tin các tòa nhà/khu trọ (tên khu, địa chỉ, số tầng, trạng thái hoạt động).

Quản lý Phòng trọ: Quản lý danh sách phòng theo từng khu trọ, diện tích, giá thuê niêm yết, số người ở tối đa và lọc trạng thái phòng (Trống, Đang thuê, Bảo trì).

Quản lý Người thuê: Lưu trữ hồ sơ cư dân (họ tên, số CCCD kiểm tra không trùng lặp, số điện thoại, quê quán, ngày vào ở, phòng đang cư trú).

Quản lý Hợp đồng thuê phòng: Lập hợp đồng mới (tự động chuyển trạng thái phòng sang Đang thuê), theo dõi tiền cọc, giá thuê thỏa thuận, thời hạn hợp đồng và thanh lý hợp đồng (trả phòng về Trống).

Quản lý Điện, Nước & Dịch vụ: Thiết lập bảng đơn giá dịch vụ (điện, nước, wifi, vệ sinh...) và ghi chỉ số điện cũ/mới, nước cũ/mới hàng tháng (tự động kiểm tra chỉ số mới $\ge$ chỉ số cũ).

Quản lý Hóa đơn hàng tháng: Tự động tổng hợp tiền phòng, tiền điện tiêu thụ, tiền nước tiêu thụ và phí dịch vụ để xuất hóa đơn chi tiết theo từng hợp đồng

Đăng nhập & Phân quyền: Xác thực tài khoản người dùng, quản lý phiên làm việc (Session) và phân quyền hiển thị tính năng theo vai trò Admin hoặc NhanVien.

Thanh toán & Thu tiền hóa đơn: Ghi nhận phiếu thu tiền mặt hoặc chuyển khoản cho các hóa đơn chưa thanh toán và tự động cập nhật trạng thái sang Đã thanh toán.

Thống kê doanh thu & Báo cáo: Lọc dữ liệu theo khoảng thời gian, thống kê tổng doanh thu thực thu, tổng công nợ chưa thanh toán và lịch sử giao dịch.

# V. Kiến trúc hệ thống & Công nghệ sử dụng

Ngôn ngữ & Nền tảng: C# / .NET Framework (Windows Forms)

Cơ sở dữ liệu: Microsoft SQL Server (QuanLyNhaTroThongMinh gồm 9 bảng chuẩn hóa: KhuTro, PhongTro, NguoiThue, HopDong, DichVu, ChiSoDienNuoc, HoaDon, TaiKhoan, ThanhToan)

Kiến trúc phần mềm (4-Tier Architecture):

DTO (Data Transfer Object): Đóng gói các đối tượng thực thể truyền dữ liệu giữa các tầng.

DAL (Data Access Layer): Kết nối SQL Server qua DBConnection và truy vấn an toàn với SqlParameter.

BLL (Business Logic Layer): Xử lý logic nghiệp vụ và kiểm tra ràng buộc dữ liệu đầu vào.

GUI (Graphical User Interface): Giao diện Windows Forms trực quan, thân thiện với người dùng.
