using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using QuanLyNoiThat.Models;

namespace QuanLyNoiThat.DataAccess
{
    /// <summary>
    /// Lớp truy xuất dữ liệu tài khoản trực tiếp trên file TaiKhoan.xml.
    /// </summary>
    public class TaiKhoanRepository
    {
        private const string FileName = "TaiKhoan.xml";
        private const string RootName = "TaiKhoans";

        /// <summary>
        /// Lấy toàn bộ danh sách tài khoản từ TaiKhoan.xml.
        /// </summary>
        public List<TaiKhoan> GetAll()
        {
            XDocument doc = XmlHelper.LoadXml(FileName, RootName);
            List<TaiKhoan> danhSach = new List<TaiKhoan>();

            foreach (XElement el in doc.Root.Elements("TaiKhoan"))
            {
                bool trangThai = true;
                string trangThaiText = (string)el.Element("TrangThai");
                if (!string.IsNullOrWhiteSpace(trangThaiText))
                {
                    bool.TryParse(trangThaiText, out trangThai);
                }

                danhSach.Add(new TaiKhoan
                {
                    MaTK = ((string)el.Attribute("maTK") ?? string.Empty).Trim(),
                    TenDangNhap = ((string)el.Element("TenDangNhap") ?? string.Empty).Trim(),
                    MatKhau = ((string)el.Element("MatKhau") ?? string.Empty).Trim(),
                    HoTen = ((string)el.Element("HoTen") ?? string.Empty).Trim(),
                    VaiTro = ((string)el.Element("VaiTro") ?? string.Empty).Trim(),
                    TrangThai = trangThai
                });
            }

            return danhSach;
        }

        /// <summary>
        /// Tìm tài khoản theo tên đăng nhập (không phân biệt hoa thường).
        /// </summary>
        public TaiKhoan GetByUsername(string tenDangNhap)
        {
            if (string.IsNullOrWhiteSpace(tenDangNhap))
            {
                return null;
            }

            string user = tenDangNhap.Trim();
            return GetAll().FirstOrDefault(tk =>
                string.Equals(tk.TenDangNhap, user, StringComparison.OrdinalIgnoreCase));
        }
    }
}
