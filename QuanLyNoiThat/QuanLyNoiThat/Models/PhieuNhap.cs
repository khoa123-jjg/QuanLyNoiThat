using System;
using System.Collections.Generic;

namespace QuanLyNoiThat.Models
{
    /// <summary>
    /// Đại diện cho phiếu nhập kho hàng hóa từ nhà cung cấp (dbo.PhieuNhap).
    /// </summary>
    public class PhieuNhap
    {
        public string MaPN { get; set; }
        public DateTime NgayNhap { get; set; }
        public string MaNCC { get; set; }
        public string TenNCC { get; set; }
        public string MaTK { get; set; }
        public string TenNguoiLap { get; set; }
        public string MaKho { get; set; }
        public string TenKho { get; set; }
        public string TrangThai { get; set; }
        public decimal TongTien { get; set; }

        /// <summary>
        /// Danh sách sản phẩm được nhập trong phiếu.
        /// </summary>
        public List<ChiTietPhieuNhap> ChiTiet { get; set; }

        public PhieuNhap()
        {
            ChiTiet = new List<ChiTietPhieuNhap>();
        }
    }
}
