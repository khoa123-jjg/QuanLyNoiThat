using System;

namespace QuanLyNoiThat.Models
{
    /// <summary>
    /// Đại diện cho tài khoản đăng nhập hệ thống (Admin hoặc Nhân viên).
    /// </summary>
    public class TaiKhoan
    {
        public string MaTK { get; set; }
        public string TenDangNhap { get; set; }
        public string MatKhau { get; set; }
        public string HoTen { get; set; }
        public string VaiTro { get; set; }
        public bool TrangThai { get; set; }
        public DateTime NgayTao { get; set; }
    }
}
