IF EXISTS (SELECT * FROM sys.databases WHERE name = 'dbQuanLyBanMayTinh')
BEGIN 
    USE master;
    ALTER DATABASE dbQuanLyBanMayTinh SET SINGLE_USER WITH ROLLBACK IMMEDIATE; 
    DROP DATABASE dbQuanLyBanMayTinh;
END;
GO

-- Tạo cơ sở dữ liệu
CREATE DATABASE dbQuanLyBanMayTinh;
GO
USE dbQuanLyBanMayTinh;
GO

-- Thiết lập định dạng ngày dd/MM/yyyy cho toàn bộ session
SET DATEFORMAT DMY;
GO

-- =====================================================
-- BẢNG NHÀ CUNG CẤP
-- =====================================================
CREATE TABLE NhaCungCap (
    MaNCC NCHAR(5) PRIMARY KEY,
    TenNCC NVARCHAR(100) NOT NULL,
    DiaChi NVARCHAR(200),
    SDT NVARCHAR(15),
    Email NVARCHAR(100),
    MoTa NVARCHAR(255)
);
GO

-- =====================================================
-- BẢNG NHÂN VIÊN
-- =====================================================
CREATE TABLE NhanVien (
    MaNhanVien NCHAR(5) PRIMARY KEY,
    TenNhanVien NVARCHAR(50),
    NgaySinh DATE,
    DiaChi NVARCHAR(100),
    SDT NVARCHAR(15),
    Email NVARCHAR(50)
);
GO

-- =====================================================
-- BẢNG MÁY TÍNH
-- =====================================================
CREATE TABLE MayTinh (
    MaMay VARCHAR(5) PRIMARY KEY,
    TenMay NVARCHAR(100),
    CauHinh NVARCHAR(200),
    HangSX NVARCHAR(50),
    DonGia INT,
    SoLuong INT,
    MaNCC NCHAR(5) NOT NULL,
    FOREIGN KEY (MaNCC) REFERENCES NhaCungCap(MaNCC)
);
GO

-- =====================================================
-- BẢNG HÓA ĐƠN
-- =====================================================
CREATE TABLE HoaDon (
    SoHoaDon INT PRIMARY KEY,
	MaMay VARCHAR(5) NOT NULL,
    MaNhanVien NCHAR(5) NOT NULL,
	SoLuong INT NOT NULL DEFAULT 1,
    NgayLap DATE,
    TongTien INT,
    FOREIGN KEY (MaNhanVien) REFERENCES NhanVien(MaNhanVien),
	FOREIGN KEY (MaMay) REFERENCES MayTinh(MaMay)
);
GO

-- =====================================================
-- BẢNG PHIẾU NHẬP
-- =====================================================
CREATE TABLE PhieuNhap (
    MaPhieu INT PRIMARY KEY,
    MaMay VARCHAR(5) NOT NULL,
    MaNhanVien NCHAR(5) NOT NULL,
    SoLuongNhap INT,
    NgayLapPhieu DATE,
    FOREIGN KEY (MaMay) REFERENCES MayTinh(MaMay),
    FOREIGN KEY (MaNhanVien) REFERENCES NhanVien(MaNhanVien)
);
GO

-- =====================================================
-- BẢNG TÀI KHOẢN
-- =====================================================
CREATE TABLE TaiKhoan (
    MaNhanVien NCHAR(5) PRIMARY KEY,
    MatKhau VARCHAR(50),
    Quyen INT
    -- Nếu muốn ràng buộc FK, hãy bỏ comment dòng dưới và đảm bảo NhanVien có MaNhanVien phù hợp
    -- FOREIGN KEY (MaNhanVien) REFERENCES NhanVien(MaNhanVien)
);
GO

-- =====================================================
-- BẢNG CHẤM CÔNG
-- =====================================================
CREATE TABLE ChamCong (
    Id INT PRIMARY KEY,
    MaNhanVien NCHAR(5) NOT NULL,
    Ngay INT CHECK (Ngay BETWEEN 1 AND 31),
    Thang INT CHECK (Thang BETWEEN 1 AND 12),
    Nam INT CHECK (Nam >= 2000),
    FOREIGN KEY (MaNhanVien) REFERENCES NhanVien(MaNhanVien)
);
GO

-- ==========================================
-- Dữ liệu mẫu
-- ==========================================
-- 1️⃣ NhaCungCap
INSERT INTO NhaCungCap (MaNCC, TenNCC, DiaChi, SDT, Email, MoTa)
VALUES
('NCC01', N'Công ty TNHH Dell Việt Nam', N'Hà Nội', '0901123456', 'contact@dell.vn', N'Chuyên cung cấp laptop Dell'),
('NCC02', N'Công ty TNHH Asus Việt Nam', N'TP.HCM', '0902123456', 'info@asus.vn', N'Phân phối laptop Asus'),
('NCC03', N'Công ty TNHH HP Việt Nam', N'Đà Nẵng', '0903123456', 'support@hp.vn', N'Đại lý phân phối chính hãng HP');
GO

-- 2️⃣ NhanVien
-- (Mình đã thêm 1 record 'admin' nếu bạn muốn liên kết tài khoản admin)
INSERT INTO NhanVien (MaNhanVien, TenNhanVien, NgaySinh, DiaChi, SDT, Email)
VALUES
('admin', N'Quản trị viên', '01/01/1990', N'Hà Nội', '0000000000', 'admin@company.vn'),
('NV001', N'Trần Văn Nam', '10/05/1998', N'Hà Nội', '0909988776', 'namtv@company.vn'),
('NV002', N'Nguyễn Thị Hoa', '22/11/2000', N'TP.HCM', '0911223344', 'hoant@company.vn'),
('NV003', N'Lê Văn Dũng', '15/08/1995', N'Đà Nẵng', '0933445566', 'dunglv@company.vn');
GO

-- 3️⃣ TaiKhoan
INSERT INTO TaiKhoan (MaNhanVien, MatKhau, Quyen)
VALUES
('admin', N'admin', 1),
('NV001', N'123456', 1),
('NV002', N'123456', 2),
('NV003', N'123456', 2);
GO

-- 4️⃣ MayTinh
INSERT INTO MayTinh (MaMay, TenMay, CauHinh, HangSX, DonGia, SoLuong, MaNCC)
VALUES
('MT01', N'Dell Inspiron 15', N'i5-1135G7, RAM 8GB, SSD 512GB', N'Dell', 18000000, 10, 'NCC01'),
('MT02', N'Asus Vivobook S14', N'Ryzen 5 5500U, RAM 8GB, SSD 512GB', N'Asus', 16500000, 8, 'NCC02'),
('MT03', N'HP Pavilion 14', N'i7-1165G7, RAM 16GB, SSD 1TB', N'HP', 21000000, 5, 'NCC03');
GO

SET DATEFORMAT DMY;

INSERT INTO HoaDon (SoHoaDon, MaMay, MaNhanVien, NgayLap, SoLuong, TongTien)
VALUES
(1, 'MT01', 'NV001', '10/09/2025', 1, 18000000),
(2, 'MT02', 'NV002', '12/09/2025', 1, 16500000),
(3, 'MT03', 'NV003', '13/09/2025', 1, 21000000),
(4, 'MT01', 'NV001', '18/09/2025', 2, 18000000 * 2),  -- Mua 2 chiếc
(5, 'MT02', 'NV002', '20/09/2025', 3, 16500000 * 3),  -- Mua 3 chiếc
(6, 'MT03', 'NV003', '25/09/2025', 1, 21000000 * 1),  -- Mua 1 chiếc
-- ===== Năm 2024 =====
(7, 'MT01', 'NV001', '05/01/2024', 1, 18000000),
(8, 'MT02', 'NV002', '15/01/2024', 2, 16500000 * 2),
(9, 'MT03', 'NV003', '28/02/2024', 1, 21000000),
(10, 'MT01', 'NV002', '12/03/2024', 3, 18000000 * 3),
(11, 'MT02', 'NV003', '19/03/2024', 1, 16500000),
(12, 'MT03', 'NV001', '30/04/2024', 2, 21000000 * 2),
(13, 'MT01', 'NV003', '10/05/2024', 1, 18000000),
(14, 'MT02', 'NV001', '22/06/2024', 2, 16500000 * 2),
(15, 'MT03', 'NV002', '30/06/2024', 1, 21000000),

-- ===== Năm 2025 =====
(16, 'MT01', 'NV001', '05/01/2025', 2, 18000000 * 2),
(17, 'MT02', 'NV002', '18/02/2025', 1, 16500000),
(18, 'MT03', 'NV003', '10/03/2025', 3, 21000000 * 3),
(19, 'MT01', 'NV002', '21/03/2025', 1, 18000000),
(20, 'MT02', 'NV001', '14/04/2025', 2, 16500000 * 2),
(21, 'MT03', 'NV002', '29/05/2025', 1, 21000000),
(22, 'MT01', 'NV003', '08/06/2025', 2, 18000000 * 2),
(23, 'MT02', 'NV001', '22/07/2025', 1, 16500000),
(24, 'MT03', 'NV003', '30/08/2025', 2, 21000000 * 2),
(25, 'MT01', 'NV003', '03/10/2025', 1, 18000000),
(26, 'MT02', 'NV002', '18/11/2025', 3, 16500000 * 3),
(27, 'MT03', 'NV001', '25/12/2025', 1, 21000000),

-- ===== Năm 2026 =====
(28, 'MT01', 'NV001', '02/01/2025', 1, 18000000),
(29, 'MT02', 'NV002', '17/02/2025', 2, 16500000 * 2),
(30, 'MT03', 'NV003', '05/03/2025', 1, 21000000),
(31, 'MT01', 'NV002', '19/04/2025', 3, 18000000 * 3),
(32, 'MT02', 'NV003', '07/05/2025', 1, 16500000),
(33, 'MT03', 'NV001', '25/06/2025', 2, 21000000 * 2),
(34, 'MT01', 'NV002', '01/08/2025', 1, 18000000),
(35, 'MT02', 'NV001', '11/09/2025', 2, 16500000 * 2),
(36, 'MT03', 'NV003', '23/10/2025', 1, 21000000),
(37, 'MT01', 'NV003', '05/11/2025', 3, 18000000 * 3),
(38, 'MT02', 'NV002', '20/12/2025', 1, 16500000),
(39, 'MT03', 'NV001', '29/12/2025', 2, 21000000 * 2),
-- ===== Năm 2023 =====
(40, 'MT01', 'NV001', '05/01/2023', 1, 18000000),
(41, 'MT02', 'NV002', '18/01/2023', 2, 16500000 * 2),
(42, 'MT03', 'NV003', '29/01/2023', 1, 21000000),

(43, 'MT01', 'NV002', '12/02/2023', 3, 18000000 * 3),
(44, 'MT02', 'NV003', '20/02/2023', 1, 16500000),
(45, 'MT03', 'NV001', '28/02/2023', 2, 21000000 * 2),

(46, 'MT01', 'NV003', '07/03/2023', 1, 18000000),
(47, 'MT02', 'NV001', '21/03/2023', 2, 16500000 * 2),
(48, 'MT03', 'NV002', '30/03/2023', 1, 21000000),

(49, 'MT01', 'NV001', '15/04/2023', 2, 18000000 * 2),
(50, 'MT02', 'NV002', '25/04/2023', 1, 16500000),

(51, 'MT03', 'NV003', '10/05/2023', 3, 21000000 * 3),
(52, 'MT01', 'NV002', '22/05/2023', 1, 18000000),

(53, 'MT02', 'NV001', '08/06/2023', 2, 16500000 * 2),
(54, 'MT03', 'NV003', '28/06/2023', 1, 21000000),

(55, 'MT01', 'NV003', '05/07/2023', 1, 18000000),
(56, 'MT02', 'NV002', '19/07/2023', 3, 16500000 * 3),

(57, 'MT03', 'NV001', '09/08/2023', 2, 21000000 * 2),
(58, 'MT01', 'NV001', '26/08/2023', 1, 18000000),

(59, 'MT02', 'NV003', '03/09/2023', 2, 16500000 * 2),
(60, 'MT03', 'NV002', '17/09/2023', 1, 21000000),

(61, 'MT01', 'NV001', '05/10/2023', 3, 18000000 * 3),
(62, 'MT02', 'NV002', '22/10/2023', 1, 16500000),

(63, 'MT03', 'NV003', '07/11/2023', 2, 21000000 * 2),
(64, 'MT01', 'NV002', '28/11/2023', 1, 18000000),

(65, 'MT02', 'NV003', '04/12/2023', 3, 16500000 * 3),
(66, 'MT03', 'NV001', '20/12/2023', 1, 21000000);
GO

SET DATEFORMAT DMY
INSERT INTO PhieuNhap (MaPhieu, MaMay, MaNhanVien, SoLuongNhap, NgayLapPhieu)
VALUES
(1001, 'MT01', 'NV001', 5, '15/09/2025'),
(1002, 'MT02', 'NV002', 3, '20/09/2025'),
(1003, 'MT03', 'NV003', 2, '25/09/2025');
GO

-- 8️⃣ ChamCong
INSERT INTO ChamCong (Id, MaNhanVien, Ngay, Thang, Nam)
VALUES
(1, 'NV001', 30, 9, 2025),
(2, 'NV002', 30, 9, 2025),
(3, 'NV003', 30, 9, 2025),
(4, 'NV001', 1, 10, 2025),
(5, 'NV002', 1, 10, 2025);
GO

-- Kiểm tra dữ liệu (hiển thị ngày theo dd/MM/yyyy khi cần)
SELECT * FROM NhaCungCap; 
SELECT * FROM NhanVien; 
SELECT * FROM MayTinh; 
SELECT * FROM HoaDon; 
SELECT * FROM PhieuNhap; 
SELECT * FROM ChamCong;
GO
