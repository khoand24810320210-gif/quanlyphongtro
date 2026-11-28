USE QuanLyNhaTroThongMinh;
GO

-- 1. Bảng Hợp đồng thuê phòng (Chức năng 4)
CREATE TABLE HopDong (
    MaHopDong INT IDENTITY(1,1) PRIMARY KEY,
    MaPhong INT NOT NULL,
    MaNguoiThue INT NOT NULL,
    NgayBatDau DATE NOT NULL,
    NgayKetThuc DATE NOT NULL,
    TienCoc DECIMAL(18,0) NOT NULL DEFAULT 0,
    GiaThueThoaThuan DECIMAL(18,0) NOT NULL,
    TrangThai NVARCHAR(30) NOT NULL DEFAULT N'DangHieuLuc', -- DangHieuLuc, DaThanhLy
    CONSTRAINT FK_HopDong_PhongTro FOREIGN KEY (MaPhong) REFERENCES PhongTro(MaPhong),
    CONSTRAINT FK_HopDong_NguoiThue FOREIGN KEY (MaNguoiThue) REFERENCES NguoiThue(MaNguoiThue)
);
GO

-- 2. Bảng Danh mục Dịch vụ (Chức năng 5)
CREATE TABLE DichVu (
    MaDichVu INT IDENTITY(1,1) PRIMARY KEY,
    TenDichVu NVARCHAR(100) NOT NULL,
    DonGia DECIMAL(18,0) NOT NULL,
    DonViTinh NVARCHAR(30) NOT NULL
);
GO

-- 3. Bảng Ghi chỉ số điện nước & dịch vụ hàng tháng (Chức năng 5)
CREATE TABLE ChiSoDienNuoc (
    MaChiSo INT IDENTITY(1,1) PRIMARY KEY,
    MaPhong INT NOT NULL,
    Thang INT NOT NULL,
    Nam INT NOT NULL,
    DienCu INT NOT NULL,
    DienMoi INT NOT NULL,
    NuocCu INT NOT NULL,
    NuocMoi INT NOT NULL,
    PhiDichVuKhac DECIMAL(18,0) NOT NULL DEFAULT 0,
    CONSTRAINT FK_ChiSo_PhongTro FOREIGN KEY (MaPhong) REFERENCES PhongTro(MaPhong)
);
GO

-- 4. Bảng Hóa đơn hàng tháng (Chức năng 6)
CREATE TABLE HoaDon (
    MaHoaDon INT IDENTITY(1,1) PRIMARY KEY,
    MaHopDong INT NOT NULL,
    Thang INT NOT NULL,
    Nam INT NOT NULL,
    NgayLap DATE NOT NULL DEFAULT GETDATE(),
    TienPhong DECIMAL(18,0) NOT NULL,
    TienDien DECIMAL(18,0) NOT NULL,
    TienNuoc DECIMAL(18,0) NOT NULL,
    TienDichVu DECIMAL(18,0) NOT NULL,
    TongTien DECIMAL(18,0) NOT NULL,
    TrangThai NVARCHAR(30) NOT NULL DEFAULT N'ChuaThanhToan', -- ChuaThanhToan, DaThanhToan
    CONSTRAINT FK_HoaDon_HopDong FOREIGN KEY (MaHopDong) REFERENCES HopDong(MaHopDong)
);
GO

-- Dữ liệu mẫu cơ bản cho Dịch vụ
INSERT INTO DichVu (TenDichVu, DonGia, DonViTinh) VALUES
(N'Điện sinh hoạt', 3500, N'kWh'),
(N'Nước sinh hoạt', 20000, N'Khối'),
(N'Internet Wifi', 100000, N'Phòng/Tháng'),
(N'Vệ sinh & Rác', 30000, N'Phòng/Tháng');
GO