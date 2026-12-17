
using System.Collections.Generic;
using QuanLyNoiThat.DataAccess;
using QuanLyNoiThat.Models;

namespace QuanLyNoiThat.Services
{
    /// <summary>
    /// Dữ liệu tổng hợp hiển thị trên Dashboard.
    /// </summary>
    public class DashboardSummary
    {
        public int TongSanPham { get; set; }

        public int TongDanhMuc { get; set; }

        public int TongNhaCungCap { get; set; }

        public int TongSoLuongTon { get; set; }

        public List<SanPham> SanPhamSapHet { get; set; }
    }

    /// <summary>
    /// Dịch vụ tổng hợp số liệu thống kê
    /// trực tiếp từ SQL Server.
    /// </summary>
    public class DashboardService
    {
        private readonly DashboardSqlRepository _dashboardRepo =
            new DashboardSqlRepository();

        /// <summary>
        /// Lấy toàn bộ số liệu tổng quan từ SQL Server.
        /// </summary>
        public DashboardSummary GetSummary()
        {
            return new DashboardSummary
            {
                TongSanPham = _dashboardRepo.CountSanPham(),

                TongDanhMuc = _dashboardRepo.CountDanhMuc(),

                TongNhaCungCap = _dashboardRepo.CountNhaCungCap(),

                TongSoLuongTon = _dashboardRepo.SumSoLuongTon(),

                SanPhamSapHet = _dashboardRepo.GetSanPhamSapHet()
            };
        }
    }
}
