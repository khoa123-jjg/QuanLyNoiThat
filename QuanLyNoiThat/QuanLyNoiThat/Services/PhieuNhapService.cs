using System;
using System.Collections.Generic;
using System.Linq;
using QuanLyNoiThat.DataAccess;
using QuanLyNoiThat.Models;

namespace QuanLyNoiThat.Services
{
    /// <summary>
    /// Xử lý nghiệp vụ Phiếu nhập kho dành riêng cho Nhân viên kho (VaiTro = NhanVien).
    /// </summary>
    public class PhieuNhapService
    {
        public const string TrangThaiNhap = "Nhap";
        public const string TrangThaiHoanThanh = "HoanThanh";
        public const string TrangThaiHuy = "Huy";

        private readonly PhieuNhapSqlRepository _repo = new PhieuNhapSqlRepository();
        private readonly TaiKhoanSqlRepository _taiKhoanRepo = new TaiKhoanSqlRepository();
        private readonly NhaCungCapSqlRepository _nccRepo = new NhaCungCapSqlRepository();
        private readonly SanPhamSqlRepository _spRepo = new SanPhamSqlRepository();

        private void VerifyWarehouseStaff(string maTKThucHien)
        {
            if (string.IsNullOrWhiteSpace(maTKThucHien))
                throw new UnauthorizedAccessException("Không xác định được tài khoản nhân viên kho.");

            TaiKhoan tk = _taiKhoanRepo.GetById(maTKThucHien.Trim());
            if (tk == null || !tk.TrangThai)
                throw new UnauthorizedAccessException("Tài khoản không tồn tại hoặc đang bị khóa.");

            if (!string.Equals(tk.VaiTro, "NhanVien", StringComparison.OrdinalIgnoreCase))
                throw new UnauthorizedAccessException("Chỉ Nhân viên kho mới được phép thao tác nghiệp vụ phiếu nhập.");
        }

        public List<PhieuNhap> GetAll(string keyword = "", string trangThai = "ALL")
        {
            return _repo.GetAll(keyword, trangThai);
        }

        public PhieuNhap GetById(string maPN)
        {
            return _repo.GetById(maPN);
        }

        public List<ChiTietPhieuNhap> GetDetails(string maPN)
        {
            return _repo.GetDetails(maPN);
        }

        public string GenerateNewMaPN()
        {
            return _repo.GenerateNewMaPN();
        }

        public List<NhaCungCap> GetNhaCungCaps()
        {
            return _nccRepo.GetAll();
        }

        public List<Kho> GetKhos()
        {
            return _taiKhoanRepo.GetAllKho();
        }

        public List<SanPham> GetSanPhams()
        {
            return _spRepo.GetAll();
        }

        public void CreateDraft(string maTKNhanVien, PhieuNhap pn)
        {
            VerifyWarehouseStaff(maTKNhanVien);
            ValidateAndPreparePhieuNhap(pn, maTKNhanVien);

            if (string.IsNullOrWhiteSpace(pn.MaPN))
                pn.MaPN = _repo.GenerateNewMaPN();
            if (pn.NgayNhap == default(DateTime))
                pn.NgayNhap = DateTime.Now;

            pn.TrangThai = TrangThaiNhap;
            _repo.CreateDraft(pn);
        }

        public void UpdateDraft(string maTKNhanVien, PhieuNhap pn)
        {
            VerifyWarehouseStaff(maTKNhanVien);
            if (pn == null || string.IsNullOrWhiteSpace(pn.MaPN))
                throw new ArgumentException("Thiếu mã phiếu nhập cần cập nhật.");

            ValidateAndPreparePhieuNhap(pn, maTKNhanVien);
            _repo.UpdateDraft(pn);
        }

        public void CompleteReceipt(string maPN, string maTKNhanVien)
        {
            VerifyWarehouseStaff(maTKNhanVien);
            if (string.IsNullOrWhiteSpace(maPN))
                throw new ArgumentException("Vui lòng chọn phiếu nhập cần xác nhận hoàn tất.");

            _repo.CompleteReceipt(maPN.Trim(), maTKNhanVien.Trim());
        }

        public void CancelReceipt(string maPN, string maTKNhanVien)
        {
            VerifyWarehouseStaff(maTKNhanVien);
            if (string.IsNullOrWhiteSpace(maPN))
                throw new ArgumentException("Vui lòng chọn phiếu nhập cần hủy.");

            _repo.CancelReceipt(maPN.Trim());
        }

        private static void ValidateAndPreparePhieuNhap(PhieuNhap pn, string maTKNhanVien)
        {
            if (pn == null)
                throw new ArgumentNullException("pn");
            if (string.IsNullOrWhiteSpace(pn.MaNCC))
                throw new ArgumentException("Vui lòng chọn nhà cung cấp.");
            if (string.IsNullOrWhiteSpace(pn.MaKho))
                throw new ArgumentException("Vui lòng chọn kho nhập hàng.");
            if (pn.ChiTiet == null || pn.ChiTiet.Count == 0)
                throw new ArgumentException("Phiếu nhập phải có ít nhất một sản phẩm.");

            HashSet<string> seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            decimal tongTien = 0m;

            foreach (ChiTietPhieuNhap ct in pn.ChiTiet)
            {
                if (string.IsNullOrWhiteSpace(ct.MaSP))
                    throw new ArgumentException("Chi tiết phiếu nhập thiếu mã sản phẩm.");
                if (!seen.Add(ct.MaSP.Trim()))
                    throw new InvalidOperationException("Sản phẩm " + ct.MaSP + " bị trùng dòng trong phiếu nhập.");
                if (ct.SoLuong <= 0)
                    throw new ArgumentException("Số lượng nhập của sản phẩm " + ct.MaSP + " phải lớn hơn 0.");
                if (ct.DonGiaNhap < 0)
                    throw new ArgumentException("Đơn giá nhập của sản phẩm " + ct.MaSP + " phải lớn hơn hoặc bằng 0.");

                ct.MaSP = ct.MaSP.Trim();
                ct.ThanhTien = ct.SoLuong * ct.DonGiaNhap;
                tongTien += ct.ThanhTien;
            }

            pn.MaNCC = pn.MaNCC.Trim();
            pn.MaKho = pn.MaKho.Trim();
            pn.MaTK = maTKNhanVien.Trim();
            pn.TongTien = tongTien;
        }
    }
}
