using System;
using System.Collections.Generic;
using QuanLyNoiThat.DataAccess;
using QuanLyNoiThat.Models;

namespace QuanLyNoiThat.Services
{
    /// <summary>
    /// Dịch vụ theo dõi tồn kho, lịch sử biến động và kiểm kê điều chỉnh tồn kho.
    /// </summary>
    public class TonKhoService
    {
        private readonly TonKhoSqlRepository _repo = new TonKhoSqlRepository();
        private readonly TaiKhoanSqlRepository _taiKhoanRepo = new TaiKhoanSqlRepository();

        private void VerifyWarehouseStaff(string maTKThucHien)
        {
            if (string.IsNullOrWhiteSpace(maTKThucHien))
                throw new UnauthorizedAccessException("Không xác định được tài khoản thực hiện kiểm kê.");

            TaiKhoan tk = _taiKhoanRepo.GetById(maTKThucHien.Trim());
            if (tk == null || !tk.TrangThai)
                throw new UnauthorizedAccessException("Tài khoản không tồn tại hoặc đang bị khóa.");

            if (!string.Equals(tk.VaiTro, "NhanVien", StringComparison.OrdinalIgnoreCase))
                throw new UnauthorizedAccessException("Chỉ Nhân viên kho mới được phép thực hiện kiểm kê và điều chỉnh tồn kho.");
        }

        public List<TonKhoItem> GetAllInventory(string keyword = "")
        {
            return _repo.GetAllInventory(keyword);
        }

        public List<TonKhoItem> GetInventoryByWarehouse(string maKho, string keyword = "")
        {
            return _repo.GetInventoryByWarehouse(maKho, keyword);
        }

        public List<TonKhoItem> GetLowStockProducts(int threshold = 10)
        {
            return _repo.GetLowStockProducts(threshold);
        }

        public List<LichSuTonKho> GetInventoryHistory(string loaiGiaoDich = "ALL", string keyword = "")
        {
            return _repo.GetInventoryHistory(loaiGiaoDich, keyword);
        }

        public List<LichSuTonKho> GetInventoryHistoryByProduct(string maSP)
        {
            return _repo.GetInventoryHistoryByProduct(maSP);
        }

        public List<Kho> GetKhos()
        {
            return _taiKhoanRepo.GetAllKho();
        }

        public void AdjustInventory(string maSP, int soLuongThucTe, string maTKThucHien, string maKho, string lyDo)
        {
            VerifyWarehouseStaff(maTKThucHien);

            if (string.IsNullOrWhiteSpace(maSP))
                throw new ArgumentException("Vui lòng chọn sản phẩm cần kiểm kê.");
            if (soLuongThucTe < 0)
                throw new ArgumentException("Số lượng thực tế không được nhỏ hơn 0.");
            if (string.IsNullOrWhiteSpace(lyDo))
                throw new ArgumentException("Vui lòng nhập lý do điều chỉnh tồn kho.");

            _repo.AdjustInventory(maSP.Trim(), soLuongThucTe, maTKThucHien.Trim(), maKho, lyDo.Trim());
        }
    }
}
