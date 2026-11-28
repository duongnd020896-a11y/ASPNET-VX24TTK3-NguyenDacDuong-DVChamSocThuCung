-- Script khởi tạo Cơ sở dữ liệu: ChamSocThuCungMvc
-- Hệ quản trị: Microsoft SQL Server
-- Quy ước tiền tố: TK_ (tài khoản, hồ sơ), DM_ (danh mục), LH_ (lịch hẹn)

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

IF DB_ID(N'ChamSocThuCungMvc') IS NULL
BEGIN
    CREATE DATABASE ChamSocThuCungMvc;
END
GO

USE ChamSocThuCungMvc;
GO

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

-- 1. Bảng TK_NguoiDung
IF OBJECT_ID(N'dbo.TK_NguoiDung', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.TK_NguoiDung (
        MaNguoiDung INT IDENTITY(1,1) PRIMARY KEY,
        HoTen NVARCHAR(100) NOT NULL,
        Email NVARCHAR(100) NOT NULL UNIQUE,
        SoDienThoai VARCHAR(15) NOT NULL,
        MatKhauHash NVARCHAR(200) NOT NULL,
        VaiTro NVARCHAR(20) NOT NULL CHECK (VaiTro IN (N'QuanTri', N'KhachHang')),
        DiaChi NVARCHAR(250) NULL,
        CauHoiBaoMat NVARCHAR(200) NOT NULL,
        CauTraLoiHash NVARCHAR(200) NOT NULL,
        HoatDong BIT NOT NULL DEFAULT 1,
        NgayTao DATETIME NOT NULL DEFAULT GETDATE()
    );
END
GO

-- 2. Bảng TK_ThuCung
IF OBJECT_ID(N'dbo.TK_ThuCung', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.TK_ThuCung (
        MaThuCung INT IDENTITY(1,1) PRIMARY KEY,
        MaChuNuoi INT NOT NULL REFERENCES dbo.TK_NguoiDung(MaNguoiDung),
        TenThuCung NVARCHAR(50) NOT NULL,
        Loai NVARCHAR(30) NOT NULL,
        Giong NVARCHAR(50) NULL,
        GioiTinh NVARCHAR(10) NULL,
        NgaySinh DATE NULL,
        MauLong NVARCHAR(50) NULL,
        CanNang DECIMAL(5,2) NULL,
        GhiChu NVARCHAR(300) NULL,
        DaXoa BIT NOT NULL DEFAULT 0
    );
END
GO

-- 3. Bảng DM_DichVu
IF OBJECT_ID(N'dbo.DM_DichVu', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.DM_DichVu (
        MaDichVu INT IDENTITY(1,1) PRIMARY KEY,
        TenDichVu NVARCHAR(100) NOT NULL,
        LoaiDichVu NVARCHAR(50) NOT NULL,
        MoTa NVARCHAR(MAX) NULL,
        LoaiThuCungApDung NVARCHAR(20) NOT NULL DEFAULT N'Tất cả'
            CHECK (LoaiThuCungApDung IN (N'Chó', N'Mèo', N'Tất cả')),
        LuuYTruocKhiDat NVARCHAR(300) NULL,
        Gia DECIMAL(12,0) NOT NULL CHECK (Gia >= 0),
        ThoiLuongPhut INT NOT NULL CHECK (ThoiLuongPhut > 0),
        HinhAnh NVARCHAR(250) NULL,
        HoatDong BIT NOT NULL DEFAULT 1
    );
END
GO

-- 4. Bảng DM_NhanVien (hồ sơ, không đăng nhập)
IF OBJECT_ID(N'dbo.DM_NhanVien', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.DM_NhanVien (
        MaNhanVien INT IDENTITY(1,1) PRIMARY KEY,
        HoTen NVARCHAR(100) NOT NULL,
        SoDienThoai VARCHAR(15) NOT NULL,
        ChuyenMon NVARCHAR(100) NOT NULL,
        NamKinhNghiem TINYINT NULL,
        HoatDong BIT NOT NULL DEFAULT 1
    );
END
GO

-- 5. Bảng DM_KhungGio
IF OBJECT_ID(N'dbo.DM_KhungGio', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.DM_KhungGio (
        MaKhungGio INT IDENTITY(1,1) PRIMARY KEY,
        TenKhungGio NVARCHAR(30) NOT NULL,
        GioBatDau TIME(0) NOT NULL,
        GioKetThuc TIME(0) NOT NULL,
        HoatDong BIT NOT NULL DEFAULT 1
    );
END
GO

-- 6. Bảng LH_DonDatLich
IF OBJECT_ID(N'dbo.LH_DonDatLich', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.LH_DonDatLich (
        MaDon INT IDENTITY(1,1) PRIMARY KEY,
        MaKhachHang INT NOT NULL REFERENCES dbo.TK_NguoiDung(MaNguoiDung),
        MaThuCung INT NOT NULL REFERENCES dbo.TK_ThuCung(MaThuCung),
        MaNhanVien INT NOT NULL REFERENCES dbo.DM_NhanVien(MaNhanVien),
        MaKhungGio INT NOT NULL REFERENCES dbo.DM_KhungGio(MaKhungGio),
        NgayHen DATE NOT NULL,
        DiaChiThucHien NVARCHAR(250) NOT NULL,
        SoDienThoaiLienHe VARCHAR(15) NOT NULL,
        GhiChu NVARCHAR(300) NULL,
        TongTien DECIMAL(12,0) NOT NULL,
        TrangThai TINYINT NOT NULL DEFAULT 0 CHECK (TrangThai BETWEEN 0 AND 3),
        LyDoHuy NVARCHAR(250) NULL,
        NgayTao DATETIME NOT NULL DEFAULT GETDATE()
    );
END
GO

-- Một nhân viên chỉ có 1 đơn "đang hiệu lực" trong mỗi ngày + khung giờ
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UX_LH_DonDatLich_NhanVien_Ngay_KhungGio' AND object_id = OBJECT_ID(N'dbo.LH_DonDatLich'))
BEGIN
    CREATE UNIQUE INDEX UX_LH_DonDatLich_NhanVien_Ngay_KhungGio
    ON dbo.LH_DonDatLich(MaNhanVien, NgayHen, MaKhungGio)
    WHERE TrangThai IN (0, 1);
END
GO

-- 7. Bảng LH_ChiTietDonDatLich
IF OBJECT_ID(N'dbo.LH_ChiTietDonDatLich', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.LH_ChiTietDonDatLich (
        MaChiTiet INT IDENTITY(1,1) PRIMARY KEY,
        MaDon INT NOT NULL REFERENCES dbo.LH_DonDatLich(MaDon),
        MaDichVu INT NOT NULL REFERENCES dbo.DM_DichVu(MaDichVu),
        DonGia DECIMAL(12,0) NOT NULL,
        ThoiLuongPhut INT NOT NULL
    );
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_LH_DonDatLich_KhachHang' AND object_id = OBJECT_ID(N'dbo.LH_DonDatLich'))
BEGIN
    CREATE INDEX IX_LH_DonDatLich_KhachHang ON dbo.LH_DonDatLich(MaKhachHang);
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_LH_DonDatLich_Ngay_TrangThai' AND object_id = OBJECT_ID(N'dbo.LH_DonDatLich'))
BEGIN
    CREATE INDEX IX_LH_DonDatLich_Ngay_TrangThai ON dbo.LH_DonDatLich(NgayHen, TrangThai);
END
GO

-- Dữ liệu mẫu: 5 khung giờ cố định
IF NOT EXISTS (SELECT 1 FROM dbo.DM_KhungGio)
BEGIN
    INSERT INTO dbo.DM_KhungGio(TenKhungGio, GioBatDau, GioKetThuc) VALUES
    (N'08:00 - 10:00', '08:00', '10:00'),
    (N'10:00 - 12:00', '10:00', '12:00'),
    (N'13:00 - 15:00', '13:00', '15:00'),
    (N'15:00 - 17:00', '15:00', '17:00'),
    (N'17:00 - 19:00', '17:00', '19:00');
END
GO

-- Dữ liệu mẫu: 6 dịch vụ
IF NOT EXISTS (SELECT 1 FROM dbo.DM_DichVu)
BEGIN
    INSERT INTO dbo.DM_DichVu(TenDichVu, LoaiDichVu, MoTa, LoaiThuCungApDung, LuuYTruocKhiDat, Gia, ThoiLuongPhut, HinhAnh) VALUES
    (N'Tắm và sấy lông', N'Tắm', N'Tắm, sấy, chải lông tại nhà bằng sữa tắm chuyên dụng an toàn cho da và lông thú cưng.', N'Tất cả', N'Chuẩn bị khăn tắm và nước ấm nếu có thể', 150000, 60, N'~/Content/patte/img/pricing-1.jpg'),
    (N'Cắt tỉa lông', N'Cắt tỉa', N'Cắt tỉa tạo kiểu theo giống chó, giúp bé gọn gàng, thoáng mát và sạch sẽ.', N'Chó', N'Nên cho chó đi vệ sinh trước khi cắt tỉa', 200000, 90, N'~/Content/patte/img/pricing-2.jpg'),
    (N'Chải lông và gỡ rối cho mèo', N'Cắt tỉa', N'Chải lông, gỡ rối, làm sạch lông rụng nhẹ nhàng giúp mèo không bị căng thẳng.', N'Mèo', N'Giữ mèo trong phòng kín khi nhân viên đến', 120000, 45, N'~/Content/patte/img/pricing-3.jpg'),
    (N'Vệ sinh tai - cắt móng', N'Tắm', N'Vệ sinh tai sạch ráy, cắt và dũa móng an toàn ngay tại nhà.', N'Tất cả', NULL, 80000, 30, N'~/Content/patte/img/pricing-4.jpg'),
    (N'Tiêm phòng tại nhà', N'Y tế', N'Bác sĩ thú y đến tận nhà thăm khám tổng quát và tiêm phòng đúng phác đồ.', N'Tất cả', N'Chuẩn bị sổ tiêm phòng cũ nếu có, thú cưng chưa cho ăn no', 250000, 30, N'~/Content/patte/img/pricing-5.jpg'),
    (N'Trông giữ theo giờ', N'Trông giữ', N'Nhân viên trông giữ, cho ăn, vui chơi và theo dõi sức khỏe thú cưng tại nhà bạn.', N'Tất cả', NULL, 100000, 120, N'~/Content/patte/img/pricing-6.jpg');
END
GO

-- Dữ liệu mẫu: 3 nhân viên
IF NOT EXISTS (SELECT 1 FROM dbo.DM_NhanVien)
BEGIN
    INSERT INTO dbo.DM_NhanVien(HoTen, SoDienThoai, ChuyenMon, NamKinhNghiem) VALUES
    (N'Nguyễn Văn An', '0901000001', N'Grooming (tắm, cắt tỉa)', 4),
    (N'Trần Thị Bình', '0901000002', N'Thú y cơ bản', 6),
    (N'Lê Minh Châu', '0901000003', N'Chăm sóc và trông giữ', 2);
END
GO
-- Tài khoản quản trị và dữ liệu đơn demo được khởi tạo bằng code seed khi ứng dụng chạy (mục 7.4 PRD)
