CREATE DATABASE QuanLyCafeNew
GO
USE QuanLyCafeNew
GO

/* --- Tạo các bảng chính --- */
CREATE TABLE NhanVien
(
	MaNV VARCHAR(32) PRIMARY KEY NOT NULL,
	TenNV NVARCHAR(256) NOT NULL,
	MatKhau NVARCHAR(256),
	SDT VARCHAR(16),
	DiaChi NVARCHAR(256)
	ChucVu NVARCHAR(50)
)
GO
delete NhanVien;
INSERT INTO NhanVien(MaNV, TenNV, MatKhau, ChucVu) VALUES('admin', 'Thanh Trà', 'admin', 'quan_ly')
	select * from NhanVien;

CREATE TABLE Ban
(
	MaBan VARCHAR(32) PRIMARY KEY NOT NULL,
	SucChua INT NOT NULL,
	TrangThai SMALLINT DEFAULT 0 NOT NULL -- 0: Trống, 1: Có khách, 2: Đặt trước
)
GO

CREATE TABLE KhachHang
(
	MaKH VARCHAR(32) PRIMARY KEY NOT NULL,
	TenKH NVARCHAR(256) NOT NULL,
	SDT VARCHAR(16),
	DiaChi NVARCHAR(256),
    DiemTichLuy INT DEFAULT 0 -- Chuyển lên đây
)
GO

CREATE TABLE LoaiDoUong
(
	MaLoai VARCHAR(32) PRIMARY KEY NOT NULL,
	TenLoai NVARCHAR(256) NOT NULL
)
GO

CREATE TABLE DoUong
(
	MaDU VARCHAR(32) PRIMARY KEY NOT NULL,
	TenDU NVARCHAR(256) NOT NULL,
	MaLoai VARCHAR(32) references LoaiDoUong(MaLoai),
	DonGia DECIMAL(18, 2) DEFAULT 0, -- Sửa
	HinhAnh NVARCHAR(512)
)
GO

/* --- Bảng Khuyến Mãi --- */
CREATE TABLE PhieuGiamGia
(
	MaPhieu VARCHAR(32) PRIMARY KEY NOT NULL,
	TenChienDich NVARCHAR(256) NOT NULL,
	LoaiGiamGia INT NOT NULL,                -- 1: Fixed, 2: Percentage
	GiaTriGiam DECIMAL(18, 2) NOT NULL,
	DonHangToiThieu DECIMAL(18, 2) DEFAULT 0,
	GiamToiDa DECIMAL(18, 2),
	NgayBatDau DATETIME NOT NULL,
	NgayKetThuc DATETIME NOT NULL,
	SoLuongToiDa INT,
	SoLuongDaDung INT DEFAULT 0,
	TrangThai BIT DEFAULT 1
)
GO

/* --- Bảng Hóa Đơn (đã thêm các cột khuyến mãi) --- */
CREATE TABLE HoaDon
(
	MaHD VARCHAR(32) PRIMARY KEY NOT NULL,
	NgayLap DATETIME DEFAULT GETDATE(), -- Thêm default
	MaNV VARCHAR(32) references NhanVien(MaNV),
	MaKH VARCHAR(32) references KhachHang(MaKH),
	MaBan VARCHAR(32) references Ban(MaBan),
	
    TamTinh DECIMAL(18, 2) DEFAULT 0, -- Tiền hàng gốc
    MaPhieu VARCHAR(32) REFERENCES PhieuGiamGia(MaPhieu) NULL,
    TienGiamGia DECIMAL(18, 2) DEFAULT 0, -- Tiền giảm từ voucher
    DiemSuDung INT DEFAULT 0, -- Số điểm khách dùng
    TienGiamTuDiem DECIMAL(18, 2) DEFAULT 0, -- (Thêm cột này) Số tiền quy đổi từ điểm
	TongTien DECIMAL(18, 2) DEFAULT 0, -- Tiền cuối cùng (TamTinh - TienGiamGia - TienGiamTuDiem)
    DiemTichLuy INT DEFAULT 0, -- Điểm nhận được từ đơn này

	TrangThai BIT DEFAULT 0 -- 0: Chưa thanh toán, 1: Đã thanh toán
)
GO

/* --- Bảng Chi Tiết Hóa Đơn (Đã sửa) --- */
CREATE TABLE ChiTietHoaDon
(
    -- Sửa lại khóa ngoại, thêm ON DELETE CASCADE
	MaHD VARCHAR(32) references HoaDon(MaHD) ON DELETE CASCADE NOT NULL,
	MaDU VARCHAR(32) references DoUong(MaDU) NOT NULL,
	
    -- Sửa lại kiểu dữ liệu
    SoLuong INT NOT NULL, -- Giả sử bán theo ly/cái
	DonGia DECIMAL(18, 2) NOT NULL,
	ThanhTien DECIMAL(18, 2) NOT NULL,

    -- Thêm Khóa chính tổ hợp
    PRIMARY KEY (MaHD, MaDU)
)
GO

CREATE TABLE PhieuGiamGia_Buy1Get1
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    MaPhieu   VARCHAR(32) NOT NULL 
        REFERENCES PhieuGiamGia(MaPhieu) ON DELETE CASCADE,
    MaDU_Mua  VARCHAR(32) NOT NULL 
        REFERENCES DoUong(MaDU),
    MaDU_Tang VARCHAR(32) NOT NULL 
        REFERENCES DoUong(MaDU)
);
