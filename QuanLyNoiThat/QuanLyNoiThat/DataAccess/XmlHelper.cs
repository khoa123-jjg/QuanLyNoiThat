using System;
using System.IO;
using System.Xml;
using System.Xml.Linq;

namespace QuanLyNoiThat.DataAccess
{
    /// <summary>
    /// Lớp tiện ích hỗ trợ đọc, ghi, kiểm tra và khởi tạo file XML bằng System.Xml.Linq.
    /// Đảm bảo an toàn dữ liệu, không ghi đè dữ liệu cũ khi file đã tồn tại.
    /// </summary>
    public static class XmlHelper
    {
        /// <summary>
        /// Xác định đường dẫn thư mục XMLData.
        /// Ưu tiên thư mục XMLData ở gốc project khi chạy Debug để dữ liệu luôn được lưu bền vững.
        /// </summary>
        public static string GetXmlDirectory()
        {
            string assemblyLocation = typeof(XmlHelper).Assembly.Location;
            string baseDir = !string.IsNullOrEmpty(assemblyLocation)
                ? Path.GetDirectoryName(assemblyLocation)
                : AppDomain.CurrentDomain.BaseDirectory;

            // Khi chạy từ bin\Debug hoặc bin\Release trong Visual Studio, đi ngược 2 cấp để trỏ về thư mục project
            DirectoryInfo dir = new DirectoryInfo(baseDir);
            if (dir.Parent != null && dir.Parent.Parent != null)
            {
                string projectXmlDir = Path.Combine(dir.Parent.Parent.FullName, "XMLData");
                if (Directory.Exists(projectXmlDir))
                {
                    return projectXmlDir;
                }
            }

            // Trường hợp chạy bản đóng gói (Release độc lập), dùng thư mục XMLData cạnh file .exe
            string localXmlDir = Path.Combine(baseDir, "XMLData");
            if (!Directory.Exists(localXmlDir))
            {
                Directory.CreateDirectory(localXmlDir);
            }

            return localXmlDir;
        }

        /// <summary>
        /// Lấy đường dẫn đầy đủ tới một file XML trong thư mục XMLData.
        /// </summary>
        public static string GetFilePath(string fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName))
            {
                throw new ArgumentException("Tên file XML không được để trống.", "fileName");
            }

            return Path.Combine(GetXmlDirectory(), fileName);
        }

        /// <summary>
        /// Kiểm tra file XML có tồn tại không; nếu chưa tồn tại thì tạo mới với thẻ gốc hợp lệ.
        /// Không ghi đè nếu file đã tồn tại.
        /// </summary>
        public static void EnsureFileExists(string fileName, string rootElementName)
        {
            if (string.IsNullOrWhiteSpace(rootElementName))
            {
                throw new ArgumentException("Tên thẻ gốc XML không được để trống.", "rootElementName");
            }

            string filePath = GetFilePath(fileName);
            if (!File.Exists(filePath))
            {
                string directory = Path.GetDirectoryName(filePath);
                if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                XDocument newDoc = new XDocument(
                    new XDeclaration("1.0", "utf-8", null),
                    new XElement(rootElementName)
                );
                newDoc.Save(filePath);
            }
        }

        /// <summary>
        /// Đọc nội dung file XML thành XDocument.
        /// Tự động tạo file nếu chưa tồn tại và báo lỗi rõ ràng nếu XML bị sai cấu trúc.
        /// </summary>
        public static XDocument LoadXml(string fileName, string rootElementName)
        {
            EnsureFileExists(fileName, rootElementName);
            string filePath = GetFilePath(fileName);

            try
            {
                XDocument doc = XDocument.Load(filePath);
                if (doc.Root == null || doc.Root.Name.LocalName != rootElementName)
                {
                    throw new InvalidOperationException(
                        string.Format("File '{0}' không đúng thẻ gốc <{1}>.", fileName, rootElementName));
                }

                return doc;
            }
            catch (XmlException ex)
            {
                throw new InvalidOperationException(
                    string.Format("File XML '{0}' bị lỗi cú pháp hoặc không hợp lệ: {1}", fileName, ex.Message), ex);
            }
        }

        /// <summary>
        /// Lưu XDocument xuống file XML an toàn thông qua file tạm để tránh mất dữ liệu nếu xảy ra sự cố khi ghi.
        /// </summary>
        public static void SaveXml(string fileName, XDocument doc)
        {
            if (doc == null || doc.Root == null)
            {
                throw new ArgumentException("Tài liệu XML không hợp lệ để lưu.", "doc");
            }

            string filePath = GetFilePath(fileName);
            string directory = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            // Ghi ra file tạm trước rồi mới thay thế file chính nhằm bảo vệ dữ liệu cũ
            string tempPath = filePath + ".tmp";
            doc.Save(tempPath);

            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }
            File.Move(tempPath, filePath);
        }
    }
}
