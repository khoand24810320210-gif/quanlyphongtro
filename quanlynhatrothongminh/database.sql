CREATE DATABASE QuanLyNhaTroThongMinh;
GO
USE QuanLyNhaTroThongMinh;
GO

CREATE TABLE KhuTro (
    MaKhuTro INT IDENTITY(1,1) PRIMARY KEY,
    TenKhuTro NVARCHAR(100) NOT NULL,
    DiaChi NVARCHAR(255) NOT NULL,
    SoTang INT NOT NULL DEFAULT 1,
    TrangThai NVARCHAR(30) NOT NULL DEFAULT N'HoatDong',
    GhiChu NVARCHAR(255) NULL
);

CREATE TABLE PhongTro (
    MaPhong INT IDENTITY(1,1) PRIMARY KEY,
    MaKhuTro INT NOT NULL,
    TenPhong NVARCHAR(50) NOT NULL,
    DienTich FLOAT NOT NULL,
    GiaThue DECIMAL(18,0) NOT NULL,
    SoNguoiToiDa INT NOT NULL DEFAULT 2,
    TrangThai NVARCHAR(30) NOT NULL DEFAULT N'Trong',
    CONSTRAINT FK_PhongTro_KhuTro FOREIGN KEY (MaKhuTro) REFERENCES KhuTro(MaKhuTro)
);

CREATE TABLE NguoiThue (
    MaNguoiThue INT IDENTITY(1,1) PRIMARY KEY,
    MaPhong INT NULL,
    HoTen NVARCHAR(100) NOT NULL,
    CCCD VARCHAR(20) NOT NULL UNIQUE,
    SoDienThoai VARCHAR(20) NOT NULL,
    QueQuan NVARCHAR(200) NULL,
    NgayVaoO DATE NULL,
    TrangThai NVARCHAR(30) NOT NULL DEFAULT N'DangO',
    CONSTRAINT FK_NguoiThue_PhongTro FOREIGN KEY (MaPhong) REFERENCES PhongTro(MaPhong)
);

CREATE TABLE HopDong (
    MaHopDong INT IDENTITY(1,1) PRIMARY KEY,
    MaPhong INT NOT NULL,
    MaNguoiThue INT NOT NULL,
    NgayBatDau DATE NOT NULL,
    NgayKetThuc DATE NOT NULL,
    TienCoc DECIMAL(18,0) NOT NULL DEFAULT 0,
    GiaThueThoaThuan DECIMAL(18,0) NOT NULL,
    TrangThai NVARCHAR(30) NOT NULL DEFAULT N'DangHieuLuc',
    CONSTRAINT FK_HopDong_PhongTro FOREIGN KEY (MaPhong) REFERENCES PhongTro(MaPhong),
    CONSTRAINT FK_HopDong_NguoiThue FOREIGN KEY (MaNguoiThue) REFERENCES NguoiThue(MaNguoiThue)
);

CREATE TABLE DichVu (
    MaDichVu INT IDENTITY(1,1) PRIMARY KEY,
    TenDichVu NVARCHAR(100) NOT NULL,
    DonGia DECIMAL(18,0) NOT NULL,
    DonViTinh NVARCHAR(30) NOT NULL
);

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
    TrangThai NVARCHAR(30) NOT NULL DEFAULT N'ChuaThanhToan',
    CONSTRAINT FK_HoaDon_HopDong FOREIGN KEY (MaHopDong) REFERENCES HopDong(MaHopDong)
);

CREATE TABLE TaiKhoan (
    MaTaiKhoan INT IDENTITY(1,1) PRIMARY KEY,
    TenDangNhap VARCHAR(50) NOT NULL UNIQUE,
    MatKhau VARCHAR(100) NOT NULL,
    HoTen NVARCHAR(100) NOT NULL,
    VaiTro NVARCHAR(30) NOT NULL DEFAULT N'NhanVien',
    TrangThai BIT NOT NULL DEFAULT 1
);

CREATE TABLE ThanhToan (
    MaThanhToan INT IDENTITY(1,1) PRIMARY KEY,
    MaHoaDon INT NOT NULL,
    NgayThanhToan DATETIME NOT NULL DEFAULT GETDATE(),
    SoTien DECIMAL(18,0) NOT NULL,
    HinhThuc NVARCHAR(50) NOT NULL DEFAULT N'Tiền mặt',
    NguoiThu NVARCHAR(100) NULL,
    GhiChu NVARCHAR(255) NULL,
    CONSTRAINT FK_ThanhToan_HoaDon FOREIGN KEY (MaHoaDon) REFERENCES HoaDon(MaHoaDon)
);
GO

INSERT INTO KhuTro (TenKhuTro, DiaChi, SoTang, GhiChu)
VALUES (N'Khu Tro Tay Mo 1', N'Tay Mo, Nam Tu Liem, Ha Noi', 5, N'Gan duong lon');

INSERT INTO PhongTro (MaKhuTro, TenPhong, DienTich, GiaThue, SoNguoiToiDa, TrangThai)
VALUES 
(1, N'P101', 25, 3500000, 2, N'Trong'),
(1, N'P102', 30, 4200000, 3, N'Trong');

INSERT INTO NguoiThue (MaPhong, HoTen, CCCD, SoDienThoai, QueQuan, NgayVaoO, TrangThai)
VALUES (NULL, N'Nguyen Van A', '001206000001', '0912345678', N'Ha Noi', NULL, N'DangO');

INSERT INTO DichVu (TenDichVu, DonGia, DonViTinh) VALUES
(N'Điện sinh hoạt', 3500, N'kWh'),
(N'Nước sinh hoạt', 20000, N'Khối'),
(N'Internet Wifi', 100000, N'Phòng/Tháng'),
(N'Vệ sinh & Rác', 30000, N'Phòng/Tháng');

INSERT INTO TaiKhoan (TenDangNhap, MatKhau, HoTen, VaiTro, TrangThai)
VALUES 
('admin', '123456', N'Chủ trọ (Admin)', N'Admin', 1),
('nhanvien', '123456', N'Nhân viên quản lý', N'NhanVien', 1);
GO