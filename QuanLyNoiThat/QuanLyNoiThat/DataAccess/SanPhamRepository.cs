using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Xml.Linq;
using QuanLyNoiThat.Models;

namespace QuanLyNoiThat.DataAccess
{
    /// <summary>
    /// Lớp truy xuất dữ liệu (Repository) thực hiện các thao tác CRUD trực tiếp trên file SanPham.xml.
    /// </summary>
    public class SanPhamRepository
    {
        private const string FileName = "SanPham.xml";
        private const string RootName = "SanPhams";

        /// <summary>
        /// Lấy toàn bộ danh sách sản phẩm từ SanPham.xml.
        /// </summary>
        public List<SanPham> GetAll()
        {
            XDocument doc = XmlHelper.LoadXml(FileName, RootName);
            List<SanPham> danhSach = new List<SanPham>();

            foreach (XElement el in doc.Root.Elements("SanPham"))
            {
                danhSach.Add(MapFromElement(el));
            }

            return danhSach;
        }

        /// <summary>
        /// Tìm một sản phẩm theo mã sản phẩm (không phân biệt hoa thường).
        /// Trả về null nếu mã rỗng hoặc không tìm thấy.
        /// </summary>
        public SanPham GetById(string maSanPham)
        {
            if (string.IsNullOrWhiteSpace(maSanPham))
            {
                return null;
            }

            string maCanTim = maSanPham.Trim();
            XDocument doc = XmlHelper.LoadXml(FileName, RootName);

            XElement el = doc.Root.Elements("SanPham")
                .FirstOrDefault(x => string.Equals(
                    (string)x.Attribute("maSP"),
                    maCanTim,
                    StringComparison.OrdinalIgnoreCase));

            return el != null ? MapFromElement(el) : null;
        }

        /// <summary>
        /// Thêm mới một sản phẩm vào SanPham.xml.
        /// Kiểm tra dữ liệu hợp lệ và chặn trùng mã sản phẩm.
        /// </summary>
        public void Add(SanPham sanPham)
        {
            ValidateSanPham(sanPham);

            string maSP = sanPham.MaSP.Trim();
            XDocument doc = XmlHelper.LoadXml(FileName, RootName);

            // Kiểm tra trùng mã sản phẩm trước khi thêm
            bool daTonTai = doc.Root.Elements("SanPham")
                .Any(x => string.Equals(
                    (string)x.Attribute("maSP"),
                    maSP,
                    StringComparison.OrdinalIgnoreCase));

            if (daTonTai)
            {
                throw new InvalidOperationException(
                    string.Format("Mã sản phẩm '{0}' đã tồn tại trong hệ thống.", maSP));
            }

            XElement newElement = MapToElement(sanPham);
            doc.Root.Add(newElement);
            XmlHelper.SaveXml(FileName, doc);
        }

        /// <summary>
        /// Cập nhật thông tin sản phẩm hiện có trong SanPham.xml.
        /// </summary>
        public void Update(SanPham sanPham)
        {
            ValidateSanPham(sanPham);

            string maSP = sanPham.MaSP.Trim();
            XDocument doc = XmlHelper.LoadXml(FileName, RootName);

            XElement existing = doc.Root.Elements("SanPham")
                .FirstOrDefault(x => string.Equals(
                    (string)x.Attribute("maSP"),
                    maSP,
                    StringComparison.OrdinalIgnoreCase));

            if (existing == null)
            {
                throw new KeyNotFoundException(
                    string.Format("Không tìm thấy sản phẩm có mã '{0}' để cập nhật.", maSP));
            }

            // Cập nhật giá trị các thẻ con của sản phẩm
            existing.SetElementValue("TenSP", (sanPham.TenSP ?? string.Empty).Trim());
            existing.SetElementValue("MaDM", (sanPham.MaDM ?? string.Empty).Trim());
            existing.SetElementValue("MaNCC", (sanPham.MaNCC ?? string.Empty).Trim());
            existing.SetElementValue("ChatLieu", (sanPham.ChatLieu ?? string.Empty).Trim());
            existing.SetElementValue("KichThuoc", (sanPham.KichThuoc ?? string.Empty).Trim());
            existing.SetElementValue("MauSac", (sanPham.MauSac ?? string.Empty).Trim());
            existing.SetElementValue("GiaNhap", sanPham.GiaNhap.ToString(CultureInfo.InvariantCulture));
            existing.SetElementValue("GiaBan", sanPham.GiaBan.ToString(CultureInfo.InvariantCulture));
            existing.SetElementValue("SoLuongTon", sanPham.SoLuongTon.ToString(CultureInfo.InvariantCulture));
            existing.SetElementValue("DonViTinh", (sanPham.DonViTinh ?? string.Empty).Trim());
            existing.SetElementValue("HinhAnh", (sanPham.HinhAnh ?? string.Empty).Trim());

            XmlHelper.SaveXml(FileName, doc);
        }

        /// <summary>
        /// Xóa sản phẩm theo mã sản phẩm khỏi SanPham.xml.
        /// </summary>
        public void Delete(string maSanPham)
        {
            if (string.IsNullOrWhiteSpace(maSanPham))
            {
                throw new ArgumentException("Mã sản phẩm cần xóa không được để trống.", "maSanPham");
            }

            string maCanXoa = maSanPham.Trim();
            XDocument doc = XmlHelper.LoadXml(FileName, RootName);

            XElement existing = doc.Root.Elements("SanPham")
                .FirstOrDefault(x => string.Equals(
                    (string)x.Attribute("maSP"),
                    maCanXoa,
                    StringComparison.OrdinalIgnoreCase));

            if (existing == null)
            {
                throw new KeyNotFoundException(
                    string.Format("Không tìm thấy sản phẩm có mã '{0}' để xóa.", maCanXoa));
            }

            existing.Remove();
            XmlHelper.SaveXml(FileName, doc);
        }

        /// <summary>
        /// Tìm kiếm sản phẩm theo từ khóa (khớp mã sản phẩm, tên sản phẩm, chất liệu hoặc màu sắc).
        /// Nếu từ khóa rỗng sẽ trả về toàn bộ danh sách.
        /// </summary>
        public List<SanPham> Search(string keyword)
        {
            List<SanPham> tatCa = GetAll();
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return tatCa;
            }

            string tuKhoa = keyword.Trim().ToLowerInvariant();
            return tatCa.Where(sp =>
                (!string.IsNullOrEmpty(sp.MaSP) && sp.MaSP.ToLowerInvariant().Contains(tuKhoa)) ||
                (!string.IsNullOrEmpty(sp.TenSP) && sp.TenSP.ToLowerInvariant().Contains(tuKhoa)) ||
                (!string.IsNullOrEmpty(sp.ChatLieu) && sp.ChatLieu.ToLowerInvariant().Contains(tuKhoa)) ||
                (!string.IsNullOrEmpty(sp.MauSac) && sp.MauSac.ToLowerInvariant().Contains(tuKhoa))
            ).ToList();
        }

        /// <summary>
        /// Kiểm tra dữ liệu đầu vào của đối tượng SanPham trước khi lưu xuống XML.
        /// </summary>
        private static void ValidateSanPham(SanPham sanPham)
        {
            if (sanPham == null)
            {
                throw new ArgumentNullException("sanPham", "Thông tin sản phẩm không được rỗng.");
            }
            if (string.IsNullOrWhiteSpace(sanPham.MaSP))
            {
                throw new ArgumentException("Mã sản phẩm không được để trống.");
            }
            if (string.IsNullOrWhiteSpace(sanPham.TenSP))
            {
                throw new ArgumentException("Tên sản phẩm không được để trống.");
            }
            if (sanPham.GiaNhap < 0 || sanPham.GiaBan < 0)
            {
                throw new ArgumentException("Giá nhập và giá bán phải lớn hơn hoặc bằng 0.");
            }
            if (sanPham.SoLuongTon < 0)
            {
                throw new ArgumentException("Số lượng tồn kho phải lớn hơn hoặc bằng 0.");
            }
        }

        /// <summary>
        /// Chuyển đổi từ XElement sang đối tượng SanPham, có xử lý an toàn khi thiếu thẻ hoặc sai định dạng số.
        /// </summary>
        private static SanPham MapFromElement(XElement el)
        {
            decimal giaNhap;
            decimal giaBan;
            int soLuongTon;

            string giaNhapText = (string)el.Element("GiaNhap") ?? "0";
            string giaBanText = (string)el.Element("GiaBan") ?? "0";
            string soLuongText = (string)el.Element("SoLuongTon") ?? "0";

            if (!decimal.TryParse(giaNhapText, NumberStyles.Any, CultureInfo.InvariantCulture, out giaNhap))
            {
                throw new FormatException(string.Format("Giá nhập không hợp lệ ở sản phẩm '{0}'.", (string)el.Attribute("maSP")));
            }
            if (!decimal.TryParse(giaBanText, NumberStyles.Any, CultureInfo.InvariantCulture, out giaBan))
            {
                throw new FormatException(string.Format("Giá bán không hợp lệ ở sản phẩm '{0}'.", (string)el.Attribute("maSP")));
            }
            if (!int.TryParse(soLuongText, NumberStyles.Integer, CultureInfo.InvariantCulture, out soLuongTon))
            {
                throw new FormatException(string.Format("Số lượng tồn không hợp lệ ở sản phẩm '{0}'.", (string)el.Attribute("maSP")));
            }

            return new SanPham
            {
                MaSP = ((string)el.Attribute("maSP") ?? string.Empty).Trim(),
                TenSP = ((string)el.Element("TenSP") ?? string.Empty).Trim(),
                MaDM = ((string)el.Element("MaDM") ?? string.Empty).Trim(),
                MaNCC = ((string)el.Element("MaNCC") ?? string.Empty).Trim(),
                ChatLieu = ((string)el.Element("ChatLieu") ?? string.Empty).Trim(),
                KichThuoc = ((string)el.Element("KichThuoc") ?? string.Empty).Trim(),
                MauSac = ((string)el.Element("MauSac") ?? string.Empty).Trim(),
                GiaNhap = giaNhap,
                GiaBan = giaBan,
                SoLuongTon = soLuongTon,
                DonViTinh = ((string)el.Element("DonViTinh") ?? string.Empty).Trim(),
                HinhAnh = ((string)el.Element("HinhAnh") ?? string.Empty).Trim()
            };
        }

        /// <summary>
        /// Chuyển đổi đối tượng SanPham thành XElement để ghi vào file XML.
        /// </summary>
        private static XElement MapToElement(SanPham sanPham)
        {
            return new XElement("SanPham",
                new XAttribute("maSP", sanPham.MaSP.Trim()),
                new XElement("TenSP", (sanPham.TenSP ?? string.Empty).Trim()),
                new XElement("MaDM", (sanPham.MaDM ?? string.Empty).Trim()),
                new XElement("MaNCC", (sanPham.MaNCC ?? string.Empty).Trim()),
                new XElement("ChatLieu", (sanPham.ChatLieu ?? string.Empty).Trim()),
                new XElement("KichThuoc", (sanPham.KichThuoc ?? string.Empty).Trim()),
                new XElement("MauSac", (sanPham.MauSac ?? string.Empty).Trim()),
                new XElement("GiaNhap", sanPham.GiaNhap.ToString(CultureInfo.InvariantCulture)),
                new XElement("GiaBan", sanPham.GiaBan.ToString(CultureInfo.InvariantCulture)),
                new XElement("SoLuongTon", sanPham.SoLuongTon.ToString(CultureInfo.InvariantCulture)),
                new XElement("DonViTinh", (sanPham.DonViTinh ?? string.Empty).Trim()),
                new XElement("HinhAnh", (sanPham.HinhAnh ?? string.Empty).Trim())
            );
        }
    }
}
