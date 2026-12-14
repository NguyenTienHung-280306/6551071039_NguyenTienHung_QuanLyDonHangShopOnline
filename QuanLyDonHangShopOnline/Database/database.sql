IF DB_ID(N'QuanLyDonHangShopOnline') IS NULL
    CREATE DATABASE QuanLyDonHangShopOnline;
GO

USE QuanLyDonHangShopOnline;
GO

/* ---------- Xóa bảng cũ (con trước, cha sau) ---------- */
IF OBJECT_ID(N'dbo.ChiTietDon', N'U') IS NOT NULL DROP TABLE dbo.ChiTietDon;
IF OBJECT_ID(N'dbo.DonHang',    N'U') IS NOT NULL DROP TABLE dbo.DonHang;
IF OBJECT_ID(N'dbo.SanPham',    N'U') IS NOT NULL DROP TABLE dbo.SanPham;
GO

/* ---------- Bảng SẢN PHẨM ---------- */
CREATE TABLE dbo.SanPham
(
    MaSP     INT IDENTITY(1,1) NOT NULL,
    TenSP    NVARCHAR(200)     NOT NULL,
    DanhMuc  NVARCHAR(100)     NOT NULL CONSTRAINT DF_SanPham_DanhMuc DEFAULT (N''),
    DonGia   DECIMAL(18,0)     NOT NULL,
    TonKho   INT               NOT NULL CONSTRAINT DF_SanPham_TonKho DEFAULT (0),

    CONSTRAINT PK_SanPham         PRIMARY KEY (MaSP),
    CONSTRAINT CK_SanPham_DonGia  CHECK (DonGia > 0),
    CONSTRAINT CK_SanPham_TonKho  CHECK (TonKho >= 0)
);
GO

/* ---------- Bảng ĐƠN HÀNG ---------- */
CREATE TABLE dbo.DonHang
(
    MaDon      INT IDENTITY(1,1) NOT NULL,
    NgayDat    DATETIME2(0)      NOT NULL CONSTRAINT DF_DonHang_NgayDat   DEFAULT (SYSDATETIME()),
    TenKhach   NVARCHAR(100)     NOT NULL,
    SDT        VARCHAR(15)       NOT NULL,
    DiaChi     NVARCHAR(250)     NOT NULL CONSTRAINT DF_DonHang_DiaChi    DEFAULT (N''),
    TrangThai  NVARCHAR(30)      NOT NULL CONSTRAINT DF_DonHang_TrangThai DEFAULT (N'Chờ xác nhận'),

    CONSTRAINT PK_DonHang           PRIMARY KEY (MaDon),
    CONSTRAINT CK_DonHang_TrangThai CHECK (TrangThai IN (N'Chờ xác nhận', N'Đang giao', N'Hoàn thành', N'Đã hủy'))
);
GO

/* ---------- Bảng CHI TIẾT ĐƠN ----------
   TenSP, DonGia lưu lại giá trị tại thời điểm đặt hàng
   (để sau này đổi giá sản phẩm không làm sai đơn cũ).
   TongTien của đơn = SUM(DonGia * SoLuong), tính khi truy vấn.        */
CREATE TABLE dbo.ChiTietDon
(
    MaDon     INT           NOT NULL,
    MaSP      INT           NOT NULL,
    TenSP     NVARCHAR(200) NOT NULL,
    DonGia    DECIMAL(18,0) NOT NULL,
    SoLuong   INT           NOT NULL,

    CONSTRAINT PK_ChiTietDon          PRIMARY KEY (MaDon, MaSP),
    CONSTRAINT FK_ChiTietDon_DonHang  FOREIGN KEY (MaDon) REFERENCES dbo.DonHang(MaDon) ON DELETE CASCADE,
    CONSTRAINT FK_ChiTietDon_SanPham  FOREIGN KEY (MaSP)  REFERENCES dbo.SanPham(MaSP),
    CONSTRAINT CK_ChiTietDon_DonGia   CHECK (DonGia > 0),
    CONSTRAINT CK_ChiTietDon_SoLuong  CHECK (SoLuong > 0)
);
GO

/* ---------- Chỉ mục phục vụ tìm kiếm / lọc ---------- */
CREATE INDEX IX_DonHang_TrangThai ON dbo.DonHang (TrangThai);
CREATE INDEX IX_DonHang_NgayDat   ON dbo.DonHang (NgayDat DESC);
CREATE INDEX IX_DonHang_SDT       ON dbo.DonHang (SDT);
GO

/* ---------- Dữ liệu mẫu ---------- */
INSERT INTO dbo.SanPham (TenSP, DanhMuc, DonGia, TonKho) VALUES
(N'Áo thun basic',      N'Thời trang', 150000,  50),
(N'Quần jean nam',      N'Thời trang', 320000,  30),
(N'Tai nghe Bluetooth', N'Phụ kiện',   450000,  20),
(N'Ốp lưng iPhone',     N'Phụ kiện',    90000, 100),
(N'Balo laptop',        N'Túi xách',   380000,  15);
GO

INSERT INTO dbo.DonHang (NgayDat, TenKhach, SDT, DiaChi, TrangThai) VALUES
(DATEADD(DAY, -2, SYSDATETIME()), N'Nguyễn Văn An',  '0901234567', N'Quận 1, TP.HCM',    N'Hoàn thành'),
(DATEADD(DAY, -1, SYSDATETIME()), N'Trần Thị Bình',  '0912345678', N'Thủ Đức, TP.HCM',   N'Đang giao');
GO

INSERT INTO dbo.ChiTietDon (MaDon, MaSP, TenSP, DonGia, SoLuong) VALUES
(1, 1, N'Áo thun basic',      150000, 2),
(2, 3, N'Tai nghe Bluetooth', 450000, 1),
(2, 4, N'Ốp lưng iPhone',      90000, 2);
GO

/* ---------- Kiểm tra nhanh ---------- */
SELECT * FROM dbo.SanPham;

SELECT d.MaDon, d.NgayDat, d.TenKhach, d.SDT, d.TrangThai,
       TongTien = SUM(c.DonGia * c.SoLuong)
FROM dbo.DonHang d
JOIN dbo.ChiTietDon c ON c.MaDon = d.MaDon
GROUP BY d.MaDon, d.NgayDat, d.TenKhach, d.SDT, d.TrangThai
ORDER BY d.NgayDat DESC;
GO
