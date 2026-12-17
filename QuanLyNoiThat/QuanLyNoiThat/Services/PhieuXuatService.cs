using System;
using System.Collections.Generic;
using QuanLyNoiThat.DataAccess;
using QuanLyNoiThat.Models;

namespace QuanLyNoiThat.Services
{
    /// <summary>
    /// Xử lý nghiệp vụ Phiếu xuất kho và tiếp nhận đơn hàng cho Nhân viên kho.
    /// Admin chỉ được xem thông tin, không được thực hiện xuất kho thay nhân viên.
    /// </summary>
    public class PhieuXuatService
    {
        public const string TrangThaiLap = "Lap";
        public const string TrangThaiHoanThanh = "HoanThanh";
        public const string TrangThaiHuy = "Huy";

        private readonly PhieuXuatSqlRepository _repo = new PhieuXuatSqlRepository();
        private readonly DonHangSqlRepository _donHangRepo = new DonHangSqlRepository();
        private readonly TaiKhoanSqlRepository _taiKhoanRepo = new TaiKhoanSqlRepository();

        private void VerifyWarehouseStaff(string maTKThucHien)
        {
            if (string.IsNullOrWhiteSpace(maTKThucHien))
                throw new UnauthorizedAccessException("Không xác định được tài khoản nhân viên kho.");

            TaiKhoan tk = _taiKhoanRepo.GetById(maTKThucHien.Trim());
            if (tk == null || !tk.TrangThai)
                throw new UnauthorizedAccessException("Tài khoản không tồn tại hoặc đang bị khóa.");

            if (!string.Equals(tk.VaiTro, "NhanVien", StringComparison.OrdinalIgnoreCase))
                throw new UnauthorizedAccessException("Chỉ Nhân viên kho mới được phép thực hiện nghiệp vụ xuất kho.");
        }

        public List<PhieuXuat> GetAll(string keyword = "", string trangThai = "ALL")
        {
            return _repo.GetAll(keyword, trangThai);
        }

        public PhieuXuat GetById(string maPX)
        {
            return _repo.GetById(maPX);
        }

        public List<ChiTietPhieuXuat> GetDetails(string maPX)
        {
            return _repo.GetDetails(maPX);
        }

        public List<DonHang> GetOrdersForExport()
        {
            return _donHangRepo.GetOrdersForWarehouse();
        }

        public List<Kho> GetKhos()
        {
            return _taiKhoanRepo.GetAllKho();
        }

        public void ReceiveOrder(string maDH, string maTKNhanVien)
        {
            VerifyWarehouseStaff(maTKNhanVien);
            if (string.IsNullOrWhiteSpace(maDH))
                throw new ArgumentException("Vui lòng chọn đơn hàng cần tiếp nhận.");

            _repo.ReceiveOrderForPrep(maDH.Trim(), maTKNhanVien.Trim());
        }

        public string CreateExportDraft(string maDH, string maKho, string maTKNhanVien)
        {
            VerifyWarehouseStaff(maTKNhanVien);
            if (string.IsNullOrWhiteSpace(maDH))
                throw new ArgumentException("Vui lòng chọn đơn hàng để lập phiếu xuất.");
            if (string.IsNullOrWhiteSpace(maKho))
                throw new ArgumentException("Vui lòng chọn kho xuất hàng.");

            return _repo.CreateExportDraft(maDH.Trim(), maKho.Trim(), maTKNhanVien.Trim());
        }

        public void CompleteExport(string maPX, string maTKNhanVien)
        {
            VerifyWarehouseStaff(maTKNhanVien);
            if (string.IsNullOrWhiteSpace(maPX))
                throw new ArgumentException("Vui lòng chọn phiếu xuất cần xác nhận.");

            _repo.CompleteExport(maPX.Trim(), maTKNhanVien.Trim());
        }
    }
}
