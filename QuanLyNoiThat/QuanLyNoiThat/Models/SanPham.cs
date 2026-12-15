using System;

namespace QuanLyNoiThat.Models
{
    /// <summary>
    /// Đại diện cho một sản phẩm nội thất trong cửa hàng.
    /// </summary>
    public class SanPham
    {
        public string MaSP { get; set; }
        public string TenSP { get; set; }
        public string MaDM { get; set; }
        public string MaNCC { get; set; }
        public string ChatLieu { get; set; }
        public string KichThuoc { get; set; }
        public string MauSac { get; set; }
        public decimal GiaNhap { get; set; }
        public decimal GiaBan { get; set; }
        public int SoLuongTon { get; set; }
        public string DonViTinh { get; set; }
        public string HinhAnh { get; set; }
    }
}
