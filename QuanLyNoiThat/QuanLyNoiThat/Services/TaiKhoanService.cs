using System;
using QuanLyNoiThat.DataAccess;
using QuanLyNoiThat.Models;

namespace QuanLyNoiThat.Services
{
    public class TaiKhoanService
    {
        private readonly TaiKhoanSqlRepository _repo =
            new TaiKhoanSqlRepository();

        public TaiKhoan DangNhap(string tenDangNhap, string matKhau)
        {
            if (string.IsNullOrWhiteSpace(tenDangNhap))
            {
                throw new ArgumentException(
                    "Vui lòng nhập tên đăng nhập.");
            }

            if (string.IsNullOrWhiteSpace(matKhau))
            {
                throw new ArgumentException(
                    "Vui lòng nhập mật khẩu.");
            }

            TaiKhoan tk = _repo.GetByUsername(
                tenDangNhap.Trim());

            if (tk == null ||
                !string.Equals(
                    tk.MatKhau,
                    matKhau,
                    StringComparison.Ordinal))
            {
                throw new UnauthorizedAccessException(
                    "Tên đăng nhập hoặc mật khẩu không đúng.");
            }

            if (!tk.TrangThai)
            {
                throw new UnauthorizedAccessException(
                    "Tài khoản này đang bị khóa. Vui lòng liên hệ quản trị viên.");
            }

            return tk;
        }
    }
}
