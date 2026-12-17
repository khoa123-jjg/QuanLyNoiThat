using System;
using System.Collections.Generic;
using System.Linq;
using QuanLyNoiThat.DataAccess;
using QuanLyNoiThat.Models;

namespace QuanLyNoiThat.Services
{
    /// <summary>
    /// Dịch vụ nghiệp vụ dành cho vai trò Khách hàng:
    /// xem/tìm sản phẩm đang bán, giỏ hàng lưu SQL Server theo MaTK, quản lý địa chỉ nhận hàng,
    /// đặt hàng (không trừ kho) và theo dõi đơn hàng cá nhân.
    /// </summary>
    public class KhachHangService
    {
        private readonly SanPhamSqlRepository _sanPhamRepo = new SanPhamSqlRepository();
        private readonly DanhMucSqlRepository _danhMucRepo = new DanhMucSqlRepository();
        private readonly DonHangSqlRepository _donHangRepo = new DonHangSqlRepository();
        private readonly GioHangSqlRepository _gioHangRepo = new GioHangSqlRepository();
        private readonly DiaChiSqlRepository _diaChiRepo = new DiaChiSqlRepository();
        private readonly DonHangService _donHangService = new DonHangService();

        #region SẢN PHẨM & DANH MỤC

        public List<SanPham> GetSanPhamDangBan(string keyword = "", string maDM = "ALL", string khoangGia = "ALL")
        {
            List<SanPham> list = _sanPhamRepo.SearchAndFilter(keyword, maDM);
            list = list.Where(sp => sp.SoLuongTon > 0 && sp.GiaBan > 0).ToList();

            if (!string.IsNullOrWhiteSpace(khoangGia) && khoangGia != "ALL")
            {
                if (khoangGia == "DUOI_3TR")
                    list = list.Where(sp => sp.GiaBan < 3000000m).ToList();
                else if (khoangGia == "3TR_10TR")
                    list = list.Where(sp => sp.GiaBan >= 3000000m && sp.GiaBan <= 10000000m).ToList();
                else if (khoangGia == "TREN_10TR")
                    list = list.Where(sp => sp.GiaBan > 10000000m).ToList();
            }

            return list;
        }

        public SanPham GetSanPhamById(string maSP)
        {
            return _sanPhamRepo.GetById(maSP);
        }

        public List<DanhMuc> GetDanhMucs()
        {
            return _danhMucRepo.GetAll();
        }

        #endregion

        #region GIỎ HÀNG SQL SERVER (THEO TÀI KHOẢN)

        public List<ChiTietGioHang> GetCart(string maTK)
        {
            if (string.IsNullOrWhiteSpace(maTK))
                throw new UnauthorizedAccessException("Vui lòng đăng nhập tài khoản khách hàng.");

            return _gioHangRepo.GetCartItems(maTK.Trim());
        }

        public decimal GetCartTotal(string maTK)
        {
            return GetCart(maTK).Sum(x => x.ThanhTien);
        }

        public void AddToCart(string maTK, string maSP, int soLuong)
        {
            if (string.IsNullOrWhiteSpace(maTK))
                throw new UnauthorizedAccessException("Vui lòng đăng nhập tài khoản khách hàng.");
            if (string.IsNullOrWhiteSpace(maSP))
                throw new ArgumentException("Vui lòng chọn sản phẩm.");
            if (soLuong < 1)
                throw new ArgumentException("Số lượng thêm vào giỏ phải lớn hơn hoặc bằng 1.");

            _gioHangRepo.AddOrIncrementItem(maTK.Trim(), maSP.Trim(), soLuong);
        }

        public void UpdateCartQuantity(string maTK, string maSP, int soLuongMoi)
        {
            if (string.IsNullOrWhiteSpace(maTK))
                throw new UnauthorizedAccessException("Vui lòng đăng nhập tài khoản khách hàng.");
            if (string.IsNullOrWhiteSpace(maSP))
                throw new ArgumentException("Thiếu mã sản phẩm.");
            if (soLuongMoi < 1)
                throw new ArgumentException("Số lượng sản phẩm phải lớn hơn hoặc bằng 1.");

            _gioHangRepo.UpdateItemQuantity(maTK.Trim(), maSP.Trim(), soLuongMoi);
        }

        public void RemoveFromCart(string maTK, string maSP)
        {
            if (string.IsNullOrWhiteSpace(maTK))
                throw new UnauthorizedAccessException("Vui lòng đăng nhập tài khoản khách hàng.");
            if (string.IsNullOrWhiteSpace(maSP))
                return;

            _gioHangRepo.RemoveItem(maTK.Trim(), maSP.Trim());
        }

        public void ClearCart(string maTK)
        {
            if (string.IsNullOrWhiteSpace(maTK))
                throw new UnauthorizedAccessException("Vui lòng đăng nhập tài khoản khách hàng.");

            _gioHangRepo.ClearCart(maTK.Trim());
        }

        #endregion

        #region ĐỊA CHỈ NHẬN HÀNG

        public List<DiaChi> GetAddresses(string maTK)
        {
            if (string.IsNullOrWhiteSpace(maTK))
                throw new UnauthorizedAccessException("Không xác định được tài khoản khách hàng.");

            return _diaChiRepo.GetByMaTK(maTK.Trim());
        }

        public void AddAddress(string maTK, DiaChi dc)
        {
            if (string.IsNullOrWhiteSpace(maTK))
                throw new UnauthorizedAccessException("Không xác định được tài khoản khách hàng.");
            ValidateAddress(dc);

            dc.MaTK = maTK.Trim();
            dc.TenNguoiNhan = dc.TenNguoiNhan.Trim();
            dc.SoDienThoai = dc.SoDienThoai.Trim();
            dc.DiaChiChiTiet = dc.DiaChiChiTiet.Trim();
            _diaChiRepo.Add(dc);
        }

        public void UpdateAddress(string maTK, DiaChi dc)
        {
            if (string.IsNullOrWhiteSpace(maTK))
                throw new UnauthorizedAccessException("Không xác định được tài khoản khách hàng.");
            if (dc == null || dc.MaDiaChi <= 0)
                throw new ArgumentException("Vui lòng chọn địa chỉ cần sửa.");
            ValidateAddress(dc);

            dc.MaTK = maTK.Trim();
            dc.TenNguoiNhan = dc.TenNguoiNhan.Trim();
            dc.SoDienThoai = dc.SoDienThoai.Trim();
            dc.DiaChiChiTiet = dc.DiaChiChiTiet.Trim();
            _diaChiRepo.Update(dc, maTK.Trim());
        }

        public void DeleteAddress(string maTK, long maDiaChi)
        {
            if (string.IsNullOrWhiteSpace(maTK))
                throw new UnauthorizedAccessException("Không xác định được tài khoản khách hàng.");

            _diaChiRepo.Delete(maDiaChi, maTK.Trim());
        }

        public void SetDefaultAddress(string maTK, long maDiaChi)
        {
            if (string.IsNullOrWhiteSpace(maTK))
                throw new UnauthorizedAccessException("Không xác định được tài khoản khách hàng.");

            _diaChiRepo.SetDefault(maDiaChi, maTK.Trim());
        }

        private static void ValidateAddress(DiaChi dc)
        {
            if (dc == null)
                throw new ArgumentNullException("dc");
            if (string.IsNullOrWhiteSpace(dc.TenNguoiNhan))
                throw new ArgumentException("Tên người nhận không được để trống.");
            if (string.IsNullOrWhiteSpace(dc.SoDienThoai))
                throw new ArgumentException("Số điện thoại không được để trống.");
            if (string.IsNullOrWhiteSpace(dc.DiaChiChiTiet))
                throw new ArgumentException("Địa chỉ chi tiết không được để trống.");
        }

        #endregion

        #region ĐẶT HÀNG & QUẢN LÝ ĐƠN HÀNG CÁ NHÂN

        public string DatHang(string maTK, string tenNguoiNhan, string soDienThoai, string diaChiGiao, string phuongThucTT, string ghiChu)
        {
            if (string.IsNullOrWhiteSpace(maTK))
                throw new UnauthorizedAccessException("Vui lòng đăng nhập tài khoản khách hàng.");

            List<ChiTietGioHang> cart = GetCart(maTK);
            if (cart.Count == 0)
                throw new InvalidOperationException("Giỏ hàng đang trống. Vui lòng chọn sản phẩm trước khi đặt hàng.");

            DonHang donHang = new DonHang
            {
                MaDH = _donHangService.GenerateNewMaDH(),
                NgayDat = DateTime.Now,
                TenKhachHang = (tenNguoiNhan ?? string.Empty).Trim(),
                SoDienThoai = (soDienThoai ?? string.Empty).Trim(),
                DiaChiGiao = (diaChiGiao ?? string.Empty).Trim(),
                MaTK = maTK.Trim(),
                PhuongThucThanhToan = string.IsNullOrWhiteSpace(phuongThucTT) ? "COD" : phuongThucTT.Trim(),
                GhiChu = (ghiChu ?? string.Empty).Trim(),
                ChiTiet = cart.Select(c => new ChiTietDonHang
                {
                    MaSP = c.MaSP,
                    TenSP = c.TenSP,
                    SoLuong = c.SoLuong,
                    DonGiaBan = c.DonGia,
                    ThanhTien = c.ThanhTien
                }).ToList()
            };

            // Kiểm tra tồn kho và lưu DonHang + ChiTietDonHang trong SqlTransaction, KHÔNG trừ tồn kho
            _donHangService.TaoDonHang(donHang);

            // Xóa sạch giỏ hàng trong SQL Server sau khi đặt thành công
            _gioHangRepo.ClearCart(maTK.Trim());
            return donHang.MaDH;
        }

        public List<DonHang> GetMyOrders(string maTK)
        {
            if (string.IsNullOrWhiteSpace(maTK))
                throw new UnauthorizedAccessException("Không xác định được tài khoản khách hàng.");

            return _donHangRepo.GetByMaTK(maTK.Trim());
        }

        public DonHang GetMyOrderDetail(string maDH, string maTK)
        {
            if (string.IsNullOrWhiteSpace(maTK))
                throw new UnauthorizedAccessException("Không xác định được tài khoản khách hàng.");

            DonHang dh = _donHangRepo.GetByIdAndMaTK(maDH, maTK);
            if (dh == null)
            {
                throw new UnauthorizedAccessException(
                    "Đơn hàng không tồn tại hoặc bạn không có quyền xem đơn hàng của người khác.");
            }

            return dh;
        }

        public void CancelMyOrder(string maDH, string maTK)
        {
            DonHang dh = GetMyOrderDetail(maDH, maTK);

            if (!string.Equals(dh.TrangThai, DonHangService.TrangThaiChoXacNhan, StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException(
                    "Chỉ có thể hủy đơn hàng đang ở trạng thái Chờ xác nhận (ChoXacNhan).");
            }

            bool ok = _donHangRepo.UpdateTrangThaiByCustomer(
                dh.MaDH, maTK, DonHangService.TrangThaiChoXacNhan, DonHangService.TrangThaiDaHuy, "Khách hàng hủy đơn");

            if (!ok)
                throw new InvalidOperationException("Không thể hủy đơn hàng do trạng thái đã thay đổi.");
        }

        public void ConfirmReceived(string maDH, string maTK)
        {
            DonHang dh = GetMyOrderDetail(maDH, maTK);

            if (!string.Equals(dh.TrangThai, DonHangService.TrangThaiDaXuatKho, StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException(
                    "Chỉ có thể xác nhận đã nhận hàng khi đơn đang ở trạng thái Đã xuất kho (DaXuatKho).");
            }

            bool ok = _donHangRepo.UpdateTrangThaiByCustomer(
                dh.MaDH, maTK, DonHangService.TrangThaiDaXuatKho, DonHangService.TrangThaiHoanThanh, "Khách hàng xác nhận đã nhận hàng");

            if (!ok)
                throw new InvalidOperationException("Không thể cập nhật trạng thái nhận hàng.");
        }

        #endregion
    }
}
