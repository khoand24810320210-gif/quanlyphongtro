# Hệ thống Quản lý Phòng trọ và Nhà cho thuê thông minh (QuanLyNhaTroThongMinh)

## I.Phần mềm quản lý phòng trọ, nhà cho thuê và chung cư mini được xây dựng bằng C# Windows Forms, .NET và Microsoft SQL Server theo kiến trúc 4 tầng (DTO, DAL, BLL, GUI). Dự án phục vụ đồ án môn **Lập trình .NET** (Khoa Điện toán và Công nghệ số Năng lượng, Trường Đại học Điện lực), được phát triển theo nhóm 3 thành viên.

---

### 1. Mục tiêu dự án

Xây dựng ứng dụng desktop hỗ trợ các nghiệp vụ cốt lõi của chủ trọ và ban quản lý nhà cho thuê:

* Đăng nhập và phân quyền tài khoản (**Chủ trọ / Admin** và **Nhân viên quản lý / NhanVien**).
* Quản lý danh sách khu trọ, tòa nhà, phòng trọ và trạng thái phòng theo thời gian thực ('Trống', 'Đang thuê', 'Bảo trì').
* Quản lý hồ sơ người thuê (kiểm tra trùng số CCCD, lưu thông tin cư trú).
* Lập và thanh lý hợp đồng thuê phòng (tự động đồng bộ trạng thái phòng).
* Thiết lập đơn giá dịch vụ và chốt chỉ số điện, nước hàng tháng (kiểm tra chỉ số mới >= chỉ số cũ).
* Tự động tính toán và xuất hóa đơn hàng tháng, ghi nhận thanh toán và thống kê doanh thu/công nợ.

Phạm vi được thiết kế vừa vặn để nhóm hoàn thành, tích hợp và kiểm thử đúng tiến độ.

---

### 2. Công nghệ sử dụng

| Thành phần | Công nghệ |
| :--- | :--- |
| Ngôn ngữ | C# |
| Giao diện | Windows Forms (WinForms) |
| Nền tảng | .NET Framework (4.7.2+) |
| Cơ sở dữ liệu | Microsoft SQL Server |
| Công cụ quản trị DB | SQL Server Management Studio (SSMS) |
| Kết nối DB | ADO.NET (`System.Data.SqlClient`) |
| IDE | Visual Studio 2022 |
| Quản lý mã nguồn | Git và GitHub |

Tất cả thành viên dùng chung phiên bản Visual Studio và đồng bộ script SQL trong thư mục `SQL/` để tránh lỗi tương thích.

---

### 3. Phân công thành viên, phạm vi chức năng và danh sách file

Dự án được chia cho 3 thành viên, bám sát 9 bảng trong cơ sở dữ liệu `QuanLyNhaTroThongMinh`. Mỗi thành viên chịu trách nhiệm xuyên suốt cả 4 tầng (GUI, BLL, DAL, DTO) cho phân hệ của mình.

| Thành viên | Họ và tên | Mã sinh viên | Vai trò chính | Nhánh Git |
| :--- | :--- | :-: | :--- | :--- |
| Thành viên 1 | Nguyễn Đăng Khoa | `24810320210` | Nhóm chức năng nền tảng (Khu trọ, Phòng trọ, Người thuê) | `feature/nen-tang` |
| Thành viên 2 | Nguyễn Hải Long | `24810320154` | Nhóm nghiệp vụ vận hành (Hợp đồng, Điện nước & Dịch vụ, Hóa đơn) | `feature/nghiep-vu` |
| Thành viên 3 | Nguyễn Khánh Đức | *Đang cập nhật* | Nhóm hệ thống & tài chính (Đăng nhập, Phân quyền, Thanh toán & Thống kê) | `feature/he-thong-thong-ke` |

### Thành viên 1: Nguyễn Đăng Khoa — Nhóm chức năng nền tảng (`feature/nen-tang`)

**Công việc đảm nhận:**

* Khởi tạo cấu trúc Solution 4 tầng (`GUI`, `BLL`, `DAL`, `DTO`) và lớp kết nối SQL Server (`DBConnection.cs`).
* Xây dựng trọn bộ CRUD và tìm kiếm cho 3 phân hệ nền tảng: Khu trọ, Phòng trọ và Người thuê.
* Thiết kế giao diện chuẩn WinForms Designer (`.Designer.cs`) cho 3 Form phụ trách.

| Form | Namespace / Thư mục | Bảng DB thao tác | Nghiệp vụ chính |
| :--- | :--- | :--- | :--- |
| `frmKhuTro` | `GUI` (`GUI/frmKhuTro.cs`) | `KhuTro` | Thêm, sửa, xóa, tìm kiếm thông tin khu trọ/tòa nhà, số tầng, trạng thái hoạt động |
| `frmPhongTro` | `GUI` (`GUI/frmPhongTro.cs`) | `PhongTro`, `KhuTro` | Quản lý danh sách phòng theo khu, diện tích, giá niêm yết, số người tối đa và lọc trạng thái phòng |
| `frmNguoiThue` | `GUI` (`GUI/frmNguoiThue.cs`) | `NguoiThue` | Lưu trữ hồ sơ cư dân, kiểm tra không trùng CCCD, SĐT, quê quán, ngày vào ở |

**Danh sách file phụ trách:**

* **Solution & Database:** `QuanLyNhaTroThongMinh.sln`, `README.md`, `SQL/01_NenTang.sql`.
* **DTO:** `DTO/KhuTroDTO.cs`, `DTO/PhongTroDTO.cs`, `DTO/NguoiThueDTO.cs`.
* **DAL:** `DAL/DBConnection.cs`, `DAL/KhuTroDAL.cs`, `DAL/PhongTroDAL.cs`, `DAL/NguoiThueDAL.cs`.
* **BLL:** `BLL/KhuTroBLL.cs`, `BLL/PhongTroBLL.cs`, `BLL/NguoiThueBLL.cs`.
* **GUI:**
  * `GUI/frmKhuTro.cs`, `frmKhuTro.Designer.cs`, `frmKhuTro.resx`
  * `GUI/frmPhongTro.cs`, `frmPhongTro.Designer.cs`, `frmPhongTro.resx`
  * `GUI/frmNguoiThue.cs`, `frmNguoiThue.Designer.cs`, `frmNguoiThue.resx`

#### Thành viên 2: Nguyễn Hải Long — Nhóm nghiệp vụ vận hành (`feature/nghiep-vu`)

**Công việc đảm nhận:**

* Xây dựng nghiệp vụ Hợp đồng thuê phòng đảm bảo đồng bộ trạng thái phòng (`Trống` <-> `Đang thuê`).
* Xây dựng nghiệp vụ ghi chỉ số điện nước hàng tháng, quản lý bảng giá dịch vụ và tự động tổng hợp xuất hóa đơn.

| Form | Namespace / Thư mục | Bảng DB thao tác | Nghiệp vụ chính |
| :--- | :--- | :--- | :--- |
| `frmHopDong` | `GUI` (`GUI/frmHopDong.cs`) | `HopDong`, `PhongTro`, `NguoiThue` | Lập hợp đồng mới (đổi phòng sang `Đang thuê`), theo dõi tiền cọc, giá thuê, thanh lý hợp đồng |
| `frmDienNuocDichVu` | `GUI` (`GUI/frmDienNuocDichVu.cs`) | `DichVu`, `ChiSoDienNuoc` | Thiết lập đơn giá điện, nước, wifi, vệ sinh và ghi chỉ số điện/nước cũ – mới hàng tháng |
| `frmHoaDon` | `GUI` (`GUI/frmHoaDon.cs`) | `HoaDon`, `HopDong`, `ChiSoDienNuoc`, `DichVu` | Tự động tổng hợp tiền phòng, điện, nước, dịch vụ và xuất hóa đơn chi tiết theo hợp đồng |

**Danh sách file phụ trách:**

* **Database:** `SQL/02_NghiepVu.sql`.
* **DTO:** `DTO/HopDongDTO.cs`, `DTO/DichVuDTO.cs`, `DTO/ChiSoDienNuocDTO.cs`, `DTO/HoaDonDTO.cs`.
* **DAL:** `DAL/HopDongDAL.cs`, `DAL/DichVuDAL.cs`, `DAL/ChiSoDienNuocDAL.cs`, `DAL/HoaDonDAL.cs`.
* **BLL:** `BLL/HopDongBLL.cs`, `BLL/DichVuBLL.cs`, `BLL/ChiSoDienNuocBLL.cs`, `BLL/HoaDonBLL.cs`.
* **GUI:**
  * `GUI/frmHopDong.cs`, `frmHopDong.Designer.cs`, `frmHopDong.resx`
  * `GUI/frmDienNuocDichVu.cs`, `frmDienNuocDichVu.Designer.cs`, `frmDienNuocDichVu.resx`
  * `GUI/frmHoaDon.cs`, `frmHoaDon.Designer.cs`, `frmHoaDon.resx`

#### Thành viên 3: Nguyễn Khánh Đức — Nhóm hệ thống & tài chính (`feature/he-thong-thong-ke`)

**Công việc đảm nhận:**

* Xây dựng chức năng Đăng nhập, quản lý phiên làm việc (`Session`) và điều hướng phân quyền trên Màn hình chính (`frmMain`).
* Xây dựng chức năng ghi nhận thanh toán hóa đơn và thống kê doanh thu, công nợ theo thời gian.

| Form | Namespace / Thư mục | Bảng DB thao tác | Nghiệp vụ chính |
| :--- | :--- | :--- | :--- |
| `frmDangNhap` | `GUI` (`GUI/frmDangNhap.cs`) | `TaiKhoan` | Xác thực tài khoản đăng nhập, lưu phiên làm việc (`Session`) |
| `frmMain` | `GUI` (`GUI/frmMain.cs`) | `TaiKhoan` | Màn hình chính, điều hướng sang toàn bộ Form nghiệp vụ, phân quyền `Admin` / `NhanVien`, đăng xuất |
| `frmThanhToanThongKe` | `GUI` (`GUI/frmThanhToanThongKe.cs`) | `ThanhToan`, `HoaDon` | Ghi nhận phiếu thu tiền mặt/chuyển khoản, cập nhật hóa đơn sang `Đã thanh toán`, thống kê doanh thu |

**Danh sách file phụ trách:**

* **DTO:** `DTO/TaiKhoanDTO.cs`, `DTO/ThanhToanDTO.cs`, `DTO/Session.cs`.
* **DAL:** `DAL/TaiKhoanDAL.cs`, `DAL/ThanhToanDAL.cs`.
* **BLL:** `BLL/TaiKhoanBLL.cs`, `BLL/ThanhToanBLL.cs`.
* **GUI:**
  * `GUI/Program.cs`
  * `GUI/frmDangNhap.cs`, `frmDangNhap.Designer.cs`, `frmDangNhap.resx`
  * `GUI/frmMain.cs`, `frmMain.Designer.cs`, `frmMain.resx`
  * `GUI/frmThanhToanThongKe.cs`, `frmThanhToanThongKe.Designer.cs`, `frmThanhToanThongKe.resx`

Phân công trên là phân công chính. Các thành viên phối hợp khi chức năng của mình sử dụng dữ liệu do thành viên khác quản lý.

---

### 4. Cấu trúc Solution và thư mục

```text
QuanLyNhaTroThongMinh/
├── QuanLyNhaTroThongMinh.sln
├── .gitignore
├── README.md
│
├── GUI/                             # Tầng giao diện người dùng (Presentation Layer)
│   ├── Program.cs
│   ├── frmDangNhap.cs
│   ├── frmMain.cs
│   ├── frmKhuTro.cs
│   ├── frmPhongTro.cs
│   ├── frmNguoiThue.cs
│   ├── frmHopDong.cs
│   ├── frmDienNuocDichVu.cs
│   ├── frmHoaDon.cs
│   └── frmThanhToanThongKe.cs
│
├── BLL/                             # Tầng xử lý nghiệp vụ (Business Logic Layer)
│   ├── TaiKhoanBLL.cs
│   ├── KhuTroBLL.cs
│   ├── PhongTroBLL.cs
│   ├── NguoiThueBLL.cs
│   ├── HopDongBLL.cs
│   ├── DichVuBLL.cs
│   ├── ChiSoDienNuocBLL.cs
│   ├── HoaDonBLL.cs
│   └── ThanhToanBLL.cs
│
├── DAL/                             # Tầng truy xuất dữ liệu (Data Access Layer)
│   ├── DBConnection.cs
│   ├── TaiKhoanDAL.cs
│   ├── KhuTroDAL.cs
│   ├── PhongTroDAL.cs
│   ├── NguoiThueDAL.cs
│   ├── HopDongDAL.cs
│   ├── DichVuDAL.cs
│   ├── ChiSoDienNuocDAL.cs
│   ├── HoaDonDAL.cs
│   └── ThanhToanDAL.cs
│
├── DTO/                             # Tầng đối tượng truyền dữ liệu (Data Transfer Object)
│   ├── Session.cs
│   ├── TaiKhoanDTO.cs
│   ├── KhuTroDTO.cs
│   ├── PhongTroDTO.cs
│   ├── NguoiThueDTO.cs
│   ├── HopDongDTO.cs
│   ├── DichVuDTO.cs
│   ├── ChiSoDienNuocDTO.cs
│   ├── HoaDonDTO.cs
│   └── ThanhToanDTO.cs
│
└── SQL/                             # Kịch bản SQL Server & dữ liệu mẫu
    ├── database.sql
    ├── 01_NenTang.sql
    └── 02_NghiepVu.sql
```

Mỗi Form gồm 3 file nằm cùng thư mục:

| File | Nội dung |
| :--- | :--- |
| `frmXxx.cs` | Code xử lý sự kiện, gọi `BLL` |
| `frmXxx.Designer.cs` | Code giao diện do Visual Studio sinh khi kéo thả control |
| `frmXxx.resx` | Tài nguyên của Form (ảnh, icon...) |

**Ý nghĩa các tầng:**

* **GUI (Presentation):** hiển thị Form, nhận thao tác người dùng và gọi `BLL`.
* **BLL (Business Logic):** kiểm tra dữ liệu và xử lý quy tắc nghiệp vụ.
* **DAL (Data Access):** thực hiện truy vấn SQL Server thông qua `DBConnection`.
* **DTO (Data Transfer Object):** các lớp đối tượng truyền dữ liệu giữa các tầng, khớp với các cột trong bảng cơ sở dữ liệu.

**Quan hệ tham chiếu project:**

```text
GUI -> BLL
GUI -> DTO
BLL -> DAL
BLL -> DTO
DAL -> DTO
```

Không để `GUI` truy vấn SQL trực tiếp. Không đẩy mật khẩu SQL Server thật lên GitHub.

---

### 5. Cơ sở dữ liệu dùng chung

Cả nhóm sử dụng một database SQL Server tên `QuanLyNhaTroThongMinh` được khởi tạo từ các kịch bản trong thư mục `SQL/`.

| STT | Bảng | Vai trò chính |
| :-: | :--- | :--- |
| 1 | `KhuTro` | Lưu thông tin các tòa nhà/khu trọ |
| 2 | `PhongTro` | Lưu thông tin phòng theo từng khu trọ, giá thuê và trạng thái |
| 3 | `NguoiThue` | Lưu hồ sơ cư dân, CCCD, số điện thoại, quê quán |
| 4 | `HopDong` | Lưu hợp đồng thuê phòng, tiền cọc, thời hạn thuê |
| 5 | `DichVu` | Lưu bảng đơn giá dịch vụ (điện, nước, wifi, vệ sinh...) |
| 6 | `ChiSoDienNuoc` | Lưu chỉ số điện cũ/mới, nước cũ/mới theo tháng |
| 7 | `HoaDon` | Lưu hóa đơn tiền phòng, điện, nước, dịch vụ hàng tháng |
| 8 | `TaiKhoan` | Lưu tài khoản đăng nhập và vai trò (`Admin` / `NhanVien`) |
| 9 | `ThanhToan` | Lưu lịch sử phiếu thu tiền mặt hoặc chuyển khoản |

**Tạo database & Kết nối SQL Server:**

1. Mở **SQL Server Management Studio (SSMS)**, kết nối vào Server cục bộ.
2. Mở và chạy lần lượt các file script SQL trong thư mục `SQL/` bằng nút **Execute (F5)**.
3. Mở file `DAL/DBConnection.cs` hoặc `App.config` trong Visual Studio và cập nhật tên `Server` / `Data Source` cho khớp với máy cá nhân (ví dụ: `DESKTOP-ABC\SQLEXPRESS` hoặc `.`).

---

### 6. Quy trình nghiệp vụ cần thống nhất

#### Lập hợp đồng & Trả phòng

1. Chọn phòng có trạng thái `Trống` và người thuê tương ứng.
2. Nhập giá thuê thỏa thuận, tiền cọc và thời hạn hợp đồng.
3. Khi lưu hợp đồng mới, hệ thống tự động chuyển trạng thái phòng sang `Đang thuê`.
4. Khi thanh lý hợp đồng, hệ thống tự động trả trạng thái phòng về `Trống`.

#### Chốt điện nước & Xuất hóa đơn

1. Chọn phòng/hợp đồng và nhập chỉ số điện mới, nước mới của tháng (bắt buộc **chỉ số mới >= chỉ số cũ**).
2. Hệ thống tự động lấy đơn giá từ bảng `DichVu`, cộng tiền phòng và phí dịch vụ để xuất hóa đơn ở trạng thái `Chưa thanh toán`.
3. Khi ghi nhận phiếu thu (`ThanhToan`), hệ thống tự động cập nhật trạng thái hóa đơn sang `Đã thanh toán`.

---

### 7. Quy ước Git và GitHub

```text
main
└── develop
    ├── feature/nen-tang
    ├── feature/nghiep-vu
    └── feature/he-thong-thong-ke
```

* `main`: phiên bản ổn định, dùng để bàn giao/demo.
* `develop`: nhánh tích hợp chức năng.
* `feature/...`: nhánh làm việc riêng của từng thành viên.

**Lần đầu lấy project:**

```bash
git clone [https://github.com/](https://github.com/)<username>/QuanLyNhaTroThongMinh.git
cd QuanLyNhaTroThongMinh
```

**Lưu và đẩy code lên nhánh cá nhân:**

```bash
git status
git add .
git commit -m "Add feature description"
git push -u origin feature/ten-nhanh
```

**Quy tắc làm việc nhóm:**

* Không push trực tiếp lên `main`.
* Không tự ý merge khi chưa review.
* Không cùng sửa một Form hoặc một file cấu hình nếu chưa trao đổi.
* Không commit thư mục build (`bin/`, `obj/`, `.vs/`).

---

### 8. Quy ước code

* Dùng `PascalCase` cho class, method, property: `PhongTroBLL`, `GetAll()`, `MaPhong`.
* Tên lớp tầng nghiệp vụ kết thúc bằng `BLL`: `PhongTroBLL`.
* Tên lớp truy cập dữ liệu kết thúc bằng `DAL`: `PhongTroDAL`.
* Tên lớp dữ liệu kết thúc bằng `DTO`: `PhongTroDTO`.
* Dùng **parameterized query (`SqlParameter`)**, không nối chuỗi trực tiếp để tạo câu SQL từ dữ liệu người dùng.
* Kiểm tra dữ liệu đầu vào và hiển thị thông báo lỗi rõ ràng.

---

### 9. Checklist trước khi hoàn thành

**Môi trường & Database:**

* Cả 3 máy cài Visual Studio 2022 (workload *.NET desktop development*) và SQL Server / SSMS.
* Clone được repository và mở được Solution.
* Chạy thành công script tạo database `QuanLyNhaTroThongMinh` và dữ liệu mẫu.
* Cập nhật đúng `Server` / `Data Source` trong `DAL/DBConnection.cs` hoặc `App.config` và kết nối thành công.

**Chức năng & Tích hợp:**

* Đăng nhập đúng/sai và phân quyền theo vai trò (`Admin` / `NhanVien`).
* CRUD Khu trọ, Phòng trọ, Người thuê và kiểm tra trùng CCCD.
* Lập/thanh lý hợp đồng tự động cập nhật trạng thái phòng.
* Chốt chỉ số điện nước chặn nhập chỉ số mới nhỏ hơn chỉ số cũ.
* Xuất hóa đơn, ghi nhận thanh toán và thống kê doanh thu/công nợ chính xác.
* Tất cả Form mở được từ `frmMain`, không có lỗi build.

---

### 10. Hướng dẫn chạy dự án

1. Cài **Visual Studio 2022** và workload **.NET desktop development**.
2. Cài **Microsoft SQL Server** và **SQL Server Management Studio (SSMS)**.
3. Clone repository về máy.
4. Chạy các file SQL trong thư mục `SQL/` bằng SSMS.
5. Mở file `.sln` bằng Visual Studio.
6. Sửa tên `Server` trong `DAL/DBConnection.cs` hoặc `App.config` cho khớp với máy cá nhân.
7. Chuột phải vào project `GUI` → chọn **Set as Startup Project**.
8. Build Solution (`Ctrl + Shift + B`) và nhấn `F5` để chạy ứng dụng.

#### Tài khoản đăng nhập mẫu

| Tên đăng nhập | Mật khẩu | Vai trò | Quyền hạn |
| :--- | :--- | :--- | :--- |
| `admin` | *Theo script SQL* | `Admin` (Chủ trọ) | Toàn quyền quản trị hệ thống |
| `nhanvien` | *Theo script SQL* | `NhanVien` | Quản lý vận hành theo phân quyền |                                  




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


 *Hình 4: Giao diện chức năng Quản lý Phòng trọ (`frmPhongTro`)*

---

### 5. Quản lý Người thuê (`frmNguoiThue`)
Lưu trữ và tra cứu hồ sơ cư dân gồm họ tên, số CCCD (tự động kiểm tra không trùng lặp), số điện thoại, quê quán, ngày vào ở, phòng đang cư trú và trạng thái lưu trú.

<img width="1513" height="857" alt="image" src="https://github.com/user-attachments/assets/08b17d69-3e91-48f6-abef-2e166202d0a9" />


*Hình 5: Giao diện chức năng Quản lý Người thuê (`frmNguoiThue`)*

---

### 6. Quản lý Hợp đồng thuê phòng (`frmHopDong`)
Cho phép lập hợp đồng mới (tự động cập nhật trạng thái phòng sang `Đang thuê`), theo dõi tiền cọc, giá thuê thỏa thuận, thời hạn hợp đồng và thực hiện thanh lý hợp đồng (tự động trả phòng về trạng thái `Trống`).

<img width="1512" height="857" alt="image" src="https://github.com/user-attachments/assets/5391df56-1ffa-4a33-8a33-ced84c7da9ff" />


 *Hình 6: Giao diện chức năng Quản lý Hợp đồng thuê phòng (`frmHopDong`)*

---

### 7. Quản lý Điện, Nước & Dịch vụ (`frmDienNuocDichVu`)
Thiết lập bảng đơn giá các dịch vụ (điện, nước, wifi, vệ sinh...) và chốt chỉ số công tơ điện, đồng hồ nước hàng tháng cho từng phòng (tự động kiểm tra chỉ số mới >= chỉ số cũ).

<img width="1508" height="853" alt="image" src="https://github.com/user-attachments/assets/d72a9c7a-33a7-432f-9b97-b666726113e4" />


> *Hình 7: Giao diện chức năng Quản lý Điện, Nước và Dịch vụ (`frmDienNuocDichVu`)*

---

### 8. Quản lý Hóa đơn hàng tháng (`frmHoaDon`)
Tự động truy xuất giá thuê hợp đồng, tính toán lượng điện nước tiêu thụ nhân với đơn giá hiện hành và cộng phí dịch vụ cố định để phát hành hóa đơn chi tiết theo từng tháng/năm.

<img width="1512" height="851" alt="image" src="https://github.com/user-attachments/assets/2c3a8077-7c5c-44cc-bd61-5db57f559b13" />


 *Hình 8: Giao diện chức năng Quản lý Hóa đơn hàng tháng (`frmHoaDon`)*

---

### 9. Thanh toán & Thống kê doanh thu (`frmThanhToanThongKe`)
Ghi nhận phiếu thu tiền mặt hoặc chuyển khoản cho các hóa đơn chưa thanh toán (tự động đổi trạng thái sang `Đã thanh toán`), đồng thời lọc số liệu theo thời gian để thống kê tổng doanh thu thực thu và công nợ tồn đọng.

<img width="1498" height="848" alt="image" src="https://github.com/user-attachments/assets/5b424dc7-cfaa-4426-97b7-ec2f0a55783f" />

<img width="1495" height="852" alt="image" src="https://github.com/user-attachments/assets/cede6adb-d0a6-47c9-bcf8-9ac792199a83" />

 *Hình 9: Giao diện chức năng Thanh toán & Thống kê doanh thu (`frmThanhToanThongKe`),*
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
