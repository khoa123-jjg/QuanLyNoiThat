using System.Collections.Generic;
using System.Linq;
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
    /// Dịch vụ tổng hợp số liệu thống kê cho màn hình Tổng quan từ các file XML.
    /// </summary>
    public class DashboardService
    {
        private readonly SanPhamRepository _sanPhamRepo = new SanPhamRepository();
        private readonly DanhMucRepository _danhMucRepo = new DanhMucRepository();
        private readonly NhaCungCapRepository _nccRepo = new NhaCungCapRepository();

        /// <summary>
        /// Đọc trực tiếp dữ liệu từ XML để tính các chỉ số tổng quan.
        /// </summary>
        public DashboardSummary GetSummary()
        {
            List<SanPham> sanPhams = _sanPhamRepo.GetAll();
            List<DanhMuc> danhMucs = _danhMucRepo.GetAll();
            List<NhaCungCap> nhaCungCaps = _nccRepo.GetAll();

            return new DashboardSummary
            {
                TongSanPham = sanPhams.Count,
                TongDanhMuc = danhMucs.Count,
                TongNhaCungCap = nhaCungCaps.Count,
                TongSoLuongTon = sanPhams.Sum(sp => sp.SoLuongTon),
                SanPhamSapHet = sanPhams.Where(sp => sp.SoLuongTon <= 10)
                    .OrderBy(sp => sp.SoLuongTon)
                    .ToList()
            };
        }
    }
}
