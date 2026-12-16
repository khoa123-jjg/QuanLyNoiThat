using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Xml;
using QuanLyNoiThat.Models;

namespace QuanLyNoiThat.DataAccess
{
    /// <summary>
    /// Lớp truy vấn dữ liệu XML thực tế bằng biểu thức XPath (System.Xml.XmlDocument).
    /// </summary>
    public class XmlXPathHelper
    {
        private const string UpperChars = "ABCDEFGHIJKLMNOPQRSTUVWXYZÀÁÂÃÈÉÊÌÍÒÓÔÕÙÚÝĂĐĨŨƠƯẠẢẤẦẨẪẬẮẰẲẴẶẸẺẼỀỀỂỄỆỈỊỌỎỐỒỔỖỘỚỜỞỠỢỤỦỨỪỬỮỰỲỴỶỸ";
        private const string LowerChars = "abcdefghijklmnopqrstuvwxyzàáâãèéêìíòóôõùúýăđĩũơưạảấầẩẫậắằẳẵặẹẻẽềềểễệỉịọỏốồổỗộớờởỡợụủứừửữựỳỵỷỹ";

        /// <summary>
        /// Tạo chuỗi literal an toàn cho biểu thức XPath khi đầu vào có chứa dấu nháy đơn hoặc nháy kép.
        /// </summary>
        public static string EscapeXPathLiteral(string value)
        {
            if (value == null)
            {
                return "''";
            }

            if (!value.Contains("'"))
            {
                return "'" + value + "'";
            }

            if (!value.Contains("\""))
            {
                return "\"" + value + "\"";
            }

            // Nếu chuỗi chứa cả ' và ", ghép bằng hàm concat() của XPath 1.0
            StringBuilder sb = new StringBuilder("concat(");
            string[] parts = value.Split('\'');
            for (int i = 0; i < parts.Length; i++)
            {
                if (i > 0)
                {
                    sb.Append(", \"'\", ");
                }
                sb.Append("'").Append(parts[i]).Append("'");
            }
            sb.Append(")");
            return sb.ToString();
        }

        private static XmlDocument LoadXmlDocument(string fileName, string rootName)
        {
            XmlHelper.EnsureFileExists(fileName, rootName);
            string filePath = XmlHelper.GetFilePath(fileName);

            XmlDocument xmlDoc = new XmlDocument();
            xmlDoc.Load(filePath);
            return xmlDoc;
        }

        /// <summary>
        /// 1. Tìm sản phẩm theo mã bằng XPath.
        /// </summary>
        public SanPham TimSanPhamTheoMa(string maSP)
        {
            if (string.IsNullOrWhiteSpace(maSP))
            {
                return null;
            }

            XmlDocument xmlDoc = LoadXmlDocument("SanPham.xml", "SanPhams");
            string literal = EscapeXPathLiteral(maSP.Trim().ToLowerInvariant());
            string xpath = string.Format(
                "//SanPhams/SanPham[translate(@maSP, '{0}', '{1}') = {2}]",
                UpperChars, LowerChars, literal);

            XmlNode node = xmlDoc.SelectSingleNode(xpath);
            return node != null ? MapSanPham(node) : null;
        }

        /// <summary>
        /// 2. Tìm sản phẩm theo tên bằng XPath (tìm gần đúng, không phân biệt hoa thường).
        /// </summary>
        public List<SanPham> TimSanPhamTheoTen(string tenSP)
        {
            XmlDocument xmlDoc = LoadXmlDocument("SanPham.xml", "SanPhams");
            string xpath;

            if (string.IsNullOrWhiteSpace(tenSP))
            {
                xpath = "//SanPhams/SanPham";
            }
            else
            {
                string literal = EscapeXPathLiteral(tenSP.Trim().ToLowerInvariant());
                xpath = string.Format(
                    "//SanPhams/SanPham[contains(translate(TenSP, '{0}', '{1}'), {2})]",
                    UpperChars, LowerChars, literal);
            }

            XmlNodeList nodes = xmlDoc.SelectNodes(xpath);
            return MapSanPhamList(nodes);
        }

        /// <summary>
        /// 3. Lọc sản phẩm theo mã danh mục bằng XPath.
        /// </summary>
        public List<SanPham> LocSanPhamTheoDanhMuc(string maDM)
        {
            XmlDocument xmlDoc = LoadXmlDocument("SanPham.xml", "SanPhams");
            string xpath;

            if (string.IsNullOrWhiteSpace(maDM) || string.Equals(maDM, "ALL", StringComparison.OrdinalIgnoreCase))
            {
                xpath = "//SanPhams/SanPham";
            }
            else
            {
                string literal = EscapeXPathLiteral(maDM.Trim().ToLowerInvariant());
                xpath = string.Format(
                    "//SanPhams/SanPham[translate(MaDM, '{0}', '{1}') = {2}]",
                    UpperChars, LowerChars, literal);
            }

            XmlNodeList nodes = xmlDoc.SelectNodes(xpath);
            return MapSanPhamList(nodes);
        }

        /// <summary>
        /// 4. Tìm đơn hàng theo mã đơn hàng bằng XPath.
        /// </summary>
        public DonHang TimDonHangTheoMa(string maDH)
        {
            if (string.IsNullOrWhiteSpace(maDH))
            {
                return null;
            }

            XmlDocument xmlDoc = LoadXmlDocument("DonHang.xml", "DonHangs");
            string literal = EscapeXPathLiteral(maDH.Trim().ToLowerInvariant());
            string xpath = string.Format(
                "//DonHangs/DonHang[translate(@maDH, '{0}', '{1}') = {2}]",
                UpperChars, LowerChars, literal);

            XmlNode node = xmlDoc.SelectSingleNode(xpath);
            return node != null ? MapDonHang(node) : null;
        }

        /// <summary>
        /// 5. Lọc đơn hàng theo trạng thái bằng XPath.
        /// </summary>
        public List<DonHang> LocDonHangTheoTrangThai(string trangThai)
        {
            XmlDocument xmlDoc = LoadXmlDocument("DonHang.xml", "DonHangs");
            string xpath;

            if (string.IsNullOrWhiteSpace(trangThai) || string.Equals(trangThai, "Tất cả", StringComparison.OrdinalIgnoreCase))
            {
                xpath = "//DonHangs/DonHang";
            }
            else
            {
                string literal = EscapeXPathLiteral(trangThai.Trim().ToLowerInvariant());
                xpath = string.Format(
                    "//DonHangs/DonHang[translate(TrangThai, '{0}', '{1}') = {2}]",
                    UpperChars, LowerChars, literal);
            }

            XmlNodeList nodes = xmlDoc.SelectNodes(xpath);
            List<DonHang> result = new List<DonHang>();
            if (nodes != null)
            {
                foreach (XmlNode node in nodes)
                {
                    result.Add(MapDonHang(node));
                }
            }
            return result;
        }

        /// <summary>
        /// 6. Lấy danh sách chi tiết của một đơn hàng bằng XPath.
        /// </summary>
        public List<ChiTietDonHang> LayChiTietDonHang(string maDH)
        {
            List<ChiTietDonHang> list = new List<ChiTietDonHang>();
            if (string.IsNullOrWhiteSpace(maDH))
            {
                return list;
            }

            XmlDocument xmlDoc = LoadXmlDocument("DonHang.xml", "DonHangs");
            string literal = EscapeXPathLiteral(maDH.Trim().ToLowerInvariant());
            string xpath = string.Format(
                "//DonHangs/DonHang[translate(@maDH, '{0}', '{1}') = {2}]/ChiTietDonHangs/ChiTietDonHang",
                UpperChars, LowerChars, literal);

            XmlNodeList nodes = xmlDoc.SelectNodes(xpath);
            if (nodes != null)
            {
                foreach (XmlNode ctNode in nodes)
                {
                    list.Add(MapChiTietDonHang(ctNode));
                }
            }
            return list;
        }

        private static string GetElementText(XmlNode parent, string childName)
        {
            XmlNode child = parent.SelectSingleNode(childName);
            return child != null ? child.InnerText.Trim() : string.Empty;
        }

        private static List<SanPham> MapSanPhamList(XmlNodeList nodes)
        {
            List<SanPham> list = new List<SanPham>();
            if (nodes != null)
            {
                foreach (XmlNode node in nodes)
                {
                    list.Add(MapSanPham(node));
                }
            }
            return list;
        }

        private static SanPham MapSanPham(XmlNode node)
        {
            decimal giaNhap = 0m;
            decimal giaBan = 0m;
            int soLuongTon = 0;

            decimal.TryParse(GetElementText(node, "GiaNhap"), NumberStyles.Any, CultureInfo.InvariantCulture, out giaNhap);
            decimal.TryParse(GetElementText(node, "GiaBan"), NumberStyles.Any, CultureInfo.InvariantCulture, out giaBan);
            int.TryParse(GetElementText(node, "SoLuongTon"), NumberStyles.Integer, CultureInfo.InvariantCulture, out soLuongTon);

            string maSP = node.Attributes != null && node.Attributes["maSP"] != null
                ? node.Attributes["maSP"].Value.Trim()
                : string.Empty;

            return new SanPham
            {
                MaSP = maSP,
                TenSP = GetElementText(node, "TenSP"),
                MaDM = GetElementText(node, "MaDM"),
                MaNCC = GetElementText(node, "MaNCC"),
                ChatLieu = GetElementText(node, "ChatLieu"),
                KichThuoc = GetElementText(node, "KichThuoc"),
                MauSac = GetElementText(node, "MauSac"),
                GiaNhap = giaNhap,
                GiaBan = giaBan,
                SoLuongTon = soLuongTon,
                DonViTinh = GetElementText(node, "DonViTinh"),
                HinhAnh = GetElementText(node, "HinhAnh")
            };
        }

        private static DonHang MapDonHang(XmlNode node)
        {
            DateTime ngayDat = DateTime.Now;
            DateTime.TryParse(GetElementText(node, "NgayDat"), CultureInfo.InvariantCulture, DateTimeStyles.None, out ngayDat);

            decimal tongTien = 0m;
            decimal.TryParse(GetElementText(node, "TongTien"), NumberStyles.Any, CultureInfo.InvariantCulture, out tongTien);

            string maDH = node.Attributes != null && node.Attributes["maDH"] != null
                ? node.Attributes["maDH"].Value.Trim()
                : string.Empty;

            DonHang dh = new DonHang
            {
                MaDH = maDH,
                NgayDat = ngayDat,
                TenKhachHang = GetElementText(node, "TenKhachHang"),
                SoDienThoai = GetElementText(node, "SoDienThoai"),
                DiaChiGiao = GetElementText(node, "DiaChiGiao"),
                MaTK = GetElementText(node, "MaTK"),
                TrangThai = GetElementText(node, "TrangThai"),
                GhiChu = GetElementText(node, "GhiChu"),
                TongTien = tongTien
            };

            XmlNodeList ctNodes = node.SelectNodes("ChiTietDonHangs/ChiTietDonHang");
            if (ctNodes != null)
            {
                foreach (XmlNode ctNode in ctNodes)
                {
                    dh.ChiTiet.Add(MapChiTietDonHang(ctNode));
                }
            }

            return dh;
        }

        private static ChiTietDonHang MapChiTietDonHang(XmlNode ctNode)
        {
            int soLuong = 0;
            decimal donGia = 0m;
            decimal thanhTien = 0m;

            int.TryParse(GetElementText(ctNode, "SoLuong"), NumberStyles.Integer, CultureInfo.InvariantCulture, out soLuong);
            decimal.TryParse(GetElementText(ctNode, "DonGiaBan"), NumberStyles.Any, CultureInfo.InvariantCulture, out donGia);
            decimal.TryParse(GetElementText(ctNode, "ThanhTien"), NumberStyles.Any, CultureInfo.InvariantCulture, out thanhTien);

            return new ChiTietDonHang
            {
                MaSP = GetElementText(ctNode, "MaSP"),
                TenSP = GetElementText(ctNode, "TenSP"),
                SoLuong = soLuong,
                DonGiaBan = donGia,
                ThanhTien = thanhTien
            };
        }
    }
}
