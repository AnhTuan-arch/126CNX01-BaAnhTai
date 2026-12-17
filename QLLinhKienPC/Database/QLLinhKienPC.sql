USE master;
GO

IF DB_ID('QLLinhKienPC') IS NOT NULL
BEGIN
    ALTER DATABASE QLLinhKienPC SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE QLLinhKienPC;
END
GO

CREATE DATABASE QLLinhKienPC;
GO

USE QLLinhKienPC;
GO

-- 1. Bảng Loại Linh Kiện (8 nhóm phần cứng PC)
CREATE TABLE LoaiLinhKien (
    MaLoai   VARCHAR(10)    NOT NULL PRIMARY KEY,
    TenLoai  NVARCHAR(100)  NOT NULL,
    MoTa     NVARCHAR(250)  NULL
);

-- 2. Bảng Linh Kiện PC
CREATE TABLE LinhKien (
    MaLK        VARCHAR(10)    NOT NULL PRIMARY KEY,
    TenLK       NVARCHAR(200)  NOT NULL,
    MaLoai      VARCHAR(10)    NOT NULL,
    HangSX      NVARCHAR(100)  NOT NULL,
    ThongSo     NVARCHAR(250)  NOT NULL,
    BaoHanh     INT            NOT NULL DEFAULT 36,
    SoLuongTon  INT            NOT NULL DEFAULT 0 CHECK (SoLuongTon >= 0),
    DonGia      DECIMAL(18,0)  NOT NULL CHECK (DonGia >= 0),
    CONSTRAINT FK_LinhKien_Loai FOREIGN KEY (MaLoai) REFERENCES LoaiLinhKien(MaLoai)
);

-- 3. Bảng Nhà Cung Cấp
CREATE TABLE NhaCungCap (
    MaNCC    VARCHAR(10)    NOT NULL PRIMARY KEY,
    TenNCC   NVARCHAR(150)  NOT NULL,
    DiaChi   NVARCHAR(200)  NOT NULL,
    SDT      VARCHAR(15)    NOT NULL,
    Email    VARCHAR(100)   NULL
);

-- 4. Bảng Nhân Viên
CREATE TABLE NhanVien (
    MaNV      VARCHAR(10)    NOT NULL PRIMARY KEY,
    HoTen     NVARCHAR(100)  NOT NULL,
    GioiTinh  NVARCHAR(10)   NOT NULL,
    DiaChi    NVARCHAR(200)  NOT NULL,
    SDTNV     VARCHAR(15)    NOT NULL,
    ChucVu    NVARCHAR(50)   NOT NULL
);

-- 5. Bảng Khách Hàng
CREATE TABLE KhachHang (
    MaKH    VARCHAR(10)    NOT NULL PRIMARY KEY,
    HoTen   NVARCHAR(100)  NOT NULL,
    SDT     VARCHAR(15)    NOT NULL,
    Email   VARCHAR(100)   NULL,
    DiaChi  NVARCHAR(200)  NOT NULL
);

-- 6. Bảng Tài Khoản (1: Quản lý/Admin, 2: Nhân viên, 3: Khách hàng)
CREATE TABLE TaiKhoan (
    TenDangNhap  VARCHAR(50)   NOT NULL PRIMARY KEY,
    MatKhau      VARCHAR(100)  NOT NULL,
    Quyen        INT           NOT NULL CHECK (Quyen IN (1, 2, 3)),
    MaNV         VARCHAR(10)   NULL,
    MaKH         VARCHAR(10)   NULL,
    TrangThai    NVARCHAR(30)  NOT NULL DEFAULT N'Hoạt động',
    CONSTRAINT FK_TaiKhoan_NhanVien  FOREIGN KEY (MaNV) REFERENCES NhanVien(MaNV),
    CONSTRAINT FK_TaiKhoan_KhachHang FOREIGN KEY (MaKH) REFERENCES KhachHang(MaKH)
);

-- 7. Bảng Phiếu Nhập Kho
CREATE TABLE PhieuNhap (
    MaPN          VARCHAR(10)    NOT NULL PRIMARY KEY,
    MaNCC         VARCHAR(10)    NOT NULL,
    MaNV          VARCHAR(10)    NOT NULL,
    NgayNhap      DATETIME       NOT NULL DEFAULT GETDATE(),
    TongTienNhap  DECIMAL(18,0)  NOT NULL DEFAULT 0,
    GhiChu        NVARCHAR(250)  NULL,
    CONSTRAINT FK_PhieuNhap_NCC      FOREIGN KEY (MaNCC) REFERENCES NhaCungCap(MaNCC),
    CONSTRAINT FK_PhieuNhap_NhanVien FOREIGN KEY (MaNV)  REFERENCES NhanVien(MaNV)
);

-- 8. Bảng Chi Tiết Phiếu Nhập
CREATE TABLE CTPhieuNhap (
    MaPN        VARCHAR(10)    NOT NULL,
    MaLK        VARCHAR(10)    NOT NULL,
    SLNhap      INT            NOT NULL CHECK (SLNhap > 0),
    DonGiaNhap  DECIMAL(18,0)  NOT NULL CHECK (DonGiaNhap >= 0),
    ThanhTien   DECIMAL(18,0)  NOT NULL,
    CONSTRAINT PK_CTPhieuNhap PRIMARY KEY (MaPN, MaLK),
    CONSTRAINT FK_CTPN_PhieuNhap FOREIGN KEY (MaPN) REFERENCES PhieuNhap(MaPN) ON DELETE CASCADE,
    CONSTRAINT FK_CTPN_LinhKien  FOREIGN KEY (MaLK) REFERENCES LinhKien(MaLK)
);

-- 9. Bảng Hóa Đơn / Đơn Đặt Hàng
CREATE TABLE HoaDon (
    MaHD       VARCHAR(10)    NOT NULL PRIMARY KEY,
    MaKH       VARCHAR(10)    NOT NULL,
    MaNV       VARCHAR(10)    NULL,
    NgayLap    DATETIME       NOT NULL DEFAULT GETDATE(),
    TongTien   DECIMAL(18,0)  NOT NULL DEFAULT 0,
    TrangThai  NVARCHAR(50)   NOT NULL DEFAULT N'Chờ xác nhận',
    GhiChu     NVARCHAR(250)  NULL,
    CONSTRAINT FK_HoaDon_KhachHang FOREIGN KEY (MaKH) REFERENCES KhachHang(MaKH),
    CONSTRAINT FK_HoaDon_NhanVien  FOREIGN KEY (MaNV) REFERENCES NhanVien(MaNV)
);

-- 10. Bảng Chi Tiết Hóa Đơn
CREATE TABLE CTHoaDon (
    MaHD           VARCHAR(10)    NOT NULL,
    MaLK           VARCHAR(10)    NOT NULL,
    SLMua          INT            NOT NULL CHECK (SLMua > 0),
    DonGia         DECIMAL(18,0)  NOT NULL,
    ThanhTien      DECIMAL(18,0)  NOT NULL,
    SerialBaoHanh  VARCHAR(50)    NULL,
    CONSTRAINT PK_CTHoaDon PRIMARY KEY (MaHD, MaLK),
    CONSTRAINT FK_CTHoaDon_HoaDon   FOREIGN KEY (MaHD) REFERENCES HoaDon(MaHD) ON DELETE CASCADE,
    CONSTRAINT FK_CTHoaDon_LinhKien FOREIGN KEY (MaLK) REFERENCES LinhKien(MaLK)
);
GO

INSERT INTO LoaiLinhKien (MaLoai, TenLoai, MoTa) VALUES
('CPU',    N'Vi xử lý (CPU)',       N'Bộ vi xử lý trung tâm Intel & AMD'),
('MAIN',   N'Bo mạch chủ (Main)',   N'Bo mạch chủ đồng bộ Socket & chuẩn RAM'),
('RAM',    N'Bộ nhớ trong (RAM)',   N'Bộ nhớ RAM DDR4 / DDR5 hiệu năng cao'),
('VGA',    N'Card đồ họa (VGA)',    N'Card màn hình rời NVIDIA GeForce & AMD Radeon'),
('SSD',    N'Ổ cứng SSD',           N'Ổ cứng thể rắn NVMe PCIe Gen4 / Gen5'),
('PSU',    N'Nguồn máy tính (PSU)', N'Bộ nguồn công suất thực chuẩn 80 Plus'),
('CASE',   N'Vỏ máy tính (Case)',   N'Thùng máy ATX / mATX tối ưu luồng gió'),
('COOLER', N'Tản nhiệt CPU',        N'Tản nhiệt khí tháp đôi & Tản nhiệt nước AIO');

INSERT INTO LinhKien (MaLK, TenLK, MaLoai, HangSX, ThongSo, BaoHanh, SoLuongTon, DonGia) VALUES
('LK001', N'Intel Core i5-13400F (10 Nhân 16 Luồng)',            'CPU',    N'Intel',        N'Socket LGA1700 | DDR4/DDR5 | TDP 65W',         36, 25,  4690000),
('LK002', N'Intel Core Ultra 7 265K (20 Nhân 20 Luồng)',         'CPU',    N'Intel',        N'Socket LGA1851 | DDR5 | TDP 125W',             36, 14, 11490000),
('LK003', N'AMD Ryzen 7 9800X3D (8 Nhân 16 Luồng 3D V-Cache)',   'CPU',    N'AMD',          N'Socket AM5 | DDR5 | TDP 120W',                 36, 10, 13690000),
('LK004', N'ASUS TUF Gaming B760M-PLUS WiFi D4',                 'MAIN',   N'ASUS',         N'Socket LGA1700 | DDR4 | mATX',                 36, 20,  3890000),
('LK005', N'GIGABYTE Z890 AORUS ELITE WIFI7',                    'MAIN',   N'GIGABYTE',     N'Socket LGA1851 | DDR5 | ATX',                  36, 12,  7990000),
('LK006', N'MSI MAG B650 Tomahawk WiFi DDR5',                    'MAIN',   N'MSI',          N'Socket AM5 | DDR5 | ATX',                      36, 15,  5990000),
('LK007', N'Kingston Fury Beast 16GB (2x8GB) Bus 3200',          'RAM',    N'Kingston',     N'DDR4 | 3200MHz | CL16',                        36, 40,  1190000),
('LK008', N'Corsair Vengeance RGB 32GB (2x16GB) Bus 6000',       'RAM',    N'Corsair',      N'DDR5 | 6000MHz | Intel XMP / AMD EXPO',        36, 28,  3290000),
('LK009', N'GIGABYTE GeForce RTX 4060 Gaming OC 8GB',            'VGA',    N'GIGABYTE',     N'8GB GDDR6 | Nguồn đề xuất 550W | TDP 115W',    36, 18,  8490000),
('LK010', N'ASUS TUF GeForce RTX 4070 Ti SUPER 16GB',            'VGA',    N'ASUS',         N'16GB GDDR6X | Nguồn đề xuất 750W | TDP 285W',  36,  9, 23490000),
('LK011', N'Samsung 990 PRO 1TB NVMe PCIe Gen4x4',               'SSD',    N'Samsung',      N'M.2 NVMe | Đọc 7450MB/s | Ghi 6900MB/s',       60, 32,  2890000),
('LK012', N'Kingston NV3 500GB M.2 PCIe 4.0',                    'SSD',    N'Kingston',     N'M.2 NVMe | Đọc 5000MB/s | Ghi 3000MB/s',       36, 45,  1090000),
('LK013', N'Corsair CX650 650W 80 Plus Bronze',                  'PSU',    N'Corsair',      N'Công suất 650W | 80 Plus Bronze | ATX',        36, 26,  1490000),
('LK014', N'MSI MAG A850GL PCIE5 850W 80 Plus Gold',             'PSU',    N'MSI',          N'Công suất 850W | ATX 3.0 PCIe 5.0 | Full Mod', 60, 16,  2990000),
('LK015', N'NZXT H6 Flow Panoramic Tempered Glass',              'CASE',   N'NZXT',         N'Mid Tower | Hỗ trợ ATX / mATX | Kính cường lực',24,15,  2790000),
('LK016', N'Thermalright Peerless Assassin 120 SE ARGB',         'COOLER', N'Thermalright', N'Tản khí tháp đôi | LGA1700 / LGA1851 / AM5',   24, 30,   990000),
('LK017', N'AMD Ryzen 5 7600 (6 Nhân 12 Luồng)',                 'CPU',    N'AMD',          N'Socket AM5 | DDR5 | TDP 65W',                  36, 19,  5190000),
('LK018', N'ASRock B760M Pro RS DDR5',                           'MAIN',   N'ASRock',       N'Socket LGA1700 | DDR5 | mATX',                 36, 16,  3490000),
('LK019', N'MSI GeForce RTX 4080 SUPER 16GB Ventus 3X',          'VGA',    N'MSI',          N'16GB GDDR6X | Nguồn đề xuất 850W | TDP 320W',  36,  4, 29990000),
('LK020', N'DeepCool LS720 SE 360mm ARGB Liquid Cooler',         'COOLER', N'DeepCool',     N'Tản nước AIO 360mm | LGA1700 / LGA1851 / AM5', 36, 11,  2390000);

INSERT INTO NhaCungCap (MaNCC, TenNCC, DiaChi, SDT, Email) VALUES
('NCC001', N'Công ty TNHH Phân Phối Synnex FPT',         N'KCN Đà Nẵng, Quận Sơn Trà, Đà Nẵng',         '02363888999', 'sales.dn@synnexfpt.com'),
('NCC002', N'Công ty Cổ phần Tin Học Viễn Sơn',          N'162B Bùi Thị Xuân, Quận 1, TP. Hồ Chí Minh', '02838326090', 'kinhdoanh@microstar.vn'),
('NCC003', N'Công ty Thương mại Quốc tế Thủy Linh',      N'33 Thái Hà, Đống Đa, Hà Nội',                '02435371525', 'contact@thuylinh.vn'),
('NCC004', N'Công ty Cổ phần Thế Giới Số (Digiworld)',   N'195 Nguyễn Văn Trỗi, Phú Nhuận, TP.HCM',     '02839290059', 'partner@dgw.com.vn');

INSERT INTO NhanVien (MaNV, HoTen, GioiTinh, DiaChi, SDTNV, ChucVu) VALUES
('NV001', N'Nguyễn Nhuận Trị',   N'Nam', N'48 Cao Thắng, Hải Châu, Đà Nẵng',     '0853094839', N'Quản lý cửa hàng'),
('NV002', N'Phan Minh Anh Tuấn', N'Nam', N'125 Nguyễn Văn Linh, Thanh Khê, ĐN',  '0905123456', N'Nhân viên bán hàng'),
('NV003', N'Nguyễn Tiến Hoàng',  N'Nam', N'62 Ngô Quyền, Sơn Trà, Đà Nẵng',      '0935654321', N'Nhân viên kỹ thuật & Kho');

INSERT INTO KhachHang (MaKH, HoTen, SDT, Email, DiaChi) VALUES
('KH001', N'Nguyễn Minh Anh', '0912345678', 'minhanh@gmail.com',    N'18 Lê Duẩn, Hải Châu, Đà Nẵng'),
('KH002', N'Trần Quốc Bảo',   '0987654321', 'quocbao.it@gmail.com', N'92 Điện Biên Phủ, Thanh Khê, Đà Nẵng'),
('KH003', N'Lê Thu Hà',       '0905888999', 'thuha.dn@gmail.com',   N'45 Ngũ Hành Sơn, Đà Nẵng'),
('KH004', N'Phạm Hoàng Nam',  '0934777666', 'hoangnam@gmail.com',   N'12 Nguyễn Lương Bằng, Liên Chiểu, Đà Nẵng');

INSERT INTO TaiKhoan (TenDangNhap, MatKhau, Quyen, MaNV, MaKH, TrangThai) VALUES
('admin',    'Abc123', 1, 'NV001', NULL,    N'Hoạt động'),
('nhanvien', 'Nv1234', 2, 'NV002', NULL,    N'Hoạt động'),
('kythuat',  'Kt1234', 2, 'NV003', NULL,    N'Hoạt động'),
('minhanh',  '1234',   3, NULL,    'KH001', N'Hoạt động'),
('quocbao',  '1234',   3, NULL,    'KH002', N'Hoạt động'),
('thuha',    '1234',   3, NULL,    'KH003', N'Hoạt động');

INSERT INTO PhieuNhap (MaPN, MaNCC, MaNV, NgayNhap, TongTienNhap, GhiChu) VALUES
('PN001', 'NCC001', 'NV001', '2026-12-01 08:30:00', 111000000, N'Nhập lô CPU Intel & VGA ASUS chính hãng từ Synnex FPT'),
('PN002', 'NCC002', 'NV003', '2026-12-05 14:00:00',  77500000, N'Nhập lô CPU AMD Ryzen 9800X3D, Main MSI & SSD Samsung từ Viễn Sơn');

INSERT INTO CTPhieuNhap (MaPN, MaLK, SLNhap, DonGiaNhap, ThanhTien) VALUES
('PN001', 'LK001', 10,  3900000,  39000000),
('PN001', 'LK004', 10,  3200000,  32000000),
('PN001', 'LK010',  2, 20000000,  40000000),
('PN002', 'LK003',  5, 11500000,  57500000),
('PN002', 'LK011',  8,  2500000,  20000000);

INSERT INTO HoaDon (MaHD, MaKH, MaNV, NgayLap, TongTien, TrangThai, GhiChu) VALUES
('HD001', 'KH001', 'NV002', '2026-12-10 09:30:00', 19350000, N'Hoàn thành',   N'Khách lắp trọn bộ PC Gaming tầm trung'),
('HD002', 'KH002', 'NV002', '2026-12-14 15:15:00', 26380000, N'Đã xác nhận',  N'Nâng cấp VGA RTX 4070 Ti Super + SSD 1TB'),
('HD003', 'KH003', NULL,    '2026-12-17 19:40:00', 22970000, N'Chờ xác nhận', N'Khách đặt Combo Ryzen 7 9800X3D + Main B650 + RAM DDR5'),
('HD004', 'KH001', NULL,    '2026-12-17 21:10:00',  2890000, N'Chờ xác nhận', N'Khách đặt mua thêm ổ cứng Samsung 990 PRO 1TB');

INSERT INTO CTHoaDon (MaHD, MaLK, SLMua, DonGia, ThanhTien, SerialBaoHanh) VALUES
('HD001', 'LK001', 1,  4690000,  4690000, 'SN-LK001-261201'),
('HD001', 'LK004', 1,  3890000,  3890000, 'SN-LK004-261201'),
('HD001', 'LK007', 1,  1190000,  1190000, 'SN-LK007-261201'),
('HD001', 'LK009', 1,  8490000,  8490000, 'SN-LK009-261201'),
('HD001', 'LK012', 1,  1090000,  1090000, 'SN-LK012-261201'),
('HD002', 'LK010', 1, 23490000, 23490000, 'SN-LK010-261202'),
('HD002', 'LK011', 1,  2890000,  2890000, 'SN-LK011-261202'),
('HD003', 'LK003', 1, 13690000, 13690000, NULL),
('HD003', 'LK006', 1,  5990000,  5990000, NULL),
('HD003', 'LK008', 1,  3290000,  3290000, NULL),
('HD004', 'LK011', 1,  2890000,  2890000, NULL);
GO
