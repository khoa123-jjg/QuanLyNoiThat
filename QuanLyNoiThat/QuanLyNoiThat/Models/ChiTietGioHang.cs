using System;

namespace QuanLyNoiThat.Models
{
    /// <summary>
    /// Đại diện cho một dòng sản phẩm trong giỏ hàng SQL Server (dbo.ChiTietGioHang).
    /// </summary>
    public class ChiTietGioHang
    {
        public long MaChiTietGioHang { get; set; }
        public long MaGioHang { get; set; }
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
}
