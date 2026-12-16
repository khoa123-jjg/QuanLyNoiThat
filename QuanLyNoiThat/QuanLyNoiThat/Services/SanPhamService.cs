using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using QuanLyNoiThat.DataAccess;
using QuanLyNoiThat.Models;

namespace QuanLyNoiThat.Services
{
    /// <summary>
    /// Xử lý nghiệp vụ quản lý sản phẩm nội thất, sử dụng SanPhamRepository đã có.
    /// </summary>
    public class SanPhamService
    {
        private readonly SanPhamRepository _repo = new SanPhamRepository();
        private readonly XmlXPathHelper _xpathHelper = new XmlXPathHelper();

        public List<SanPham> GetAll()
        {
            return _repo.GetAll();
        }

        /// <summary>
        /// Tìm kiếm sản phẩm theo từ khóa và lọc theo mã danh mục bằng XPath thực tế.
        /// </summary>
        public List<SanPham> SearchAndFilter(string keyword, string maDM)
        {
            bool hasKeyword = !string.IsNullOrWhiteSpace(keyword);
            bool hasCategory = !string.IsNullOrWhiteSpace(maDM) && !string.Equals(maDM, "ALL", StringComparison.OrdinalIgnoreCase);

            if (hasCategory && !hasKeyword)
            {
                return _xpathHelper.LocSanPhamTheoDanhMuc(maDM);
            }

            if (hasKeyword && !hasCategory)
            {
                // Thử tìm theo mã hoặc tên bằng XPath
                SanPham theoMa = _xpathHelper.TimSanPhamTheoMa(keyword);
                List<SanPham> theoTen = _xpathHelper.TimSanPhamTheoTen(keyword);
                if (theoMa != null && !theoTen.Any(x => string.Equals(x.MaSP, theoMa.MaSP, StringComparison.OrdinalIgnoreCase)))
                {
                    theoTen.Insert(0, theoMa);
                }
                return theoTen;
            }

            if (hasCategory && hasKeyword)
            {
                string kw = keyword.Trim().ToLowerInvariant();
                return _xpathHelper.LocSanPhamTheoDanhMuc(maDM)
                    .Where(sp =>
                        (!string.IsNullOrEmpty(sp.MaSP) && sp.MaSP.ToLowerInvariant().Contains(kw)) ||
                        (!string.IsNullOrEmpty(sp.TenSP) && sp.TenSP.ToLowerInvariant().Contains(kw)))
                    .ToList();
            }

            return _repo.GetAll();
        }

        public void Add(SanPham sanPham)
        {
            _repo.Add(sanPham);
        }

        public void Update(SanPham sanPham)
        {
            _repo.Update(sanPham);
        }

        public void Delete(string maSP)
        {
            _repo.Delete(maSP);
        }

        /// <summary>
        /// Xác định thư mục Images cùng cấp với XMLData để lưu trữ hình ảnh sản phẩm.
        /// </summary>
        public string GetImagesDirectory()
        {
            string xmlDir = XmlHelper.GetXmlDirectory();
            DirectoryInfo parent = Directory.GetParent(xmlDir);
            string imagesDir = parent != null
                ? Path.Combine(parent.FullName, "Images")
                : Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images");

            if (!Directory.Exists(imagesDir))
            {
                Directory.CreateDirectory(imagesDir);
            }

            return imagesDir;
        }

        /// <summary>
        /// Sao chép ảnh được chọn vào thư mục Images và trả về đường dẫn tương đối (VD: Images/ten_file.jpg).
        /// </summary>
        public string CopyImageToProject(string sourceFilePath, string maSP)
        {
            if (string.IsNullOrWhiteSpace(sourceFilePath) || !File.Exists(sourceFilePath))
            {
                return string.Empty;
            }

            string imagesDir = GetImagesDirectory();
            string ext = Path.GetExtension(sourceFilePath);
            string safeMa = string.IsNullOrWhiteSpace(maSP) ? Guid.NewGuid().ToString("N") : maSP.Trim();
            string fileName = string.Format("{0}_{1}{2}", safeMa, DateTime.Now.ToString("yyyyMMddHHmmss"), ext);
            string destPath = Path.Combine(imagesDir, fileName);

            File.Copy(sourceFilePath, destPath, true);
            return "Images/" + fileName;
        }

        /// <summary>
        /// Chuyển đường dẫn tương đối (Images/...) thành đường dẫn tuyệt đối để hiển thị lên PictureBox.
        /// </summary>
        public string ResolveImagePath(string relativePath)
        {
            if (string.IsNullOrWhiteSpace(relativePath))
            {
                return string.Empty;
            }

            if (Path.IsPathRooted(relativePath) && File.Exists(relativePath))
            {
                return relativePath;
            }

            string fileName = Path.GetFileName(relativePath);
            string fullPath = Path.Combine(GetImagesDirectory(), fileName);
            return File.Exists(fullPath) ? fullPath : string.Empty;
        }
    }
}
