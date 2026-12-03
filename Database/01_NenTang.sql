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
    TrangThai NVARCHAR(30) NOT NULL DEFAULT N'Trong', -- Trong, DangThue, BaoTri
    CONSTRAINT FK_PhongTro_KhuTro FOREIGN KEY (MaKhuTro) REFERENCES KhuTro(MaKhuTro)
);

CREATE TABLE NguoiThue (
    MaNguoiThue INT IDENTITY(1,1) PRIMARY KEY,
    MaPhong INT NULL, -- NULL neu chua xep phong
    HoTen NVARCHAR(100) NOT NULL,
    CCCD VARCHAR(20) NOT NULL UNIQUE,
    SoDienThoai VARCHAR(20) NOT NULL,
    QueQuan NVARCHAR(200) NULL,
    NgayVaoO DATE NULL,
    TrangThai NVARCHAR(30) NOT NULL DEFAULT N'DangO', -- DangO, DaTraPhong
    CONSTRAINT FK_NguoiThue_PhongTro FOREIGN KEY (MaPhong) REFERENCES PhongTro(MaPhong)
);
GO

USE QuanLyNhaTroThongMinh;
GO

CREATE TABLE TaiKhoan (
    MaTaiKhoan INT IDENTITY(1,1) PRIMARY KEY,
    TenDangNhap VARCHAR(50) NOT NULL UNIQUE,
    MatKhau VARCHAR(100) NOT NULL,
    HoTen NVARCHAR(100) NOT NULL,
    VaiTro NVARCHAR(30) NOT NULL DEFAULT N'NhanVien', -- Admin, NhanVien
    TrangThai BIT NOT NULL DEFAULT 1 -- 1: HoatDong, 0: Khoa
);
GO

CREATE TABLE ThanhToan (
    MaThanhToan INT IDENTITY(1,1) PRIMARY KEY,
    MaHoaDon INT NOT NULL,
    NgayThanhToan DATETIME NOT NULL DEFAULT GETDATE(),
    SoTien DECIMAL(18,0) NOT NULL,
    HinhThuc NVARCHAR(50) NOT NULL DEFAULT N'Tiền mặt', -- Tiền mặt, Chuyển khoản
    NguoiThu NVARCHAR(100) NULL,
    GhiChu NVARCHAR(255) NULL,
    CONSTRAINT FK_ThanhToan_HoaDon FOREIGN KEY (MaHoaDon) REFERENCES HoaDon(MaHoaDon)
);
GO

INSERT INTO TaiKhoan (TenDangNhap, MatKhau, HoTen, VaiTro, TrangThai)
VALUES 
('admin', '123456', N'Chủ trọ (Admin)', N'Admin', 1),
('nhanvien', '123456', N'Nhân viên quản lý', N'NhanVien', 1);
GO

INSERT INTO KhuTro (TenKhuTro, DiaChi, SoTang, GhiChu)
VALUES (N'Khu Tro Tay Mo 1', N'Tay Mo, Nam Tu Liem, Ha Noi', 5, N'Gan duong lon');

INSERT INTO PhongTro (MaKhuTro, TenPhong, DienTich, GiaThue, SoNguoiToiDa, TrangThai)
VALUES 
(1, N'P101', 25, 3500000, 2, N'Trong'),
(1, N'P102', 30, 4200000, 3, N'Trong');

INSERT INTO NguoiThue (MaPhong, HoTen, CCCD, SoDienThoai, QueQuan, NgayVaoO, TrangThai)
VALUES (NULL, N'Nguyen Van A', '001206000001', '0912345678', N'Ha Noi', NULL, N'DangO');
GO