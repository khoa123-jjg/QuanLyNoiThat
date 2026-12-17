using System;

namespace QuanLyNoiThat.Models
{
    /// <summary>
    /// Đại diện cho một dòng chi tiết sản phẩm trong phiếu xuất kho (dbo.ChiTietPhieuXuat).
    /// </summary>
    public class ChiTietPhieuXuat
    {
        public string MaSP { get; set; }
        public string TenSP { get; set; }
        public int SoLuong { get; set; }
    }
}
