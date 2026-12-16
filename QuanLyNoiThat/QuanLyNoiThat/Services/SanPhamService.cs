
using System;
using System.Collections.Generic;
using System.IO;
using QuanLyNoiThat.DataAccess;
using QuanLyNoiThat.Models;

namespace QuanLyNoiThat.Services
{
    /// <summary>
    /// Xử lý nghiệp vụ quản lý sản phẩm.
    /// Dữ liệu chính được lưu trữ trong SQL Server.
    /// </summary>
    public class SanPhamService
    {
        private readonly SanPhamSqlRepository _repo =
            new SanPhamSqlRepository();

        /// <summary>
        /// Lấy toàn bộ sản phẩm từ SQL Server.
        /// </summary>
        public List<SanPham> GetAll()
        {
            return _repo.GetAll();
        }

        /// <summary>
        /// Tìm kiếm và lọc sản phẩm từ SQL Server.
        /// </summary>
        public List<SanPham> SearchAndFilter(
            string keyword, string maDM)
        {
            return _repo.SearchAndFilter(keyword, maDM);
        }

        /// <summary>
        /// Thêm sản phẩm vào SQL Server.
        /// </summary>
        public void Add(SanPham sanPham)
        {
            _repo.Add(sanPham);
        }

        /// <summary>
        /// Cập nhật sản phẩm trong SQL Server.
        /// </summary>
        public void Update(SanPham sanPham)
        {
            _repo.Update(sanPham);
        }

        /// <summary>
        /// Xóa sản phẩm khỏi SQL Server.
        /// </summary>
        public void Delete(string maSP)
        {
            _repo.Delete(maSP);
        }

        /// <summary>
        /// Xác định thư mục Images cùng cấp với XMLData.
        /// </summary>
        public string GetImagesDirectory()
        {
            string xmlDir = XmlHelper.GetXmlDirectory();

            DirectoryInfo parent = Directory.GetParent(xmlDir);

            string imagesDir = parent != null
                ? Path.Combine(parent.FullName, "Images")
                : Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory,
                    "Images");

            if (!Directory.Exists(imagesDir))
            {
                Directory.CreateDirectory(imagesDir);
            }

            return imagesDir;
        }

        /// <summary>
        /// Sao chép ảnh vào thư mục Images.
        /// Trả về đường dẫn tương đối.
        /// </summary>
        public string CopyImageToProject(
            string sourceFilePath, string maSP)
        {
            if (string.IsNullOrWhiteSpace(sourceFilePath) ||
                !File.Exists(sourceFilePath))
            {
                return string.Empty;
            }

            string imagesDir = GetImagesDirectory();

            string ext = Path.GetExtension(sourceFilePath);

            string safeMa = string.IsNullOrWhiteSpace(maSP)
                ? Guid.NewGuid().ToString("N")
                : maSP.Trim();

            string fileName = string.Format(
                "{0}_{1}{2}",
                safeMa,
                DateTime.Now.ToString("yyyyMMddHHmmss"),
                ext);

            string destPath = Path.Combine(imagesDir, fileName);

            File.Copy(sourceFilePath, destPath, true);

            return "Images/" + fileName;
        }

        /// <summary>
        /// Chuyển đường dẫn ảnh tương đối thành đường dẫn tuyệt đối.
        /// </summary>
        public string ResolveImagePath(string relativePath)
        {
            if (string.IsNullOrWhiteSpace(relativePath))
            {
                return string.Empty;
            }

            if (Path.IsPathRooted(relativePath) &&
                File.Exists(relativePath))
            {
                return relativePath;
            }

            string fileName = Path.GetFileName(relativePath);

            string fullPath = Path.Combine(
                GetImagesDirectory(),
                fileName);

            return File.Exists(fullPath)
                ? fullPath
                : string.Empty;
        }
    }
}
