using System;

namespace QuanLyNoiThat.Models
{
    /// <summary>
    /// Đại diện cho một dòng chi tiết sản phẩm trong đơn hàng.
    /// </summary>
    public class ChiTietDonHang
    {
        public string MaSP { get; set; }
        public string TenSP { get; set; }
        public int SoLuong { get; set; }
        public decimal DonGiaBan { get; set; }

        /// <summary>
        /// Thành tiền = Số lượng * Đơn giá bán.
        /// </summary>
        public decimal ThanhTien { get; set; }
    }
}
