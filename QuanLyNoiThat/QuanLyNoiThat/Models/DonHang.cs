using System;
using System.Collections.Generic;

namespace QuanLyNoiThat.Models
{
    /// <summary>
    /// Đại diện cho đơn hàng bán ra của cửa hàng nội thất.
    /// </summary>
    public class DonHang
    {
        public string MaDH { get; set; }
        public DateTime NgayDat { get; set; }
        public string TenKhachHang { get; set; }
        public string SoDienThoai { get; set; }
        public string DiaChiGiao { get; set; }
        public string MaTK { get; set; }
        public string TrangThai { get; set; }
        public string PhuongThucThanhToan { get; set; }
        public string GhiChu { get; set; }
        public decimal TongTien { get; set; }

        /// <summary>
        /// Danh sách các dòng chi tiết sản phẩm thuộc đơn hàng.
        /// </summary>
        public List<ChiTietDonHang> ChiTiet { get; set; }

        public DonHang()
        {
            ChiTiet = new List<ChiTietDonHang>();
        }
    }
}
