using System;
using QuanLyNoiThat.DataAccess;
using QuanLyNoiThat.Models;

namespace QuanLyNoiThat.Services
{
    /// <summary>
    /// Xử lý nghiệp vụ đăng nhập và xác thực tài khoản từ TaiKhoan.xml.
    /// </summary>
    public class TaiKhoanService
    {
        private readonly TaiKhoanRepository _repo = new TaiKhoanRepository();

        /// <summary>
        /// Kiểm tra thông tin đăng nhập từ file XML.
        /// Trả về đối tượng TaiKhoan nếu hợp lệ; ném ngoại lệ với thông báo cụ thể nếu sai.
        /// </summary>
        public TaiKhoan DangNhap(string tenDangNhap, string matKhau)
        {
            if (string.IsNullOrWhiteSpace(tenDangNhap))
            {
                throw new ArgumentException("Vui lòng nhập tên đăng nhập.");
            }
            if (string.IsNullOrWhiteSpace(matKhau))
            {
                throw new ArgumentException("Vui lòng nhập mật khẩu.");
            }

            TaiKhoan tk = _repo.GetByUsername(tenDangNhap.Trim());
            if (tk == null || !string.Equals(tk.MatKhau, matKhau, StringComparison.Ordinal))
            {
                throw new UnauthorizedAccessException("Tên đăng nhập hoặc mật khẩu không đúng.");
            }

            if (!tk.TrangThai)
            {
                throw new UnauthorizedAccessException("Tài khoản này đang bị khóa. Vui lòng liên hệ quản trị viên.");
            }

            return tk;
        }
    }
}
