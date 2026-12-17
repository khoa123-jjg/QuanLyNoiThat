using System;
using System.Collections.Generic;
using System.Linq;
using QuanLyNoiThat.DataAccess;
using QuanLyNoiThat.Models;

namespace QuanLyNoiThat.Services
{
    /// <summary>
    /// Một dòng sản phẩm trong giỏ hàng tạm thời của khách hàng.
    /// </summary>
    public class CartItem
    {
        public string MaSP { get; set; }
        public string TenSP { get; set; }
        public decimal DonGia { get; set; }
        public int SoLuong { get; set; }
        public int TonKhoHienTai { get; set; }

        public decimal ThanhTien
        {
            get { return DonGia * SoLuong; }
        }
    }

    /// <summary>
    /// Dịch vụ nghiệp vụ dành cho vai trò Khách hàng:
    /// xem/tìm sản phẩm đang bán, giỏ hàng gắn theo tài khoản, đặt hàng (không trừ kho), và quản lý đơn hàng cá nhân.
    /// </summary>
    public class KhachHangService
    {
        // Lưu giỏ hàng theo từng MaTK để cô lập tuyệt đối giữa các tài khoản
        private static readonly Dictionary<string, List<CartItem>> _cartsByAccount =
            new Dictionary<string, List<CartItem>>(StringComparer.OrdinalIgnoreCase);

        private readonly SanPhamSqlRepository _sanPhamRepo = new SanPhamSqlRepository();
        private readonly DanhMucSqlRepository _danhMucRepo = new DanhMucSqlRepository();
        private readonly DonHangSqlRepository _donHangRepo = new DonHangSqlRepository();
        private readonly DonHangService _donHangService = new DonHangService();

        #region SẢN PHẨM & DANH MỤC

        /// <summary>
        /// Lấy danh sách sản phẩm được phép bán (tồn kho > 0 và giá bán > 0) từ SQL Server.
        /// </summary>
        public List<SanPham> GetSanPhamDangBan(string keyword = "", string maDM = "ALL", string khoangGia = "ALL")
        {
            List<SanPham> list = _sanPhamRepo.SearchAndFilter(keyword, maDM);

            // Chỉ hiển thị sản phẩm đang kinh doanh (còn hàng và có giá bán hợp lệ)
            list = list.Where(sp => sp.SoLuongTon > 0 && sp.GiaBan > 0).ToList();

            if (!string.IsNullOrWhiteSpace(khoangGia) && khoangGia != "ALL")
            {
                if (khoangGia == "DUOI_3TR")
                {
                    list = list.Where(sp => sp.GiaBan < 3000000m).ToList();
                }
                else if (khoangGia == "3TR_10TR")
                {
                    list = list.Where(sp => sp.GiaBan >= 3000000m && sp.GiaBan <= 10000000m).ToList();
                }
                else if (khoangGia == "TREN_10TR")
                {
                    list = list.Where(sp => sp.GiaBan > 10000000m).ToList();
                }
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

        #region GIỎ HÀNG GẮN THEO TÀI KHOẢN

        private static List<CartItem> GetOrCreateCart(string maTK)
        {
            if (string.IsNullOrWhiteSpace(maTK))
            {
                throw new UnauthorizedAccessException("Vui lòng đăng nhập tài khoản khách hàng.");
            }

            string key = maTK.Trim();
            if (!_cartsByAccount.ContainsKey(key))
            {
                _cartsByAccount[key] = new List<CartItem>();
            }
            return _cartsByAccount[key];
        }

        public List<CartItem> GetCart(string maTK)
        {
            return GetOrCreateCart(maTK).Select(x => new CartItem
            {
                MaSP = x.MaSP,
                TenSP = x.TenSP,
                DonGia = x.DonGia,
                SoLuong = x.SoLuong,
                TonKhoHienTai = x.TonKhoHienTai
            }).ToList();
        }

        public decimal GetCartTotal(string maTK)
        {
            return GetOrCreateCart(maTK).Sum(x => x.ThanhTien);
        }

        public void AddToCart(string maTK, string maSP, int soLuong)
        {
            if (soLuong < 1)
            {
                throw new ArgumentException("Số lượng thêm vào giỏ phải lớn hơn hoặc bằng 1.");
            }

            SanPham sp = _sanPhamRepo.GetById(maSP);
            if (sp == null || sp.GiaBan <= 0)
            {
                throw new InvalidOperationException("Sản phẩm không tồn tại hoặc đã ngừng kinh doanh.");
            }
            if (sp.SoLuongTon <= 0)
            {
                throw new InvalidOperationException("Sản phẩm hiện đã hết hàng.");
            }

            List<CartItem> cart = GetOrCreateCart(maTK);
            CartItem existing = cart.FirstOrDefault(x =>
                string.Equals(x.MaSP, sp.MaSP, StringComparison.OrdinalIgnoreCase));

            int tongDuKien = soLuong + (existing != null ? existing.SoLuong : 0);
            if (tongDuKien > sp.SoLuongTon)
            {
                throw new InvalidOperationException(
                    string.Format("Số lượng vượt quá tồn kho hiện có ({0}).", sp.SoLuongTon));
            }

            if (existing != null)
            {
                existing.SoLuong = tongDuKien;
                existing.DonGia = sp.GiaBan;
                existing.TonKhoHienTai = sp.SoLuongTon;
            }
            else
            {
                cart.Add(new CartItem
                {
                    MaSP = sp.MaSP,
                    TenSP = sp.TenSP,
                    DonGia = sp.GiaBan,
                    SoLuong = soLuong,
                    TonKhoHienTai = sp.SoLuongTon
                });
            }
        }

        public void UpdateCartQuantity(string maTK, string maSP, int soLuongMoi)
        {
            if (soLuongMoi < 1)
            {
                throw new ArgumentException("Số lượng sản phẩm phải lớn hơn hoặc bằng 1.");
            }

            List<CartItem> cart = GetOrCreateCart(maTK);
            CartItem existing = cart.FirstOrDefault(x =>
                string.Equals(x.MaSP, maSP, StringComparison.OrdinalIgnoreCase));

            if (existing == null)
            {
                throw new KeyNotFoundException("Sản phẩm không có trong giỏ hàng.");
            }

            SanPham sp = _sanPhamRepo.GetById(maSP);
            if (sp == null || sp.SoLuongTon <= 0)
            {
                throw new InvalidOperationException("Sản phẩm đã hết hàng hoặc ngừng kinh doanh.");
            }
            if (soLuongMoi > sp.SoLuongTon)
            {
                throw new InvalidOperationException(
                    string.Format("Số lượng vượt quá tồn kho hiện có ({0}).", sp.SoLuongTon));
            }

            existing.SoLuong = soLuongMoi;
            existing.DonGia = sp.GiaBan;
            existing.TonKhoHienTai = sp.SoLuongTon;
        }

        public void RemoveFromCart(string maTK, string maSP)
        {
            List<CartItem> cart = GetOrCreateCart(maTK);
            CartItem existing = cart.FirstOrDefault(x =>
                string.Equals(x.MaSP, maSP, StringComparison.OrdinalIgnoreCase));

            if (existing != null)
            {
                cart.Remove(existing);
            }
        }

        public void ClearCart(string maTK)
        {
            GetOrCreateCart(maTK).Clear();
        }

        #endregion

        #region ĐẶT HÀNG & QUẢN LÝ ĐƠN HÀNG CÁ NHÂN

        /// <summary>
        /// Đặt hàng từ giỏ hàng của khách hàng:
        /// - Chỉ kiểm tra tồn kho, KHÔNG trừ tồn kho khi đặt.
        /// - Lưu đơn hàng + chi tiết vào SQL Server bằng SqlTransaction với trạng thái ChoXacNhan.
        /// - Làm rỗng giỏ hàng sau khi đặt thành công.
        /// </summary>
        public string DatHang(string maTK, string tenNguoiNhan, string soDienThoai, string diaChiGiao, string phuongThucTT, string ghiChu)
        {
            if (string.IsNullOrWhiteSpace(maTK))
            {
                throw new UnauthorizedAccessException("Vui lòng đăng nhập tài khoản khách hàng.");
            }

            List<CartItem> cart = GetOrCreateCart(maTK);
            if (cart.Count == 0)
            {
                throw new InvalidOperationException("Giỏ hàng đang trống. Vui lòng chọn sản phẩm trước khi đặt hàng.");
            }

            string ghiChuDayDu = string.IsNullOrWhiteSpace(phuongThucTT)
                ? (ghiChu ?? string.Empty).Trim()
                : string.Format("[Thanh toán: {0}] {1}", phuongThucTT.Trim(), (ghiChu ?? string.Empty).Trim()).Trim();

            DonHang donHang = new DonHang
            {
                MaDH = _donHangService.GenerateNewMaDH(),
                NgayDat = DateTime.Now,
                TenKhachHang = (tenNguoiNhan ?? string.Empty).Trim(),
                SoDienThoai = (soDienThoai ?? string.Empty).Trim(),
                DiaChiGiao = (diaChiGiao ?? string.Empty).Trim(),
                MaTK = maTK.Trim(),
                GhiChu = ghiChuDayDu,
                ChiTiet = cart.Select(c => new ChiTietDonHang
                {
                    MaSP = c.MaSP,
                    TenSP = c.TenSP,
                    SoLuong = c.SoLuong,
                    DonGiaBan = c.DonGia,
                    ThanhTien = c.ThanhTien
                }).ToList()
            };

            // DonHangService.TaoDonHang kiểm tra tồn kho và lưu vào SQL Server bằng SqlTransaction, KHÔNG trừ tồn kho
            _donHangService.TaoDonHang(donHang);

            ClearCart(maTK);
            return donHang.MaDH;
        }

        /// <summary>
        /// Lấy danh sách đơn hàng của chính khách hàng đang đăng nhập.
        /// </summary>
        public List<DonHang> GetMyOrders(string maTK)
        {
            if (string.IsNullOrWhiteSpace(maTK))
            {
                throw new UnauthorizedAccessException("Không xác định được tài khoản khách hàng.");
            }

            return _donHangRepo.GetByMaTK(maTK.Trim());
        }

        /// <summary>
        /// Xem chi tiết đơn hàng, kiểm tra quyền sở hữu ngay trong Service.
        /// </summary>
        public DonHang GetMyOrderDetail(string maDH, string maTK)
        {
            if (string.IsNullOrWhiteSpace(maTK))
            {
                throw new UnauthorizedAccessException("Không xác định được tài khoản khách hàng.");
            }

            DonHang dh = _donHangRepo.GetByIdAndMaTK(maDH, maTK);
            if (dh == null)
            {
                throw new UnauthorizedAccessException(
                    "Đơn hàng không tồn tại hoặc bạn không có quyền xem đơn hàng của người khác.");
            }

            return dh;
        }

        /// <summary>
        /// Khách hàng hủy đơn hàng của chính mình (chỉ cho phép khi đang ở trạng thái ChoXacNhan).
        /// </summary>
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
            {
                throw new InvalidOperationException("Không thể hủy đơn hàng do trạng thái đã thay đổi.");
            }
        }

        /// <summary>
        /// Khách hàng xác nhận đã nhận hàng (chỉ cho phép khi đơn đã xuất kho: DaXuatKho -> HoanThanh).
        /// </summary>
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
            {
                throw new InvalidOperationException("Không thể cập nhật trạng thái nhận hàng.");
            }
        }

        #endregion
    }
}
