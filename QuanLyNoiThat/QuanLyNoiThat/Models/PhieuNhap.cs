using System;
using System.Collections.Generic;

namespace QuanLyNoiThat.Models
{
    /// <summary>
    /// Đại diện cho một dòng chi tiết sản phẩm trong phiếu nhập kho.
    /// </summary>
    public class ChiTietPhieuNhap
    {
        public string MaSP { get; set; }
        public int SoLuong { get; set; }
        public decimal DonGiaNhap { get; set; }
        public decimal ThanhTien { get; set; }
    }

    /// <summary>
    /// Đại diện cho phiếu nhập kho hàng hóa từ nhà cung cấp.
    /// </summary>
    public class PhieuNhap
    {
        public string MaPN { get; set; }
        public DateTime NgayNhap { get; set; }
        public string MaNCC { get; set; }
        public string MaTK { get; set; }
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
