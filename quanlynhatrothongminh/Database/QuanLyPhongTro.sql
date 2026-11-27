CREATE DATABASE QuanLyPhongTroThongMinh;
GO
USE QuanLyPhongTroThongMinh;
GO

CREATE TABLE PhongTro (
    MaPhong INT IDENTITY(1,1) PRIMARY KEY,
    TenPhong NVARCHAR(50) NOT NULL,
    GiaPhong DECIMAL(18,0) NOT NULL,
    TrangThai NVARCHAR(30) DEFAULT N'Trống'
);