
using System;
using System.Collections.Generic;
using System.Linq;
using QuanLyNoiThat.DataAccess;
using QuanLyNoiThat.Models;

namespace QuanLyNoiThat.Services
{
    public class DonHangService
    {
        // Phải khớp với CHECK constraint trong SQL Server.
        public const string TrangThaiChoXacNhan = "ChoXacNhan";
        public const string TrangThaiDaXacNhan = "DaXacNhan";
        public const string TrangThaiDaHuy = "DaHuy";

        private readonly DonHangSqlRepository _donHangRepo =
            new DonHangSqlRepository();

        private readonly SanPhamSqlRepository _sanPhamRepo =
            new SanPhamSqlRepository();

        public List<DonHang> GetAll()
        {
            return _donHangRepo.GetAll();
        }

        public DonHang GetById(string maDH)
        {
            return _donHangRepo.GetById(maDH);
        }

        // Giữ tên phương thức để không phải sửa UC_DonHang.
        public DonHang TimTheoMaBangXPath(string maDH)
        {
            return _donHangRepo.GetById(maDH);
        }

        public List<DonHang> LocTheoTrangThaiBangXPath(string trangThai)
        {
            return _donHangRepo.FilterByStatus(trangThai);
        }

        public List<ChiTietDonHang> LayChiTietBangXPath(string maDH)
        {
            return _donHangRepo.GetDetails(maDH);
        }

        public string GenerateNewMaDH()
        {
            return _donHangRepo.GenerateNewMaDH();
        }

        public void TaoDonHang(DonHang donHang)
        {
            if (donHang == null)
                throw new ArgumentNullException("donHang");

            if (string.IsNullOrWhiteSpace(donHang.TenKhachHang))
                throw new ArgumentException("Vui lòng nhập tên khách hàng / người nhận.");

            if (string.IsNullOrWhiteSpace(donHang.SoDienThoai))
                throw new ArgumentException("Vui lòng nhập số điện thoại người nhận.");

            if (string.IsNullOrWhiteSpace(donHang.DiaChiGiao))
                throw new ArgumentException("Vui lòng nhập địa chỉ giao hàng.");

            if (donHang.ChiTiet == null || donHang.ChiTiet.Count == 0)
                throw new ArgumentException("Đơn hàng phải có ít nhất một sản phẩm.");

            if (string.IsNullOrWhiteSpace(donHang.MaDH))
                donHang.MaDH = _donHangRepo.GenerateNewMaDH();

            HashSet<string> maDaCo =
                new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            decimal tongTien = 0;

            foreach (ChiTietDonHang ct in donHang.ChiTiet)
            {
                if (string.IsNullOrWhiteSpace(ct.MaSP))
                    throw new ArgumentException("Chi tiết đơn hàng thiếu mã sản phẩm.");

                if (!maDaCo.Add(ct.MaSP.Trim()))
                    throw new InvalidOperationException(
                        "Sản phẩm " + ct.MaSP + " bị trùng trong đơn hàng.");

                if (ct.SoLuong <= 0)
                    throw new ArgumentException("Số lượng sản phẩm phải lớn hơn 0.");

                SanPham sp = _sanPhamRepo.GetById(ct.MaSP.Trim());

                if (sp == null)
                    throw new KeyNotFoundException(
                        "Không tìm thấy sản phẩm " + ct.MaSP + " trong SQL Server.");

                if (ct.SoLuong > sp.SoLuongTon)
                    throw new InvalidOperationException(
                        "Sản phẩm " + sp.TenSP +
                        " không đủ tồn kho. Hiện có: " + sp.SoLuongTon);

                ct.TenSP = sp.TenSP;
                ct.DonGiaBan = sp.GiaBan;
                ct.ThanhTien = ct.SoLuong * ct.DonGiaBan;

                tongTien += ct.ThanhTien;
            }

            donHang.TongTien = tongTien;
            donHang.TrangThai = TrangThaiChoXacNhan;

            if (donHang.NgayDat == default(DateTime))
                donHang.NgayDat = DateTime.Now;

            _donHangRepo.Add(donHang);
        }

        public void XacNhanDonHang(string maDH)
        {
            if (string.IsNullOrWhiteSpace(maDH))
                throw new ArgumentException("Vui lòng chọn đơn hàng cần xác nhận.");

            _donHangRepo.ConfirmOrder(maDH.Trim(), "");
        }
    }
}
