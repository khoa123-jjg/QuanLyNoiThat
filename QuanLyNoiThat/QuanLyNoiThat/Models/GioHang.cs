using System;
using System.Collections.Generic;

namespace QuanLyNoiThat.Models
{
    /// <summary>
    /// Đại diện cho giỏ hàng của khách hàng lưu trong SQL Server (dbo.GioHang).
    /// </summary>
    public class GioHang
    {
        public long MaGioHang { get; set; }
        public string MaTK { get; set; }
        public DateTime NgayTao { get; set; }
        public DateTime? NgayCapNhat { get; set; }
        public List<ChiTietGioHang> ChiTiet { get; set; }

        public GioHang()
        {
            ChiTiet = new List<ChiTietGioHang>();
        }
    }
}
