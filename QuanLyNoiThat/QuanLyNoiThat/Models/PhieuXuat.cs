using System;
using System.Collections.Generic;

namespace QuanLyNoiThat.Models
{
    /// <summary>
    /// Đại diện cho phiếu xuất kho gắn với đơn hàng (dbo.PhieuXuat).
    /// </summary>
    public class PhieuXuat
    {
        public string MaPX { get; set; }
        public DateTime NgayXuat { get; set; }
        public string MaDH { get; set; }
        public string MaKho { get; set; }
        public string TenKho { get; set; }
        public string MaTK { get; set; }
        public string TenNguoiLap { get; set; }
        public string TrangThai { get; set; }

        public List<ChiTietPhieuXuat> ChiTiet { get; set; }

        public PhieuXuat()
        {
            ChiTiet = new List<ChiTietPhieuXuat>();
        }
    }
}
