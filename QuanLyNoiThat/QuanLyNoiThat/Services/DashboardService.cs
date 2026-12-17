using System.Collections.Generic;
using QuanLyNoiThat.DataAccess;
using QuanLyNoiThat.Models;

namespace QuanLyNoiThat.Services
{
    /// <summary>
    /// Dữ liệu tổng hợp hiển thị trên Dashboard Admin từ SQL Server.
    /// </summary>
    public class DashboardSummary
    {
        public int TongSanPham { get; set; }
        public int TongDanhMuc { get; set; }
        public int TongNhaCungCap { get; set; }
        public int TongTaiKhoan { get; set; }

        public int TongDonHang { get; set; }
        public int DonChoXacNhan { get; set; }
        public int DonDangChuanBi { get; set; }
        public int DonDaXuatKho { get; set; }
        public int DonHoanThanh { get; set; }
        public int DonDaHuy { get; set; }

        public int TongSoLuongTon { get; set; }
        public decimal TongDoanhThu { get; set; }
        public decimal TongGiaTriNhapKho { get; set; }
        public decimal GiaTriHangTonKho { get; set; }

        public List<SanPham> SanPhamSapHet { get; set; }
    }

    /// <summary>
    /// Dịch vụ tổng hợp số liệu thống kê trực tiếp từ SQL Server.
    /// </summary>
    public class DashboardService
    {
        private readonly DashboardSqlRepository _dashboardRepo = new DashboardSqlRepository();

        public DashboardSummary GetSummary()
        {
            return new DashboardSummary
            {
                TongSanPham = _dashboardRepo.CountSanPham(),
                TongDanhMuc = _dashboardRepo.CountDanhMuc(),
                TongNhaCungCap = _dashboardRepo.CountNhaCungCap(),
                TongTaiKhoan = _dashboardRepo.CountTaiKhoan(),
                TongDonHang = _dashboardRepo.CountDonHang(),
                DonChoXacNhan = _dashboardRepo.CountDonHang("ChoXacNhan"),
                DonDangChuanBi = _dashboardRepo.CountDonHang("DangChuanBi"),
                DonDaXuatKho = _dashboardRepo.CountDonHang("DaXuatKho"),
                DonHoanThanh = _dashboardRepo.CountDonHang("HoanThanh"),
                DonDaHuy = _dashboardRepo.CountDonHang("DaHuy"),
                TongSoLuongTon = _dashboardRepo.SumSoLuongTon(),
                TongDoanhThu = _dashboardRepo.GetTongDoanhThuHoanThanh(),
                TongGiaTriNhapKho = _dashboardRepo.GetTongGiaTriNhapKho(),
                GiaTriHangTonKho = _dashboardRepo.GetGiaTriHangTonKho(),
                SanPhamSapHet = _dashboardRepo.GetSanPhamSapHet()
            };
        }
    }
}
