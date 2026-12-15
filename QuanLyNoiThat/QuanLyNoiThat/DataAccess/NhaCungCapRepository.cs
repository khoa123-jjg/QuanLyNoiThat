using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using QuanLyNoiThat.Models;

namespace QuanLyNoiThat.DataAccess
{
    /// <summary>
    /// Lớp truy xuất dữ liệu nhà cung cấp trực tiếp trên file NhaCungCap.xml.
    /// </summary>
    public class NhaCungCapRepository
    {
        private const string FileName = "NhaCungCap.xml";
        private const string RootName = "NhaCungCaps";

        /// <summary>
        /// Lấy toàn bộ nhà cung cấp từ NhaCungCap.xml.
        /// </summary>
        public List<NhaCungCap> GetAll()
        {
            XDocument doc = XmlHelper.LoadXml(FileName, RootName);
            List<NhaCungCap> danhSach = new List<NhaCungCap>();

            foreach (XElement el in doc.Root.Elements("NhaCungCap"))
            {
                danhSach.Add(MapFromElement(el));
            }

            return danhSach;
        }

        /// <summary>
        /// Tìm nhà cung cấp theo mã.
        /// </summary>
        public NhaCungCap GetById(string maNCC)
        {
            if (string.IsNullOrWhiteSpace(maNCC))
            {
                return null;
            }

            string maCanTim = maNCC.Trim();
            XDocument doc = XmlHelper.LoadXml(FileName, RootName);

            XElement el = doc.Root.Elements("NhaCungCap")
                .FirstOrDefault(x => string.Equals(
                    (string)x.Attribute("maNCC"),
                    maCanTim,
                    StringComparison.OrdinalIgnoreCase));

            return el != null ? MapFromElement(el) : null;
        }

        /// <summary>
        /// Thêm mới một nhà cung cấp vào NhaCungCap.xml.
        /// </summary>
        public void Add(NhaCungCap ncc)
        {
            ValidateNhaCungCap(ncc);

            string maNCC = ncc.MaNCC.Trim();
            XDocument doc = XmlHelper.LoadXml(FileName, RootName);

            bool daTonTai = doc.Root.Elements("NhaCungCap")
                .Any(x => string.Equals(
                    (string)x.Attribute("maNCC"),
                    maNCC,
                    StringComparison.OrdinalIgnoreCase));

            if (daTonTai)
            {
                throw new InvalidOperationException(
                    string.Format("Mã nhà cung cấp '{0}' đã tồn tại.", maNCC));
            }

            XElement newElement = new XElement("NhaCungCap",
                new XAttribute("maNCC", maNCC),
                new XElement("TenNCC", ncc.TenNCC.Trim()),
                new XElement("SoDienThoai", (ncc.SoDienThoai ?? string.Empty).Trim()),
                new XElement("DiaChi", (ncc.DiaChi ?? string.Empty).Trim()),
                new XElement("Email", (ncc.Email ?? string.Empty).Trim())
            );

            doc.Root.Add(newElement);
            XmlHelper.SaveXml(FileName, doc);
        }

        /// <summary>
        /// Cập nhật thông tin nhà cung cấp trong NhaCungCap.xml.
        /// </summary>
        public void Update(NhaCungCap ncc)
        {
            ValidateNhaCungCap(ncc);

            string maNCC = ncc.MaNCC.Trim();
            XDocument doc = XmlHelper.LoadXml(FileName, RootName);

            XElement existing = doc.Root.Elements("NhaCungCap")
                .FirstOrDefault(x => string.Equals(
                    (string)x.Attribute("maNCC"),
                    maNCC,
                    StringComparison.OrdinalIgnoreCase));

            if (existing == null)
            {
                throw new KeyNotFoundException(
                    string.Format("Không tìm thấy nhà cung cấp có mã '{0}'.", maNCC));
            }

            existing.SetElementValue("TenNCC", ncc.TenNCC.Trim());
            existing.SetElementValue("SoDienThoai", (ncc.SoDienThoai ?? string.Empty).Trim());
            existing.SetElementValue("DiaChi", (ncc.DiaChi ?? string.Empty).Trim());
            existing.SetElementValue("Email", (ncc.Email ?? string.Empty).Trim());

            XmlHelper.SaveXml(FileName, doc);
        }

        /// <summary>
        /// Xóa nhà cung cấp theo mã khỏi NhaCungCap.xml.
        /// </summary>
        public void Delete(string maNCC)
        {
            if (string.IsNullOrWhiteSpace(maNCC))
            {
                throw new ArgumentException("Mã nhà cung cấp cần xóa không được để trống.");
            }

            string maCanXoa = maNCC.Trim();
            XDocument doc = XmlHelper.LoadXml(FileName, RootName);

            XElement existing = doc.Root.Elements("NhaCungCap")
                .FirstOrDefault(x => string.Equals(
                    (string)x.Attribute("maNCC"),
                    maCanXoa,
                    StringComparison.OrdinalIgnoreCase));

            if (existing == null)
            {
                throw new KeyNotFoundException(
                    string.Format("Không tìm thấy nhà cung cấp có mã '{0}'.", maCanXoa));
            }

            existing.Remove();
            XmlHelper.SaveXml(FileName, doc);
        }

        /// <summary>
        /// Tìm kiếm nhà cung cấp theo mã, tên, số điện thoại hoặc địa chỉ.
        /// </summary>
        public List<NhaCungCap> Search(string keyword)
        {
            List<NhaCungCap> tatCa = GetAll();
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return tatCa;
            }

            string tuKhoa = keyword.Trim().ToLowerInvariant();
            return tatCa.Where(ncc =>
                (!string.IsNullOrEmpty(ncc.MaNCC) && ncc.MaNCC.ToLowerInvariant().Contains(tuKhoa)) ||
                (!string.IsNullOrEmpty(ncc.TenNCC) && ncc.TenNCC.ToLowerInvariant().Contains(tuKhoa)) ||
                (!string.IsNullOrEmpty(ncc.SoDienThoai) && ncc.SoDienThoai.ToLowerInvariant().Contains(tuKhoa)) ||
                (!string.IsNullOrEmpty(ncc.DiaChi) && ncc.DiaChi.ToLowerInvariant().Contains(tuKhoa))
            ).ToList();
        }

        private static void ValidateNhaCungCap(NhaCungCap ncc)
        {
            if (ncc == null)
            {
                throw new ArgumentNullException("ncc", "Thông tin nhà cung cấp không được rỗng.");
            }
            if (string.IsNullOrWhiteSpace(ncc.MaNCC))
            {
                throw new ArgumentException("Mã nhà cung cấp không được để trống.");
            }
            if (string.IsNullOrWhiteSpace(ncc.TenNCC))
            {
                throw new ArgumentException("Tên nhà cung cấp không được để trống.");
            }
        }

        private static NhaCungCap MapFromElement(XElement el)
        {
            return new NhaCungCap
            {
                MaNCC = ((string)el.Attribute("maNCC") ?? string.Empty).Trim(),
                TenNCC = ((string)el.Element("TenNCC") ?? string.Empty).Trim(),
                SoDienThoai = ((string)el.Element("SoDienThoai") ?? string.Empty).Trim(),
                DiaChi = ((string)el.Element("DiaChi") ?? string.Empty).Trim(),
                Email = ((string)el.Element("Email") ?? string.Empty).Trim()
            };
        }
    }
}
