using System;
using System.Collections.Generic;
using System.Linq;
using QuanLyNoiThat.DataAccess;
using QuanLyNoiThat.Models;

namespace QuanLyNoiThat.Services
{
    public class TaiKhoanService
    {
        private static readonly string[] ValidRoles = { "Admin", "NhanVien", "KhachHang" };

        private readonly TaiKhoanSqlRepository _repo = new TaiKhoanSqlRepository();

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

            if (tk == null || !PasswordHasher.Verify(matKhau, tk.MatKhau))
            {
                throw new UnauthorizedAccessException("Tên đăng nhập hoặc mật khẩu không đúng.");
            }

            if (!tk.TrangThai)
            {
                throw new UnauthorizedAccessException("Tài khoản này đang bị khóa. Vui lòng liên hệ quản trị viên.");
            }

            return tk;
        }

        private void VerifyAdmin(string maTKThucHien)
        {
            if (string.IsNullOrWhiteSpace(maTKThucHien))
                throw new UnauthorizedAccessException("Không xác định được tài khoản quản trị.");

            TaiKhoan admin = _repo.GetById(maTKThucHien.Trim());
            if (admin == null || !admin.TrangThai)
                throw new UnauthorizedAccessException("Tài khoản thực hiện không tồn tại hoặc đang bị khóa.");

            if (!string.Equals(admin.VaiTro, "Admin", StringComparison.OrdinalIgnoreCase))
                throw new UnauthorizedAccessException("Chỉ tài khoản Admin mới có quyền quản lý tài khoản.");
        }

        public List<TaiKhoanView> GetAllAccounts(string maTKAdmin, string keyword = "", string maVaiTro = "ALL")
        {
            VerifyAdmin(maTKAdmin);
            return _repo.GetAllViews(keyword, maVaiTro);
        }

        public List<Kho> GetAllKho()
        {
            return _repo.GetAllKho();
        }

        public string GenerateNewMaTK()
        {
            return _repo.GenerateNewMaTK();
        }

        public string GenerateNewMaNhanVien()
        {
            return _repo.GenerateNewMaNhanVien();
        }

        public void CreateAccount(string maTKAdmin, TaiKhoan tk, NhanVienKho nvk)
        {
            VerifyAdmin(maTKAdmin);

            if (tk == null)
                throw new ArgumentNullException("tk");
            if (string.IsNullOrWhiteSpace(tk.TenDangNhap))
                throw new ArgumentException("Tên đăng nhập không được để trống.");
            if (string.IsNullOrWhiteSpace(tk.MatKhau) || tk.MatKhau.Length < 4)
                throw new ArgumentException("Mật khẩu phải có ít nhất 4 ký tự.");
            if (string.IsNullOrWhiteSpace(tk.HoTen))
                throw new ArgumentException("Họ tên không được để trống.");

            string vaiTro = NormalizeRole(tk.VaiTro);
            tk.VaiTro = vaiTro;
            tk.TenDangNhap = tk.TenDangNhap.Trim();
            tk.HoTen = tk.HoTen.Trim();
            tk.MaTK = string.IsNullOrWhiteSpace(tk.MaTK) ? _repo.GenerateNewMaTK() : tk.MaTK.Trim();

            if (_repo.ExistsUsername(tk.TenDangNhap))
                throw new InvalidOperationException("Tên đăng nhập '" + tk.TenDangNhap + "' đã tồn tại.");

            NhanVienKho nvkToSave = null;
            if (string.Equals(vaiTro, "NhanVien", StringComparison.OrdinalIgnoreCase))
            {
                if (nvk == null || string.IsNullOrWhiteSpace(nvk.MaNhanVien))
                    throw new ArgumentException("Mã nhân viên kho không được để trống.");

                string maNV = nvk.MaNhanVien.Trim();
                if (_repo.ExistsMaNhanVien(maNV))
                    throw new InvalidOperationException("Mã nhân viên '" + maNV + "' đã tồn tại.");

                nvkToSave = new NhanVienKho
                {
                    MaTK = tk.MaTK,
                    MaNhanVien = maNV,
                    MaKho = string.IsNullOrWhiteSpace(nvk.MaKho) ? null : nvk.MaKho.Trim(),
                    ChucVu = string.IsNullOrWhiteSpace(nvk.ChucVu) ? "Nhân viên kho" : nvk.ChucVu.Trim(),
                    NgayVaoLam = nvk.NgayVaoLam
                };
            }

            // Lưu mật khẩu mới dưới dạng băm PBKDF2, không lưu văn bản thuần
            tk.MatKhau = PasswordHasher.Hash(tk.MatKhau);
            _repo.AddAccountWithWarehouse(tk, nvkToSave);
        }

        public void UpdateAccount(string maTKAdmin, TaiKhoan tk, NhanVienKho nvk, string newPlainPassword = null)
        {
            VerifyAdmin(maTKAdmin);

            if (tk == null || string.IsNullOrWhiteSpace(tk.MaTK))
                throw new ArgumentException("Vui lòng chọn tài khoản cần cập nhật.");
            if (string.IsNullOrWhiteSpace(tk.HoTen))
                throw new ArgumentException("Họ tên không được để trống.");

            string maTK = tk.MaTK.Trim();
            TaiKhoan existing = _repo.GetById(maTK);
            if (existing == null)
                throw new KeyNotFoundException("Không tìm thấy tài khoản " + maTK);

            string vaiTroMoi = NormalizeRole(tk.VaiTro);
            tk.VaiTro = vaiTroMoi;
            tk.MaTK = maTK;
            tk.HoTen = tk.HoTen.Trim();

            if (string.Equals(maTKAdmin.Trim(), maTK, StringComparison.OrdinalIgnoreCase) && !tk.TrangThai)
                throw new InvalidOperationException("Không thể tự khóa tài khoản Admin đang đăng nhập.");

            bool dangLaAdmin = string.Equals(existing.VaiTro, "Admin", StringComparison.OrdinalIgnoreCase);
            bool matQuyenHoacKhoaAdmin = !tk.TrangThai || !string.Equals(vaiTroMoi, "Admin", StringComparison.OrdinalIgnoreCase);
            if (dangLaAdmin && matQuyenHoacKhoaAdmin && _repo.CountActiveAdmins(maTK) == 0)
                throw new InvalidOperationException("Không thể khóa hoặc hạ quyền tài khoản Admin hoạt động cuối cùng.");

            NhanVienKho nvkToSave = null;
            if (string.Equals(vaiTroMoi, "NhanVien", StringComparison.OrdinalIgnoreCase))
            {
                if (nvk == null || string.IsNullOrWhiteSpace(nvk.MaNhanVien))
                    throw new ArgumentException("Mã nhân viên kho không được để trống.");

                string maNV = nvk.MaNhanVien.Trim();
                if (_repo.ExistsMaNhanVien(maNV, maTK))
                    throw new InvalidOperationException("Mã nhân viên '" + maNV + "' đã tồn tại ở tài khoản khác.");

                nvkToSave = new NhanVienKho
                {
                    MaTK = maTK,
                    MaNhanVien = maNV,
                    MaKho = string.IsNullOrWhiteSpace(nvk.MaKho) ? null : nvk.MaKho.Trim(),
                    ChucVu = string.IsNullOrWhiteSpace(nvk.ChucVu) ? "Nhân viên kho" : nvk.ChucVu.Trim(),
                    NgayVaoLam = nvk.NgayVaoLam
                };
            }

            string hashedPwd = null;
            if (!string.IsNullOrWhiteSpace(newPlainPassword))
            {
                if (newPlainPassword.Length < 4)
                    throw new ArgumentException("Mật khẩu mới phải có ít nhất 4 ký tự.");
                hashedPwd = PasswordHasher.Hash(newPlainPassword);
            }

            _repo.UpdateAccountWithWarehouse(tk, nvkToSave, hashedPwd);
        }

        public void SetTrangThai(string maTKAdmin, string targetMaTK, bool trangThaiMoi)
        {
            VerifyAdmin(maTKAdmin);

            if (string.IsNullOrWhiteSpace(targetMaTK))
                throw new ArgumentException("Vui lòng chọn tài khoản.");

            string targetId = targetMaTK.Trim();
            if (string.Equals(maTKAdmin.Trim(), targetId, StringComparison.OrdinalIgnoreCase) && !trangThaiMoi)
                throw new InvalidOperationException("Không thể tự khóa tài khoản đang đăng nhập.");

            TaiKhoan target = _repo.GetById(targetId);
            if (target == null)
                throw new KeyNotFoundException("Không tìm thấy tài khoản " + targetId);

            if (!trangThaiMoi &&
                string.Equals(target.VaiTro, "Admin", StringComparison.OrdinalIgnoreCase) &&
                _repo.CountActiveAdmins(targetId) == 0)
            {
                throw new InvalidOperationException("Không thể khóa tài khoản Admin hoạt động cuối cùng.");
            }

            _repo.SetTrangThai(targetId, trangThaiMoi);
        }

        private static string NormalizeRole(string vaiTro)
        {
            if (string.IsNullOrWhiteSpace(vaiTro))
                throw new ArgumentException("Vui lòng chọn vai trò tài khoản.");

            string matched = ValidRoles.FirstOrDefault(r =>
                string.Equals(r, vaiTro.Trim(), StringComparison.OrdinalIgnoreCase));

            if (matched == null)
                throw new ArgumentException("Vai trò không hợp lệ. Chỉ chấp nhận: Admin, NhanVien, KhachHang.");

            return matched;
        }
    }
}
