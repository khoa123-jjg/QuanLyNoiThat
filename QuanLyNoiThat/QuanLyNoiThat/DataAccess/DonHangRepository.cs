using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Xml.Linq;
using QuanLyNoiThat.Models;

namespace QuanLyNoiThat.DataAccess
{
    /// <summary>
    /// Lớp truy xuất dữ liệu đơn hàng trực tiếp trên file DonHang.xml.
    /// </summary>
    public class DonHangRepository
    {
        private const string FileName = "DonHang.xml";
        private const string RootName = "DonHangs";

        /// <summary>
        /// Lấy toàn bộ danh sách đơn hàng từ DonHang.xml.
        /// </summary>
        public List<DonHang> GetAll()
        {
            XDocument doc = XmlHelper.LoadXml(FileName, RootName);
            List<DonHang> danhSach = new List<DonHang>();

            foreach (XElement el in doc.Root.Elements("DonHang"))
            {
                danhSach.Add(MapFromElement(el));
            }

            return danhSach;
        }

        /// <summary>
        /// Tìm đơn hàng theo mã đơn hàng.
        /// </summary>
        public DonHang GetById(string maDH)
        {
            if (string.IsNullOrWhiteSpace(maDH))
            {
                return null;
            }

            string maCanTim = maDH.Trim();
            XDocument doc = XmlHelper.LoadXml(FileName, RootName);

            XElement el = doc.Root.Elements("DonHang")
                .FirstOrDefault(x => string.Equals(
                    (string)x.Attribute("maDH"),
                    maCanTim,
                    StringComparison.OrdinalIgnoreCase));

            return el != null ? MapFromElement(el) : null;
        }

        /// <summary>
        /// Tự động sinh mã đơn hàng mới không trùng lặp (VD: DH002, DH003...).
        /// </summary>
        public string GenerateNewMaDH()
        {
            List<DonHang> all = GetAll();
            int maxNum = 0;

            foreach (DonHang dh in all)
            {
                if (!string.IsNullOrEmpty(dh.MaDH) && dh.MaDH.StartsWith("DH", StringComparison.OrdinalIgnoreCase))
                {
                    int num;
                    if (int.TryParse(dh.MaDH.Substring(2), out num) && num > maxNum)
                    {
                        maxNum = num;
                    }
                }
            }

            string candidate;
            do
            {
                maxNum++;
                candidate = "DH" + maxNum.ToString("D3");
            }
            while (all.Any(d => string.Equals(d.MaDH, candidate, StringComparison.OrdinalIgnoreCase)));

            return candidate;
        }

        /// <summary>
        /// Thêm mới một đơn hàng và danh sách chi tiết vào DonHang.xml.
        /// </summary>
        public void Add(DonHang donHang)
        {
            if (donHang == null)
            {
                throw new ArgumentNullException("donHang", "Đơn hàng không được rỗng.");
            }
            if (string.IsNullOrWhiteSpace(donHang.MaDH))
            {
                throw new ArgumentException("Mã đơn hàng không được để trống.");
            }

            string maDH = donHang.MaDH.Trim();
            XDocument doc = XmlHelper.LoadXml(FileName, RootName);

            bool daTonTai = doc.Root.Elements("DonHang")
                .Any(x => string.Equals(
                    (string)x.Attribute("maDH"),
                    maDH,
                    StringComparison.OrdinalIgnoreCase));

            if (daTonTai)
            {
                throw new InvalidOperationException(
                    string.Format("Mã đơn hàng '{0}' đã tồn tại.", maDH));
            }

            XElement chiTietContainer = new XElement("ChiTietDonHangs");
            if (donHang.ChiTiet != null)
            {
                foreach (ChiTietDonHang ct in donHang.ChiTiet)
                {
                    chiTietContainer.Add(new XElement("ChiTietDonHang",
                        new XElement("MaSP", (ct.MaSP ?? string.Empty).Trim()),
                        new XElement("TenSP", (ct.TenSP ?? string.Empty).Trim()),
                        new XElement("SoLuong", ct.SoLuong.ToString(CultureInfo.InvariantCulture)),
                        new XElement("DonGiaBan", ct.DonGiaBan.ToString(CultureInfo.InvariantCulture)),
                        new XElement("ThanhTien", ct.ThanhTien.ToString(CultureInfo.InvariantCulture))
                    ));
                }
            }

            XElement newOrder = new XElement("DonHang",
                new XAttribute("maDH", maDH),
                new XElement("NgayDat", donHang.NgayDat.ToString("yyyy-MM-ddTHH:mm:ss")),
                new XElement("TenKhachHang", (donHang.TenKhachHang ?? string.Empty).Trim()),
                new XElement("SoDienThoai", (donHang.SoDienThoai ?? string.Empty).Trim()),
                new XElement("DiaChiGiao", (donHang.DiaChiGiao ?? string.Empty).Trim()),
                new XElement("MaTK", (donHang.MaTK ?? string.Empty).Trim()),
                new XElement("TrangThai", (donHang.TrangThai ?? "CHO_XAC_NHAN").Trim()),
                new XElement("GhiChu", (donHang.GhiChu ?? string.Empty).Trim()),
                new XElement("TongTien", donHang.TongTien.ToString(CultureInfo.InvariantCulture)),
                chiTietContainer
            );

            doc.Root.Add(newOrder);
            XmlHelper.SaveXml(FileName, doc);
        }

        /// <summary>
        /// Cập nhật trạng thái đơn hàng trong DonHang.xml.
        /// </summary>
        public void UpdateTrangThai(string maDH, string trangThaiMoi)
        {
            if (string.IsNullOrWhiteSpace(maDH))
            {
                throw new ArgumentException("Mã đơn hàng không được để trống.");
            }

            XDocument doc = XmlHelper.LoadXml(FileName, RootName);
            XElement existing = doc.Root.Elements("DonHang")
                .FirstOrDefault(x => string.Equals(
                    (string)x.Attribute("maDH"),
                    maDH.Trim(),
                    StringComparison.OrdinalIgnoreCase));

            if (existing == null)
            {
                throw new KeyNotFoundException(
                    string.Format("Không tìm thấy đơn hàng '{0}'.", maDH));
            }

            existing.SetElementValue("TrangThai", trangThaiMoi.Trim());
            XmlHelper.SaveXml(FileName, doc);
        }

        private static DonHang MapFromElement(XElement el)
        {
            DateTime ngayDat = DateTime.Now;
            string ngayDatText = (string)el.Element("NgayDat");
            if (!string.IsNullOrWhiteSpace(ngayDatText))
            {
                DateTime.TryParse(ngayDatText, CultureInfo.InvariantCulture, DateTimeStyles.None, out ngayDat);
            }

            decimal tongTien = 0;
            string tongTienText = (string)el.Element("TongTien") ?? "0";
            decimal.TryParse(tongTienText, NumberStyles.Any, CultureInfo.InvariantCulture, out tongTien);

            DonHang dh = new DonHang
            {
                MaDH = ((string)el.Attribute("maDH") ?? string.Empty).Trim(),
                NgayDat = ngayDat,
                TenKhachHang = ((string)el.Element("TenKhachHang") ?? string.Empty).Trim(),
                SoDienThoai = ((string)el.Element("SoDienThoai") ?? string.Empty).Trim(),
                DiaChiGiao = ((string)el.Element("DiaChiGiao") ?? string.Empty).Trim(),
                MaTK = ((string)el.Element("MaTK") ?? string.Empty).Trim(),
                TrangThai = ((string)el.Element("TrangThai") ?? string.Empty).Trim(),
                GhiChu = ((string)el.Element("GhiChu") ?? string.Empty).Trim(),
                TongTien = tongTien
            };

            XElement ctContainer = el.Element("ChiTietDonHangs");
            if (ctContainer != null)
            {
                foreach (XElement ctEl in ctContainer.Elements("ChiTietDonHang"))
                {
                    int soLuong = 0;
                    decimal donGia = 0;
                    decimal thanhTien = 0;

                    int.TryParse((string)ctEl.Element("SoLuong") ?? "0", NumberStyles.Integer, CultureInfo.InvariantCulture, out soLuong);
                    decimal.TryParse((string)ctEl.Element("DonGiaBan") ?? "0", NumberStyles.Any, CultureInfo.InvariantCulture, out donGia);
                    decimal.TryParse((string)ctEl.Element("ThanhTien") ?? "0", NumberStyles.Any, CultureInfo.InvariantCulture, out thanhTien);

                    dh.ChiTiet.Add(new ChiTietDonHang
                    {
                        MaSP = ((string)ctEl.Element("MaSP") ?? string.Empty).Trim(),
                        TenSP = ((string)ctEl.Element("TenSP") ?? string.Empty).Trim(),
                        SoLuong = soLuong,
                        DonGiaBan = donGia,
                        ThanhTien = thanhTien
                    });
                }
            }

            return dh;
        }
    }
}
