using System;

namespace QuanLyNoiThat.Models
{
    /// <summary>
    /// Đại diện cho một dòng chi tiết sản phẩm trong phiếu nhập kho (dbo.ChiTietPhieuNhap).
    /// </summary>
    public class ChiTietPhieuNhap
    {
        public string MaSP { get; set; }
        public string TenSP { get; set; }
        public int SoLuong { get; set; }
        public decimal DonGiaNhap { get; set; }
        public decimal ThanhTien { get; set; }
    }
}
