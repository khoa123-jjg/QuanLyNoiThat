using System;

namespace QuanLyNoiThat.Models
{
    /// <summary>
    /// Đại diện cho địa chỉ nhận hàng của khách hàng (dbo.DiaChi).
    /// </summary>
    public class DiaChi
    {
        public long MaDiaChi { get; set; }
        public string MaTK { get; set; }
        public string TenNguoiNhan { get; set; }
        public string SoDienThoai { get; set; }
        public string DiaChiChiTiet { get; set; }
        public bool LaMacDinh { get; set; }

        public string HienThi
        {
            get
            {
                return string.Format("{0}{1} | {2} | {3}",
                    LaMacDinh ? "[Mặc định] " : "",
                    TenNguoiNhan,
                    SoDienThoai,
                    DiaChiChiTiet);
            }
        }
    }
}
