using System;

namespace QuanLyNoiThat.Models
{
    /// <summary>
    /// Lưu vết mỗi lần thay đổi trạng thái đơn hàng trong dbo.LichSuTrangThaiDonHang.
    /// </summary>
    public class LichSuTrangThaiDonHang
    {
        public long MaLichSu { get; set; }
        public string MaDH { get; set; }
        public string TrangThaiCu { get; set; }
        public string TrangThaiMoi { get; set; }
        public string MaTKThucHien { get; set; }
        public string TenNguoiThucHien { get; set; }
        public DateTime ThoiGian { get; set; }
        public string GhiChu { get; set; }
    }
}
