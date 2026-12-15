using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using QuanLyNoiThat.Models;

namespace QuanLyNoiThat.DataAccess
{
    /// <summary>
    /// Lớp truy xuất dữ liệu danh mục sản phẩm trực tiếp trên file DanhMuc.xml.
    /// </summary>
    public class DanhMucRepository
    {
        private const string FileName = "DanhMuc.xml";
        private const string RootName = "DanhMucs";

        /// <summary>
        /// Lấy toàn bộ danh mục từ DanhMuc.xml.
        /// </summary>
        public List<DanhMuc> GetAll()
        {
            XDocument doc = XmlHelper.LoadXml(FileName, RootName);
            List<DanhMuc> danhSach = new List<DanhMuc>();

            foreach (XElement el in doc.Root.Elements("DanhMuc"))
            {
                danhSach.Add(MapFromElement(el));
            }

            return danhSach;
        }

        /// <summary>
        /// Tìm danh mục theo mã danh mục.
        /// </summary>
        public DanhMuc GetById(string maDM)
        {
            if (string.IsNullOrWhiteSpace(maDM))
            {
                return null;
            }

            string maCanTim = maDM.Trim();
            XDocument doc = XmlHelper.LoadXml(FileName, RootName);

            XElement el = doc.Root.Elements("DanhMuc")
                .FirstOrDefault(x => string.Equals(
                    (string)x.Attribute("maDM"),
                    maCanTim,
                    StringComparison.OrdinalIgnoreCase));

            return el != null ? MapFromElement(el) : null;
        }

        /// <summary>
        /// Thêm mới một danh mục vào DanhMuc.xml (kiểm tra trùng mã và dữ liệu rỗng).
        /// </summary>
        public void Add(DanhMuc danhMuc)
        {
            ValidateDanhMuc(danhMuc);

            string maDM = danhMuc.MaDM.Trim();
            XDocument doc = XmlHelper.LoadXml(FileName, RootName);

            bool daTonTai = doc.Root.Elements("DanhMuc")
                .Any(x => string.Equals(
                    (string)x.Attribute("maDM"),
                    maDM,
                    StringComparison.OrdinalIgnoreCase));

            if (daTonTai)
            {
                throw new InvalidOperationException(
                    string.Format("Mã danh mục '{0}' đã tồn tại.", maDM));
            }

            XElement newElement = new XElement("DanhMuc",
                new XAttribute("maDM", maDM),
                new XElement("TenDM", danhMuc.TenDM.Trim()),
                new XElement("MoTa", (danhMuc.MoTa ?? string.Empty).Trim())
            );

            doc.Root.Add(newElement);
            XmlHelper.SaveXml(FileName, doc);
        }

        /// <summary>
        /// Cập nhật thông tin danh mục hiện có trong DanhMuc.xml.
        /// </summary>
        public void Update(DanhMuc danhMuc)
        {
            ValidateDanhMuc(danhMuc);

            string maDM = danhMuc.MaDM.Trim();
            XDocument doc = XmlHelper.LoadXml(FileName, RootName);

            XElement existing = doc.Root.Elements("DanhMuc")
                .FirstOrDefault(x => string.Equals(
                    (string)x.Attribute("maDM"),
                    maDM,
                    StringComparison.OrdinalIgnoreCase));

            if (existing == null)
            {
                throw new KeyNotFoundException(
                    string.Format("Không tìm thấy danh mục có mã '{0}'.", maDM));
            }

            existing.SetElementValue("TenDM", danhMuc.TenDM.Trim());
            existing.SetElementValue("MoTa", (danhMuc.MoTa ?? string.Empty).Trim());

            XmlHelper.SaveXml(FileName, doc);
        }

        /// <summary>
        /// Xóa danh mục theo mã khỏi DanhMuc.xml.
        /// </summary>
        public void Delete(string maDM)
        {
            if (string.IsNullOrWhiteSpace(maDM))
            {
                throw new ArgumentException("Mã danh mục cần xóa không được để trống.");
            }

            string maCanXoa = maDM.Trim();
            XDocument doc = XmlHelper.LoadXml(FileName, RootName);

            XElement existing = doc.Root.Elements("DanhMuc")
                .FirstOrDefault(x => string.Equals(
                    (string)x.Attribute("maDM"),
                    maCanXoa,
                    StringComparison.OrdinalIgnoreCase));

            if (existing == null)
            {
                throw new KeyNotFoundException(
                    string.Format("Không tìm thấy danh mục có mã '{0}'.", maCanXoa));
            }

            existing.Remove();
            XmlHelper.SaveXml(FileName, doc);
        }

        /// <summary>
        /// Tìm kiếm danh mục theo mã, tên hoặc mô tả.
        /// </summary>
        public List<DanhMuc> Search(string keyword)
        {
            List<DanhMuc> tatCa = GetAll();
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return tatCa;
            }

            string tuKhoa = keyword.Trim().ToLowerInvariant();
            return tatCa.Where(dm =>
                (!string.IsNullOrEmpty(dm.MaDM) && dm.MaDM.ToLowerInvariant().Contains(tuKhoa)) ||
                (!string.IsNullOrEmpty(dm.TenDM) && dm.TenDM.ToLowerInvariant().Contains(tuKhoa)) ||
                (!string.IsNullOrEmpty(dm.MoTa) && dm.MoTa.ToLowerInvariant().Contains(tuKhoa))
            ).ToList();
        }

        private static void ValidateDanhMuc(DanhMuc danhMuc)
        {
            if (danhMuc == null)
            {
                throw new ArgumentNullException("danhMuc", "Thông tin danh mục không được rỗng.");
            }
            if (string.IsNullOrWhiteSpace(danhMuc.MaDM))
            {
                throw new ArgumentException("Mã danh mục không được để trống.");
            }
            if (string.IsNullOrWhiteSpace(danhMuc.TenDM))
            {
                throw new ArgumentException("Tên danh mục không được để trống.");
            }
        }

        private static DanhMuc MapFromElement(XElement el)
        {
            return new DanhMuc
            {
                MaDM = ((string)el.Attribute("maDM") ?? string.Empty).Trim(),
                TenDM = ((string)el.Element("TenDM") ?? string.Empty).Trim(),
                MoTa = ((string)el.Element("MoTa") ?? string.Empty).Trim()
            };
        }
    }
}
