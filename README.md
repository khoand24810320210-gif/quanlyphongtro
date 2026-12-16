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

                                      




## III. Giao diện minh họa và luồng hoạt động của hệ thống

### 1. Chức năng Đăng nhập hệ thống (`frmDangNhap`)
Là cửa ngõ bảo mật đầu tiên khi khởi động ứng dụng. Hệ thống kiểm tra tài khoản (`TenDangNhap`), mật khẩu (`MatKhau`) và trạng thái hoạt động đối chiếu với bảng `TaiKhoan` trong cơ sở dữ liệu trước khi khởi tạo phiên làm việc (`Session`).

<img width="496" height="345" alt="image" src="https://github.com/user-attachments/assets/3eb43e50-d781-4079-a7fd-830daa3f09a5" />


 *Hình 1: Giao diện Đăng nhập hệ thống (`frmDangNhap`)*

---

### 2. Giao diện chính & Phân quyền (`frmMain`)
Sau khi xác thực tài khoản thành công, hệ thống chuyển hướng sang trung tâm điều hướng `frmMain`. Giao diện tích hợp thanh menu mở toàn bộ 8 form chức năng con và tự động phân quyền hiển thị tính năng theo vai trò `Admin` hoặc `NhanVien`.

<img width="1515" height="852" alt="image" src="https://github.com/user-attachments/assets/95cbf844-3574-4e37-ad1e-161c7de239a5" />


 *Hình 2: Giao diện chính của phần mềm (`frmMain`)*

---

### 3. Quản lý Khu trọ (`frmKhuTro`)
Cho phép thêm, sửa, xóa, làm mới và tìm kiếm thông tin các tòa nhà/khu trọ (tên khu, địa chỉ, số tầng, trạng thái hoạt động, ghi chú), đồng thời kiểm tra ràng buộc khóa ngoại trước khi xóa dữ liệu.


<img width="1512" height="850" alt="image" src="https://github.com/user-attachments/assets/48395677-4529-43b8-9ff8-7b2404706289" />

 *Hình 3: Giao diện chức năng Quản lý Khu trọ (`frmKhuTro`)*

---

### 4. Quản lý Phòng trọ (`frmPhongTro`)
Quản lý danh sách phòng trực thuộc từng khu trọ với đầy đủ thông số diện tích, giá thuê niêm yết, số người ở tối đa và bộ lọc trạng thái phòng theo thời gian thực (`Trống`, `Đang thuê`, `Bảo trì`).

<img width="1518" height="865" alt="image" src="https://github.com/user-attachments/assets/18b9f005-5399-44a6-8873-a089f0a81226" />


> *Hình 4: Giao diện chức năng Quản lý Phòng trọ (`frmPhongTro`)*

---

### 5. Quản lý Người thuê (`frmNguoiThue`)
Lưu trữ và tra cứu hồ sơ cư dân gồm họ tên, số CCCD (tự động kiểm tra không trùng lặp), số điện thoại, quê quán, ngày vào ở, phòng đang cư trú và trạng thái lưu trú.

<img width="1513" height="857" alt="image" src="https://github.com/user-attachments/assets/08b17d69-3e91-48f6-abef-2e166202d0a9" />


*Hình 5: Giao diện chức năng Quản lý Người thuê (`frmNguoiThue`)*

---

### 6. Quản lý Hợp đồng thuê phòng (`frmHopDong`)
Cho phép lập hợp đồng mới (tự động cập nhật trạng thái phòng sang `Đang thuê`), theo dõi tiền cọc, giá thuê thỏa thuận, thời hạn hợp đồng và thực hiện thanh lý hợp đồng (tự động trả phòng về trạng thái `Trống`).

<img width="1512" height="857" alt="image" src="https://github.com/user-attachments/assets/5391df56-1ffa-4a33-8a33-ced84c7da9ff" />


> *Hình 6: Giao diện chức năng Quản lý Hợp đồng thuê phòng (`frmHopDong`)*

---

### 7. Quản lý Điện, Nước & Dịch vụ (`frmDienNuocDichVu`)
Thiết lập bảng đơn giá các dịch vụ (điện, nước, wifi, vệ sinh...) và chốt chỉ số công tơ điện, đồng hồ nước hàng tháng cho từng phòng (tự động kiểm tra chỉ số mới >= chỉ số cũ).

<img width="1508" height="853" alt="image" src="https://github.com/user-attachments/assets/d72a9c7a-33a7-432f-9b97-b666726113e4" />


> *Hình 7: Giao diện chức năng Quản lý Điện, Nước và Dịch vụ (`frmDienNuocDichVu`)*

---

### 8. Quản lý Hóa đơn hàng tháng (`frmHoaDon`)
Tự động truy xuất giá thuê hợp đồng, tính toán lượng điện nước tiêu thụ nhân với đơn giá hiện hành và cộng phí dịch vụ cố định để phát hành hóa đơn chi tiết theo từng tháng/năm.

<img width="1512" height="851" alt="image" src="https://github.com/user-attachments/assets/2c3a8077-7c5c-44cc-bd61-5db57f559b13" />


> *Hình 8: Giao diện chức năng Quản lý Hóa đơn hàng tháng (`frmHoaDon`)*

---

### 9. Thanh toán & Thống kê doanh thu (`frmThanhToanThongKe`)
Ghi nhận phiếu thu tiền mặt hoặc chuyển khoản cho các hóa đơn chưa thanh toán (tự động đổi trạng thái sang `Đã thanh toán`), đồng thời lọc số liệu theo thời gian để thống kê tổng doanh thu thực thu và công nợ tồn đọng.

<img width="1498" height="848" alt="image" src="https://github.com/user-attachments/assets/5b424dc7-cfaa-4426-97b7-ec2f0a55783f" />

<img width="1495" height="852" alt="image" src="https://github.com/user-attachments/assets/cede6adb-d0a6-47c9-bcf8-9ac792199a83" />

> *Hình 9: Giao diện chức năng Thanh toán & Thống kê doanh thu (`frmThanhToanThongKe`),*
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
