using System;

namespace QuanLyNoiThat.Models
{
    /// <summary>
    /// Đại diện cho một kho hàng trong dbo.Kho.
    /// </summary>
    public class Kho
    {
        public string MaKho { get; set; }
        public string TenKho { get; set; }
        public string DiaChi { get; set; }
        public string SoDienThoai { get; set; }
        public bool TrangThai { get; set; }
    }

    /// <summary>
    /// Thông tin nhân viên kho trong dbo.NhanVienKho (gắn với TaiKhoan có MaVaiTro = NhanVien).
    /// </summary>
    public class NhanVienKho
    {
        public string MaTK { get; set; }
        public string MaNhanVien { get; set; }
        public string MaKho { get; set; }
        public string TenKho { get; set; }
        public string ChucVu { get; set; }
        public DateTime? NgayVaoLam { get; set; }
    }

    /// <summary>
    /// DTO hiển thị danh sách tài khoản kèm thông tin nhân viên kho (không chứa mật khẩu).
    /// </summary>
    public class TaiKhoanView
    {
        public string MaTK { get; set; }
        public string TenDangNhap { get; set; }
        public string HoTen { get; set; }
        public string VaiTro { get; set; }
        public bool TrangThai { get; set; }
        public DateTime NgayTao { get; set; }
        public string MaNhanVien { get; set; }
        public string MaKho { get; set; }
        public string TenKho { get; set; }
        public string ChucVu { get; set; }
        public DateTime? NgayVaoLam { get; set; }
    }
}
