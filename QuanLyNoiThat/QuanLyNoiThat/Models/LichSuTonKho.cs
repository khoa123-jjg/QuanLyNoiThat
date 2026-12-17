using System;

namespace QuanLyNoiThat.Models
{
    /// <summary>
    /// Đại diện cho một bản ghi biến động tồn kho trong dbo.LichSuTonKho.
    /// </summary>
    public class LichSuTonKho
    {
        public long MaLichSu { get; set; }
        public string MaSP { get; set; }
        public string TenSP { get; set; }
        public string MaTK { get; set; }
        public string TenNguoiThucHien { get; set; }
        public string LoaiGiaoDich { get; set; }
        public int SoLuongThayDoi { get; set; }
        public string MaThamChieu { get; set; }
        public DateTime ThoiGian { get; set; }
        public string GhiChu { get; set; }
    }

    /// <summary>
    /// DTO hiển thị thông tin tồn kho sản phẩm kèm danh mục và nhà cung cấp.
    /// </summary>
    public class TonKhoItem
    {
        public string MaSP { get; set; }
        public string TenSP { get; set; }
        public string TenDM { get; set; }
        public string TenNCC { get; set; }
        public int SoLuongTon { get; set; }
        public string DonViTinh { get; set; }
        public decimal GiaNhap { get; set; }
        public decimal GiaBan { get; set; }
    }
}
