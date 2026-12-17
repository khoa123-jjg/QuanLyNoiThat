/*=====================================================================
  DATABASE: QuanLyNoiThat
  SQL Server 2016 SP1+
  SQL la nguon du lieu chinh; XML dung de kiem tra, nhap va xuat.

  LUU Y AN TOAN:
  - Script nay danh cho LAN CAI DAT DAU tren database chua ton tai.
  - Neu QuanLyNoiThat da ton tai, script se DUNG, khong xoa/ghi de du lieu.
  - Hay backup database cu, sau do doi ten hoac xoa database cu bang SSMS
    neu ban muon cai dat sach theo script nay.
  - Mat khau mau giu dung XML cu (123456) de tuong thich demo; khi dua vao
    su dung that phai doi sang password hash.
=====================================================================*/
CREATE DATABASE QuanLyNoiThat COLLATE Vietnamese_100_CI_AS;
GO
USE QuanLyNoiThat;
GO
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
SET XACT_ABORT ON;
GO

BEGIN TRANSACTION;

/* 1. VAI TRO, TAI KHOAN */
CREATE TABLE dbo.VaiTro
(
    MaVaiTro NVARCHAR(30) NOT NULL CONSTRAINT PK_VaiTro PRIMARY KEY,
    TenVaiTro NVARCHAR(60) NOT NULL,
    MoTa NVARCHAR(250) NULL
);

CREATE TABLE dbo.TaiKhoan
(
    MaTK NVARCHAR(20) NOT NULL CONSTRAINT PK_TaiKhoan PRIMARY KEY,
    TenDangNhap NVARCHAR(100) NOT NULL,
    MatKhau NVARCHAR(255) NOT NULL,
    HoTen NVARCHAR(150) NOT NULL,
    MaVaiTro NVARCHAR(30) NOT NULL,
    TrangThai BIT NOT NULL CONSTRAINT DF_TaiKhoan_TrangThai DEFAULT (1),
    NgayTao DATETIME2(0) NOT NULL CONSTRAINT DF_TaiKhoan_NgayTao DEFAULT (SYSDATETIME()),
    CONSTRAINT UQ_TaiKhoan_TenDangNhap UNIQUE (TenDangNhap),
    CONSTRAINT FK_TaiKhoan_VaiTro FOREIGN KEY (MaVaiTro) REFERENCES dbo.VaiTro(MaVaiTro)
);

/* 2. DANH MUC, NHA CUNG CAP */
CREATE TABLE dbo.DanhMuc
(
    MaDM NVARCHAR(20) NOT NULL CONSTRAINT PK_DanhMuc PRIMARY KEY,
    TenDM NVARCHAR(150) NOT NULL,
    MoTa NVARCHAR(500) NULL,
    TrangThai BIT NOT NULL CONSTRAINT DF_DanhMuc_TrangThai DEFAULT (1)
);

CREATE TABLE dbo.NhaCungCap
(
    MaNCC NVARCHAR(20) NOT NULL CONSTRAINT PK_NhaCungCap PRIMARY KEY,
    TenNCC NVARCHAR(200) NOT NULL,
    SoDienThoai NVARCHAR(20) NULL,
    DiaChi NVARCHAR(300) NULL,
    Email NVARCHAR(150) NULL,
    TrangThai BIT NOT NULL CONSTRAINT DF_NhaCungCap_TrangThai DEFAULT (1)
);

/* 3. SAN PHAM: SoLuongTon chi luu tai day de tranh ton kho bi nhan doi. */
CREATE TABLE dbo.SanPham
(
    MaSP NVARCHAR(20) NOT NULL CONSTRAINT PK_SanPham PRIMARY KEY,
    TenSP NVARCHAR(200) NOT NULL,
    MaDM NVARCHAR(20) NOT NULL,
    MaNCC NVARCHAR(20) NULL,
    ChatLieu NVARCHAR(200) NULL,
    KichThuoc NVARCHAR(100) NULL,
    MauSac NVARCHAR(100) NULL,
    GiaNhap DECIMAL(18,2) NOT NULL CONSTRAINT DF_SanPham_GiaNhap DEFAULT (0),
    GiaBan DECIMAL(18,2) NOT NULL,
    SoLuongTon INT NOT NULL CONSTRAINT DF_SanPham_SoLuongTon DEFAULT (0),
    DonViTinh NVARCHAR(30) NOT NULL,
    HinhAnh NVARCHAR(500) NULL,
    MoTa NVARCHAR(MAX) NULL,
    TrangThai BIT NOT NULL CONSTRAINT DF_SanPham_TrangThai DEFAULT (1),
    NgayTao DATETIME2(0) NOT NULL CONSTRAINT DF_SanPham_NgayTao DEFAULT (SYSDATETIME()),
    NgayCapNhat DATETIME2(0) NULL,
    CONSTRAINT FK_SanPham_DanhMuc FOREIGN KEY (MaDM) REFERENCES dbo.DanhMuc(MaDM),
    CONSTRAINT FK_SanPham_NhaCungCap FOREIGN KEY (MaNCC) REFERENCES dbo.NhaCungCap(MaNCC),
    CONSTRAINT CK_SanPham_GiaNhap CHECK (GiaNhap >= 0),
    CONSTRAINT CK_SanPham_GiaBan CHECK (GiaBan >= 0),
    CONSTRAINT CK_SanPham_SoLuongTon CHECK (SoLuongTon >= 0)
);

/* 4. DIA CHI, GIO HANG CUA KHACH */
CREATE TABLE dbo.DiaChi
(
    MaDiaChi BIGINT IDENTITY(1,1) NOT NULL CONSTRAINT PK_DiaChi PRIMARY KEY,
    MaTK NVARCHAR(20) NOT NULL,
    TenNguoiNhan NVARCHAR(150) NOT NULL,
    SoDienThoai NVARCHAR(20) NOT NULL,
    DiaChiChiTiet NVARCHAR(500) NOT NULL,
    LaMacDinh BIT NOT NULL CONSTRAINT DF_DiaChi_MacDinh DEFAULT (0),
    CONSTRAINT FK_DiaChi_TaiKhoan FOREIGN KEY (MaTK) REFERENCES dbo.TaiKhoan(MaTK)
);

CREATE TABLE dbo.GioHang
(
    MaGioHang BIGINT IDENTITY(1,1) NOT NULL CONSTRAINT PK_GioHang PRIMARY KEY,
    MaTK NVARCHAR(20) NOT NULL,
    NgayTao DATETIME2(0) NOT NULL CONSTRAINT DF_GioHang_NgayTao DEFAULT (SYSDATETIME()),
    NgayCapNhat DATETIME2(0) NULL,
    CONSTRAINT FK_GioHang_TaiKhoan FOREIGN KEY (MaTK) REFERENCES dbo.TaiKhoan(MaTK)
);

CREATE TABLE dbo.ChiTietGioHang
(
    MaChiTietGioHang BIGINT IDENTITY(1,1) NOT NULL CONSTRAINT PK_ChiTietGioHang PRIMARY KEY,
    MaGioHang BIGINT NOT NULL,
    MaSP NVARCHAR(20) NOT NULL,
    SoLuong INT NOT NULL,
    CONSTRAINT FK_CTGioHang_GioHang FOREIGN KEY (MaGioHang) REFERENCES dbo.GioHang(MaGioHang) ON DELETE CASCADE,
    CONSTRAINT FK_CTGioHang_SanPham FOREIGN KEY (MaSP) REFERENCES dbo.SanPham(MaSP),
    CONSTRAINT UQ_CTGioHang_GioHang_SanPham UNIQUE (MaGioHang, MaSP),
    CONSTRAINT CK_CTGioHang_SoLuong CHECK (SoLuong > 0)
);

/* 5. DON HANG, CHI TIET, LICH SU */
CREATE TABLE dbo.DonHang
(
    MaDH NVARCHAR(20) NOT NULL CONSTRAINT PK_DonHang PRIMARY KEY,
    NgayDat DATETIME2(0) NOT NULL,
    TenKhachHang NVARCHAR(150) NOT NULL,
    SoDienThoai NVARCHAR(20) NOT NULL,
    DiaChiGiao NVARCHAR(500) NOT NULL,
    MaTK NVARCHAR(20) NULL,
    TrangThai NVARCHAR(30) NOT NULL,
    TongTien DECIMAL(18,2) NOT NULL,
    PhuongThucThanhToan NVARCHAR(30) NULL,
    GhiChu NVARCHAR(500) NULL,
    CONSTRAINT FK_DonHang_TaiKhoan FOREIGN KEY (MaTK) REFERENCES dbo.TaiKhoan(MaTK),
    CONSTRAINT CK_DonHang_TongTien CHECK (TongTien >= 0),
    CONSTRAINT CK_DonHang_TrangThai CHECK (TrangThai IN (N'ChoXacNhan',N'DaXacNhan',N'DangChuanBi',N'DaXuatKho',N'HoanThanh',N'DaHuy',N'TuChoi'))
);

CREATE TABLE dbo.ChiTietDonHang
(
    MaChiTietDH BIGINT IDENTITY(1,1) NOT NULL CONSTRAINT PK_ChiTietDonHang PRIMARY KEY,
    MaDH NVARCHAR(20) NOT NULL,
    MaSP NVARCHAR(20) NOT NULL,
    SoLuong INT NOT NULL,
    DonGiaBan DECIMAL(18,2) NOT NULL,
    ThanhTien AS CONVERT(DECIMAL(18,2), SoLuong * DonGiaBan) PERSISTED,
    CONSTRAINT FK_CTDH_DonHang FOREIGN KEY (MaDH) REFERENCES dbo.DonHang(MaDH) ON DELETE CASCADE,
    CONSTRAINT FK_CTDH_SanPham FOREIGN KEY (MaSP) REFERENCES dbo.SanPham(MaSP),
    CONSTRAINT UQ_CTDH_DonHang_SanPham UNIQUE (MaDH, MaSP),
    CONSTRAINT CK_CTDH_SoLuong CHECK (SoLuong > 0),
    CONSTRAINT CK_CTDH_DonGia CHECK (DonGiaBan >= 0)
);

CREATE TABLE dbo.LichSuTrangThaiDonHang
(
    MaLichSu BIGINT IDENTITY(1,1) NOT NULL CONSTRAINT PK_LichSuTrangThaiDonHang PRIMARY KEY,
    MaDH NVARCHAR(20) NOT NULL,
    TrangThaiCu NVARCHAR(30) NULL,
    TrangThaiMoi NVARCHAR(30) NOT NULL,
    MaTKThucHien NVARCHAR(20) NULL,
    ThoiGian DATETIME2(0) NOT NULL CONSTRAINT DF_LichSuDH_ThoiGian DEFAULT (SYSDATETIME()),
    GhiChu NVARCHAR(500) NULL,
    CONSTRAINT FK_LichSuDH_DonHang FOREIGN KEY (MaDH) REFERENCES dbo.DonHang(MaDH) ON DELETE CASCADE,
    CONSTRAINT FK_LichSuDH_TaiKhoan FOREIGN KEY (MaTKThucHien) REFERENCES dbo.TaiKhoan(MaTK)
);

/* 6. KHO, NHAN VIEN KHO, PHIEU NHAP/XUAT, LICH SU TON */
CREATE TABLE dbo.Kho
(
    MaKho NVARCHAR(20) NOT NULL CONSTRAINT PK_Kho PRIMARY KEY,
    TenKho NVARCHAR(150) NOT NULL,
    DiaChi NVARCHAR(300) NULL,
    SoDienThoai NVARCHAR(20) NULL,
    TrangThai BIT NOT NULL CONSTRAINT DF_Kho_TrangThai DEFAULT (1)
);

CREATE TABLE dbo.NhanVienKho
(
    MaTK NVARCHAR(20) NOT NULL CONSTRAINT PK_NhanVienKho PRIMARY KEY,
    MaNhanVien NVARCHAR(20) NOT NULL,
    MaKho NVARCHAR(20) NULL,
    ChucVu NVARCHAR(80) NULL,
    NgayVaoLam DATE NULL,
    CONSTRAINT FK_NhanVienKho_TaiKhoan FOREIGN KEY (MaTK) REFERENCES dbo.TaiKhoan(MaTK),
    CONSTRAINT FK_NhanVienKho_Kho FOREIGN KEY (MaKho) REFERENCES dbo.Kho(MaKho),
    CONSTRAINT UQ_NhanVienKho_MaNhanVien UNIQUE (MaNhanVien)
);

CREATE TABLE dbo.PhieuNhap
(
    MaPN NVARCHAR(20) NOT NULL CONSTRAINT PK_PhieuNhap PRIMARY KEY,
    NgayNhap DATETIME2(0) NOT NULL,
    MaNCC NVARCHAR(20) NOT NULL,
    MaTK NVARCHAR(20) NULL,
    MaKho NVARCHAR(20) NULL,
    TongTien DECIMAL(18,2) NOT NULL,
    TrangThai NVARCHAR(20) NOT NULL CONSTRAINT DF_PhieuNhap_TrangThai DEFAULT (N'HoanThanh'),
    CONSTRAINT FK_PhieuNhap_NhaCungCap FOREIGN KEY (MaNCC) REFERENCES dbo.NhaCungCap(MaNCC),
    CONSTRAINT FK_PhieuNhap_TaiKhoan FOREIGN KEY (MaTK) REFERENCES dbo.TaiKhoan(MaTK),
    CONSTRAINT FK_PhieuNhap_Kho FOREIGN KEY (MaKho) REFERENCES dbo.Kho(MaKho),
    CONSTRAINT CK_PhieuNhap_TongTien CHECK (TongTien >= 0),
    CONSTRAINT CK_PhieuNhap_TrangThai CHECK (TrangThai IN (N'Nhap',N'HoanThanh',N'Huy'))
);

CREATE TABLE dbo.ChiTietPhieuNhap
(
    MaChiTietPN BIGINT IDENTITY(1,1) NOT NULL CONSTRAINT PK_ChiTietPhieuNhap PRIMARY KEY,
    MaPN NVARCHAR(20) NOT NULL,
    MaSP NVARCHAR(20) NOT NULL,
    SoLuong INT NOT NULL,
    DonGiaNhap DECIMAL(18,2) NOT NULL,
    ThanhTien AS CONVERT(DECIMAL(18,2), SoLuong * DonGiaNhap) PERSISTED,
    CONSTRAINT FK_CTPN_PhieuNhap FOREIGN KEY (MaPN) REFERENCES dbo.PhieuNhap(MaPN) ON DELETE CASCADE,
    CONSTRAINT FK_CTPN_SanPham FOREIGN KEY (MaSP) REFERENCES dbo.SanPham(MaSP),
    CONSTRAINT UQ_CTPN_PhieuNhap_SanPham UNIQUE (MaPN, MaSP),
    CONSTRAINT CK_CTPN_SoLuong CHECK (SoLuong > 0),
    CONSTRAINT CK_CTPN_DonGia CHECK (DonGiaNhap >= 0)
);

CREATE TABLE dbo.PhieuXuat
(
    MaPX NVARCHAR(20) NOT NULL CONSTRAINT PK_PhieuXuat PRIMARY KEY,
    NgayXuat DATETIME2(0) NOT NULL,
    MaDH NVARCHAR(20) NULL,
    MaKho NVARCHAR(20) NULL,
    MaTK NVARCHAR(20) NULL,
    TrangThai NVARCHAR(20) NOT NULL CONSTRAINT DF_PhieuXuat_TrangThai DEFAULT (N'Lap'),
    CONSTRAINT FK_PhieuXuat_DonHang FOREIGN KEY (MaDH) REFERENCES dbo.DonHang(MaDH),
    CONSTRAINT FK_PhieuXuat_Kho FOREIGN KEY (MaKho) REFERENCES dbo.Kho(MaKho),
    CONSTRAINT FK_PhieuXuat_TaiKhoan FOREIGN KEY (MaTK) REFERENCES dbo.TaiKhoan(MaTK),
    CONSTRAINT CK_PhieuXuat_TrangThai CHECK (TrangThai IN (N'Lap',N'HoanThanh',N'Huy'))
);

CREATE TABLE dbo.ChiTietPhieuXuat
(
    MaChiTietPX BIGINT IDENTITY(1,1) NOT NULL CONSTRAINT PK_ChiTietPhieuXuat PRIMARY KEY,
    MaPX NVARCHAR(20) NOT NULL,
    MaSP NVARCHAR(20) NOT NULL,
    SoLuong INT NOT NULL,
    CONSTRAINT FK_CTPX_PhieuXuat FOREIGN KEY (MaPX) REFERENCES dbo.PhieuXuat(MaPX) ON DELETE CASCADE,
    CONSTRAINT FK_CTPX_SanPham FOREIGN KEY (MaSP) REFERENCES dbo.SanPham(MaSP),
    CONSTRAINT UQ_CTPX_PhieuXuat_SanPham UNIQUE (MaPX, MaSP),
    CONSTRAINT CK_CTPX_SoLuong CHECK (SoLuong > 0)
);

CREATE TABLE dbo.LichSuTonKho
(
    MaLichSu BIGINT IDENTITY(1,1) NOT NULL CONSTRAINT PK_LichSuTonKho PRIMARY KEY,
    MaSP NVARCHAR(20) NOT NULL,
    MaTK NVARCHAR(20) NULL,
    LoaiGiaoDich NVARCHAR(20) NOT NULL,
    SoLuongThayDoi INT NOT NULL,
    MaThamChieu NVARCHAR(20) NULL,
    ThoiGian DATETIME2(0) NOT NULL CONSTRAINT DF_LichSuTonKho_ThoiGian DEFAULT (SYSDATETIME()),
    GhiChu NVARCHAR(500) NULL,
    CONSTRAINT FK_LichSuTonKho_SanPham FOREIGN KEY (MaSP) REFERENCES dbo.SanPham(MaSP),
    CONSTRAINT FK_LichSuTonKho_TaiKhoan FOREIGN KEY (MaTK) REFERENCES dbo.TaiKhoan(MaTK),
    CONSTRAINT CK_LichSuTonKho_Loai CHECK (LoaiGiaoDich IN (N'Nhap',N'Xuat',N'DieuChinh',N'TraHang')),
    CONSTRAINT CK_LichSuTonKho_SoLuong CHECK (SoLuongThayDoi <> 0)
);

/* 7. NHAT KY KIEM TRA/NHAP/XUAT XML */
CREATE TABLE dbo.NhatKyXML
(
    MaNhatKy BIGINT IDENTITY(1,1) NOT NULL CONSTRAINT PK_NhatKyXML PRIMARY KEY,
    TenTep NVARCHAR(260) NOT NULL,
    LoaiDuLieu NVARCHAR(50) NOT NULL,
    ThaoTac NVARCHAR(20) NOT NULL,
    KetQua NVARCHAR(20) NOT NULL,
    ThongBao NVARCHAR(MAX) NULL,
    MaTKThucHien NVARCHAR(20) NULL,
    ThoiGian DATETIME2(0) NOT NULL CONSTRAINT DF_NhatKyXML_ThoiGian DEFAULT (SYSDATETIME()),
    CONSTRAINT FK_NhatKyXML_TaiKhoan FOREIGN KEY (MaTKThucHien) REFERENCES dbo.TaiKhoan(MaTK),
    CONSTRAINT CK_NhatKyXML_ThaoTac CHECK (ThaoTac IN (N'KiemTra',N'Nhap',N'Xuat')),
    CONSTRAINT CK_NhatKyXML_KetQua CHECK (KetQua IN (N'ThanhCong',N'ThatBai',N'CanhBao'))
);

/* 8. INDEX */
CREATE INDEX IX_SanPham_TenSP ON dbo.SanPham(TenSP);
CREATE INDEX IX_SanPham_MaDM ON dbo.SanPham(MaDM);
CREATE INDEX IX_SanPham_MaNCC ON dbo.SanPham(MaNCC);
CREATE INDEX IX_DonHang_NgayDat_TrangThai ON dbo.DonHang(NgayDat DESC, TrangThai);
CREATE INDEX IX_DonHang_MaTK ON dbo.DonHang(MaTK);
CREATE INDEX IX_PhieuNhap_NgayNhap ON dbo.PhieuNhap(NgayNhap DESC);
CREATE INDEX IX_LichSuTonKho_MaSP_ThoiGian ON dbo.LichSuTonKho(MaSP, ThoiGian DESC);

/* 9. DU LIEU MAU - giu nguyen ma va gia tri tu cac XML ban cung cap */
INSERT dbo.VaiTro(MaVaiTro, TenVaiTro, MoTa) VALUES
(N'Admin',N'Admin',N'Quan tri toan bo he thong'),
(N'KhachHang',N'Khach hang',N'Mua sam va quan ly don hang ca nhan'),
(N'NhanVien',N'Nhan vien kho',N'Nhan vien kho; giu ma vai tro NhanVien tu XML');

INSERT dbo.TaiKhoan(MaTK,TenDangNhap,MatKhau,HoTen,MaVaiTro,TrangThai) VALUES
(N'TK001',N'admin',N'123456',N'Phạm Nhật Khoa',N'Admin',1),
(N'TK002',N'nhanvien01',N'123456',N'Phạm Nhật Khoa',N'NhanVien',1);

INSERT dbo.DanhMuc(MaDM,TenDM,MoTa) VALUES
(N'DM001',N'Nội thất phòng khách',N'Sofa, bàn trà, kệ tivi và tủ trang trí phòng khách'),
(N'DM002',N'Nội thất phòng ngủ',N'Giường ngủ, tủ quần áo, bàn trang điểm và tab đầu giường'),
(N'DM003',N'Nội thất phòng ăn',N'Bàn ăn, ghế ăn và tủ bếp'),
(N'DM004',N'Nội thất văn phòng',N'Bàn làm việc, ghế xoay văn phòng và tủ hồ sơ');

INSERT dbo.NhaCungCap(MaNCC,TenNCC,SoDienThoai,DiaChi,Email) VALUES
(N'NCC001',N'Công ty Gỗ Trường Thành',N'02838112233',N'123 Đường Số 7, KCN Tân Bình, TP.HCM',N'lienhe@gotruongthanh.vn'),
(N'NCC002',N'Nội thất Hòa Phát Miền Nam',N'02839445566',N'456 Quốc lộ 1A, Quận 12, TP.HCM',N'kinhdoanh@hoaphatmn.vn'),
(N'NCC003',N'Xưởng Mộc An Gia',N'0909887766',N'78 Lê Văn Việt, TP. Thủ Đức, TP.HCM',N'angia.moc@gmail.com');

INSERT dbo.SanPham(MaSP,TenSP,MaDM,MaNCC,ChatLieu,KichThuoc,MauSac,GiaNhap,GiaBan,SoLuongTon,DonViTinh,HinhAnh) VALUES
(N'SP001',N'Sofa Gỗ Sồi 3 Chỗ',N'DM001',N'NCC001',N'Gỗ sồi tự nhiên',N'220x85x75 cm',N'Nâu tự nhiên',8500000,12000000,10,N'Bộ',N'Images/sofa_go_soi.jpg'),
(N'SP002',N'Bàn Trà Mặt Đá Marble',N'DM001',N'NCC003',N'Đá nhân tạo, khung sắt sơn tĩnh điện',N'120x60x45 cm',N'Trắng vân mây',2200000,3500000,15,N'Cái',N'Images/ban_tra_da.jpg'),
(N'SP003',N'Giường Ngủ Gỗ Xoan Đào 1m8',N'DM002',N'NCC001',N'Gỗ xoan đào',N'200x180x105 cm',N'Nâu cánh gián',6800000,9500000,8,N'Cái',N'Images/giuong_xoan_dao.jpg'),
(N'SP004',N'Bộ Bàn Ăn 6 Ghế Gỗ Cao Su',N'DM003',N'NCC003',N'Gỗ cao su tự nhiên',N'160x80x75 cm',N'Vàng gỗ sáng',5200000,7800000,6,N'Bộ',N'Images/bo_ban_an_6_ghe.jpg'),
(N'SP005',N'Bàn Làm Việc Chân Sắt Chữ U',N'DM004',N'NCC002',N'Gỗ MDF phủ Melamine, sắt sơn tĩnh điện',N'120x60x75 cm',N'Vàng sồi',950000,1650000,20,N'Cái',N'Images/ban_lam_viec_u.jpg');

/* Kho mau va nhan vien kho. TK002 duoc giu nguyen theo XML. */
INSERT dbo.Kho(MaKho,TenKho,DiaChi,SoDienThoai)
VALUES(N'KHO001',N'Kho chính',N'Chưa cập nhật',NULL);

INSERT dbo.NhanVienKho(MaTK,MaNhanVien,MaKho,ChucVu,NgayVaoLam)
VALUES(N'TK002',N'NVK001',N'KHO001',N'Nhân viên kho',CONVERT(date,'2026-12-01'));

/* Phieu nhap mau la du lieu lich su: khong cong them 10 vao ton SP001,
   vi SoLuongTon trong SanPham.xml da la so ton hien tai (tong 59). */
INSERT dbo.PhieuNhap(MaPN,NgayNhap,MaNCC,MaTK,MaKho,TongTien,TrangThai)
VALUES(N'PN001','2026-12-10T09:00:00',N'NCC001',N'TK001',N'KHO001',85000000,N'HoanThanh');

INSERT dbo.ChiTietPhieuNhap(MaPN,MaSP,SoLuong,DonGiaNhap)
VALUES(N'PN001',N'SP001',10,8500000);

/* DonHang.xml gan DH001 voi TK002; giu nguyen lien ket va thong tin snapshot. */
INSERT dbo.DonHang(MaDH,NgayDat,TenKhachHang,SoDienThoai,DiaChiGiao,MaTK,TrangThai,TongTien)
VALUES(N'DH001','2026-12-12T15:30:00',N'Lê Minh Tuấn',N'0912345678',N'25 Nguyễn Thị Minh Khai, Quận 1, TP.HCM',N'TK002',N'HoanThanh',15500000);

INSERT dbo.ChiTietDonHang(MaDH,MaSP,SoLuong,DonGiaBan) VALUES
(N'DH001',N'SP001',1,12000000),
(N'DH001',N'SP002',1,3500000);

INSERT dbo.LichSuTrangThaiDonHang(MaDH,TrangThaiCu,TrangThaiMoi,MaTKThucHien,GhiChu)
VALUES(N'DH001',NULL,N'HoanThanh',N'TK001',N'Dữ liệu đơn hàng mẫu được nhập từ XML.');

COMMIT TRANSACTION;
GO

/* 10. VIEW DASHBOARD VA NGHIEP VU */
CREATE VIEW dbo.vw_TongQuanHeThong
AS
SELECT
    (SELECT COUNT(*) FROM dbo.SanPham WHERE TrangThai=1) AS TongSoSanPham,
    (SELECT COUNT(*) FROM dbo.DanhMuc WHERE TrangThai=1) AS TongSoDanhMuc,
    (SELECT COUNT(*) FROM dbo.NhaCungCap WHERE TrangThai=1) AS TongSoNhaCungCap,
    (SELECT COALESCE(SUM(SoLuongTon),0) FROM dbo.SanPham WHERE TrangThai=1) AS TongSoLuongTonKho;
GO

CREATE VIEW dbo.vw_SanPhamSapHet
AS
SELECT MaSP,TenSP,ChatLieu,GiaBan,SoLuongTon,DonViTinh
FROM dbo.SanPham
WHERE SoLuongTon<=10 AND TrangThai=1;
GO

CREATE VIEW dbo.vw_ChiTietDonHang
AS
SELECT d.MaDH,d.NgayDat,d.TenKhachHang,d.SoDienThoai,d.DiaChiGiao,d.TrangThai,d.TongTien,
       c.MaSP,s.TenSP,c.SoLuong,c.DonGiaBan,c.ThanhTien
FROM dbo.DonHang AS d
INNER JOIN dbo.ChiTietDonHang AS c ON c.MaDH=d.MaDH
INNER JOIN dbo.SanPham AS s ON s.MaSP=c.MaSP;
GO

CREATE VIEW dbo.vw_PhieuNhapChiTiet
AS
SELECT pn.MaPN,pn.NgayNhap,ncc.MaNCC,ncc.TenNCC,pn.MaTK,pn.TongTien,pn.TrangThai,
       ct.MaSP,sp.TenSP,ct.SoLuong,ct.DonGiaNhap,ct.ThanhTien
FROM dbo.PhieuNhap AS pn
INNER JOIN dbo.NhaCungCap AS ncc ON ncc.MaNCC=pn.MaNCC
INNER JOIN dbo.ChiTietPhieuNhap AS ct ON ct.MaPN=pn.MaPN
INNER JOIN dbo.SanPham AS sp ON sp.MaSP=ct.MaSP;
GO

/* 11. KIEM TRA TINH NHAT QUAN SAU KHI IMPORT XML.
   Kiem tra cau truc/kiểu dữ liệu XML gốc bang XSD trong ung dung C#;
   procedure nay kiem tra cac quan he sau khi du lieu vao SQL. */
CREATE PROCEDURE dbo.sp_KiemTraTinhNhatQuanDuLieu
AS
BEGIN
    SET NOCOUNT ON;

    SELECT N'Sản phẩm không có danh mục hợp lệ' AS Loi, p.MaSP AS MaBanGhi
    FROM dbo.SanPham AS p
    LEFT JOIN dbo.DanhMuc AS d ON d.MaDM=p.MaDM
    WHERE d.MaDM IS NULL

    UNION ALL

    SELECT N'Sản phẩm không có nhà cung cấp hợp lệ', p.MaSP
    FROM dbo.SanPham AS p
    LEFT JOIN dbo.NhaCungCap AS n ON n.MaNCC=p.MaNCC
    WHERE p.MaNCC IS NOT NULL AND n.MaNCC IS NULL

    UNION ALL

    SELECT N'Chi tiết đơn hàng không có sản phẩm hợp lệ', CONVERT(NVARCHAR(20),ct.MaChiTietDH)
    FROM dbo.ChiTietDonHang AS ct
    LEFT JOIN dbo.SanPham AS p ON p.MaSP=ct.MaSP
    WHERE p.MaSP IS NULL

    UNION ALL

    SELECT N'Chi tiết phiếu nhập không có sản phẩm hợp lệ', CONVERT(NVARCHAR(20),ct.MaChiTietPN)
    FROM dbo.ChiTietPhieuNhap AS ct
    LEFT JOIN dbo.SanPham AS p ON p.MaSP=ct.MaSP
    WHERE p.MaSP IS NULL;
END;
GO

/* 12. CAC TRUY VAN KIEM TRA SAU KHI CAI DAT */
SELECT * FROM dbo.vw_TongQuanHeThong;
SELECT * FROM dbo.vw_SanPhamSapHet ORDER BY MaSP;
SELECT MaDM,TenDM FROM dbo.DanhMuc ORDER BY MaDM;
SELECT MaNCC,TenNCC FROM dbo.NhaCungCap ORDER BY MaNCC;
SELECT MaTK,TenDangNhap,HoTen,MaVaiTro,TrangThai FROM dbo.TaiKhoan ORDER BY MaTK;
SELECT MaDH,NgayDat,TrangThai,TongTien FROM dbo.DonHang;
SELECT MaPN,NgayNhap,TongTien,TrangThai FROM dbo.PhieuNhap;
EXEC dbo.sp_KiemTraTinhNhatQuanDuLieu;
GO
PRINT N'QuanLyNoiThat da duoc tao thanh cong.';
GO

USE QuanLyNoiThat;
GO

-- 1. Bổ sung tài khoản khách hàng nếu chưa tồn tại
IF NOT EXISTS (
    SELECT 1
    FROM dbo.TaiKhoan
    WHERE MaTK = N'TK003'
)
BEGIN
    INSERT INTO dbo.TaiKhoan
    (
        MaTK,
        TenDangNhap,
        MatKhau,
        HoTen,
        MaVaiTro,
        TrangThai
    )
    VALUES
    (
        N'TK003',
        N'khachhang01',
        N'123456',
        N'Lê Minh Tuấn',
        N'KhachHang',
        1
    );
END;
GO

-- 2. Cập nhật đơn hàng DH001 thuộc về khách hàng TK003
UPDATE dbo.DonHang
SET MaTK = N'TK003'
WHERE MaDH = N'DH001';
GO

-- 3. Kiểm tra kết quả
SELECT
    MaTK,
    TenDangNhap,
    MatKhau,
    HoTen,
    MaVaiTro,
    TrangThai
FROM dbo.TaiKhoan
ORDER BY MaTK;

SELECT
    MaDH,
    MaTK,
    TongTien,
    TrangThai
FROM dbo.DonHang
WHERE MaDH = N'DH001';
GO
USE QuanLyNoiThat;
GO

UPDATE dbo.SanPham
SET SoLuongTon = 9
WHERE MaSP = 'SP002';

SELECT MaSP, TenSP, SoLuongTon
FROM dbo.SanPham
WHERE MaSP = 'SP002';
GO
USE QuanLyNoiThat;
GO

UPDATE dbo.SanPham
SET SoLuongTon = 15
WHERE MaSP = 'SP002';
GO
USE QuanLyNoiThat;
GO

UPDATE dbo.SanPham
SET TenSP = N'BÀN TRÀ KIỂM TRA SQL'
WHERE MaSP = N'SP002';
GO
USE QuanLyNoiThat;
GO

UPDATE dbo.SanPham
SET TenSP = N'Bàn Trà Mặt Đá Marble'
WHERE MaSP = N'SP002';
GO

SELECT MaDM, TenDM, MoTa
FROM dbo.DanhMuc
ORDER BY MaDM;
GO
SELECT MaNCC, TenNCC, SoDienThoai, DiaChi, Email
FROM dbo.NhaCungCap
ORDER BY MaNCC;
GO

USE QuanLyNoiThat;
GO

BEGIN TRANSACTION;

DECLARE @NextId INT;

SELECT @NextId = ISNULL(
    MAX(TRY_CONVERT(INT, SUBSTRING(MaTK, 3, 18))), 0
) + 1
FROM dbo.TaiKhoan
WHERE MaTK LIKE 'TK[0-9]%';

-- 1. Tai khoan Admin
IF NOT EXISTS (
    SELECT 1 FROM dbo.TaiKhoan
    WHERE TenDangNhap = N'admin1'
)
BEGIN
    INSERT INTO dbo.TaiKhoan
        (MaTK, TenDangNhap, MatKhau, HoTen, MaVaiTro, TrangThai)
    VALUES
        ('TK' + RIGHT('000' + CAST(@NextId AS VARCHAR(10)), 3),
         N'admin1', N'12345', N'Phạm Thị Mến', N'Admin', 1);

    SET @NextId = @NextId + 1;
END;

-- 2. Tai khoan Nhan vien kho
IF NOT EXISTS (
    SELECT 1 FROM dbo.TaiKhoan
    WHERE TenDangNhap = N'nhanvienkho'
)
BEGIN
    INSERT INTO dbo.TaiKhoan
        (MaTK, TenDangNhap, MatKhau, HoTen, MaVaiTro, TrangThai)
    VALUES
        ('TK' + RIGHT('000' + CAST(@NextId AS VARCHAR(10)), 3),
         N'nhanvienkho', N'12345', N'Nguyễn Thu Hằng', N'NhanVien', 1);

    SET @NextId = @NextId + 1;
END;

-- 3. Tai khoan Khach hang
IF NOT EXISTS (
    SELECT 1 FROM dbo.TaiKhoan
    WHERE TenDangNhap = N'khachhang'
)
BEGIN
    INSERT INTO dbo.TaiKhoan
        (MaTK, TenDangNhap, MatKhau, HoTen, MaVaiTro, TrangThai)
    VALUES
        ('TK' + RIGHT('000' + CAST(@NextId AS VARCHAR(10)), 3),
         N'khachhang', N'12345', N'Trần Hà Giang', N'KhachHang', 1);
END;

COMMIT TRANSACTION;
GO

-- Kiem tra ket qua
SELECT MaTK, TenDangNhap, MatKhau, HoTen, MaVaiTro, TrangThai
FROM dbo.TaiKhoan
WHERE TenDangNhap IN (N'admin1', N'nhanvienkho', N'khachhang')
ORDER BY MaTK;
