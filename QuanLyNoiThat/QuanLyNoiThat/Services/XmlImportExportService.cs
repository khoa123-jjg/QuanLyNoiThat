using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using QuanLyNoiThat.DataAccess;
using QuanLyNoiThat.Models;

namespace QuanLyNoiThat.Services
{
    /// <summary>
    /// Các nhóm dữ liệu hỗ trợ Nhập / Xuất XML.
    /// </summary>
    public enum LoaiDuLieuXml
    {
        SanPham = 0,
        DanhMuc = 1,
        NhaCungCap = 2
    }

    /// <summary>
    /// Mô tả một bản ghi bị trùng hoặc lỗi khi kiểm tra file XML nhập vào.
    /// </summary>
    public class XmlImportIssue
    {
        public string MaBanGhi { get; set; }
        public string LoaiVanDe { get; set; }
        public string ChiTiet { get; set; }
    }

    /// <summary>
    /// Kết quả kiểm tra file XML trước khi người dùng xác nhận ghi vào SQL Server.
    /// </summary>
    public class XmlImportPreviewResult
    {
        public LoaiDuLieuXml LoaiDuLieu { get; set; }
        public string FilePath { get; set; }
        public int TongBanGhiDocDuoc { get; set; }
        public List<SanPham> ValidSanPhams { get; set; }
        public List<DanhMuc> ValidDanhMucs { get; set; }
        public List<NhaCungCap> ValidNhaCungCaps { get; set; }
        public List<XmlImportIssue> DuplicateInSql { get; set; }
        public List<XmlImportIssue> Errors { get; set; }

        public int SoBanGhiHopLe
        {
            get
            {
                switch (LoaiDuLieu)
                {
                    case LoaiDuLieuXml.SanPham: return ValidSanPhams.Count;
                    case LoaiDuLieuXml.DanhMuc: return ValidDanhMucs.Count;
                    case LoaiDuLieuXml.NhaCungCap: return ValidNhaCungCaps.Count;
                    default: return 0;
                }
            }
        }

        public XmlImportPreviewResult()
        {
            ValidSanPhams = new List<SanPham>();
            ValidDanhMucs = new List<DanhMuc>();
            ValidNhaCungCaps = new List<NhaCungCap>();
            DuplicateInSql = new List<XmlImportIssue>();
            Errors = new List<XmlImportIssue>();
        }
    }

    /// <summary>
    /// Dịch vụ Xuất dữ liệu từ SQL Server ra XML và Nhập dữ liệu từ XML vào SQL Server (dùng SqlTransaction).
    /// </summary>
    public class XmlImportExportService
    {
        private readonly SanPhamService _sanPhamService = new SanPhamService();
        private readonly DanhMucService _danhMucService = new DanhMucService();
        private readonly NhaCungCapService _nccService = new NhaCungCapService();

        #region XUẤT XML TỪ SQL SERVER

        /// <summary>
        /// Đọc dữ liệu thật từ SQL Server và xuất ra file XML mã hóa UTF-8.
        /// Không làm thay đổi dữ liệu trong SQL Server.
        /// </summary>
        public int ExportToXml(LoaiDuLieuXml loaiDuLieu, string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
            {
                throw new ArgumentException("Đường dẫn file xuất XML không được để trống.");
            }

            XDocument doc;
            int count;

            switch (loaiDuLieu)
            {
                case LoaiDuLieuXml.SanPham:
                    List<SanPham> sanPhams = _sanPhamService.GetAll();
                    doc = BuildSanPhamXml(sanPhams);
                    count = sanPhams.Count;
                    break;

                case LoaiDuLieuXml.DanhMuc:
                    List<DanhMuc> danhMucs = _danhMucService.GetAll();
                    doc = BuildDanhMucXml(danhMucs);
                    count = danhMucs.Count;
                    break;

                case LoaiDuLieuXml.NhaCungCap:
                    List<NhaCungCap> nccs = _nccService.GetAll();
                    doc = BuildNhaCungCapXml(nccs);
                    count = nccs.Count;
                    break;

                default:
                    throw new ArgumentOutOfRangeException("loaiDuLieu", "Loại dữ liệu xuất không hợp lệ.");
            }

            string dir = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }

            XmlWriterSettings settings = new XmlWriterSettings
            {
                Indent = true,
                Encoding = new UTF8Encoding(false)
            };

            using (XmlWriter writer = XmlWriter.Create(filePath, settings))
            {
                doc.WriteTo(writer);
            }

            return count;
        }

        private static XDocument BuildSanPhamXml(List<SanPham> list)
        {
            XElement root = new XElement("SanPhams");
            foreach (SanPham sp in list)
            {
                root.Add(new XElement("SanPham",
                    new XAttribute("maSP", sp.MaSP ?? string.Empty),
                    new XElement("TenSP", sp.TenSP ?? string.Empty),
                    new XElement("MaDM", sp.MaDM ?? string.Empty),
                    new XElement("MaNCC", sp.MaNCC ?? string.Empty),
                    new XElement("ChatLieu", sp.ChatLieu ?? string.Empty),
                    new XElement("KichThuoc", sp.KichThuoc ?? string.Empty),
                    new XElement("MauSac", sp.MauSac ?? string.Empty),
                    new XElement("GiaNhap", sp.GiaNhap.ToString(CultureInfo.InvariantCulture)),
                    new XElement("GiaBan", sp.GiaBan.ToString(CultureInfo.InvariantCulture)),
                    new XElement("SoLuongTon", sp.SoLuongTon.ToString(CultureInfo.InvariantCulture)),
                    new XElement("DonViTinh", sp.DonViTinh ?? string.Empty),
                    new XElement("HinhAnh", sp.HinhAnh ?? string.Empty)
                ));
            }

            return new XDocument(new XDeclaration("1.0", "utf-8", null), root);
        }

        private static XDocument BuildDanhMucXml(List<DanhMuc> list)
        {
            XElement root = new XElement("DanhMucs");
            foreach (DanhMuc dm in list)
            {
                root.Add(new XElement("DanhMuc",
                    new XAttribute("maDM", dm.MaDM ?? string.Empty),
                    new XElement("TenDM", dm.TenDM ?? string.Empty),
                    new XElement("MoTa", dm.MoTa ?? string.Empty)
                ));
            }

            return new XDocument(new XDeclaration("1.0", "utf-8", null), root);
        }

        private static XDocument BuildNhaCungCapXml(List<NhaCungCap> list)
        {
            XElement root = new XElement("NhaCungCaps");
            foreach (NhaCungCap ncc in list)
            {
                root.Add(new XElement("NhaCungCap",
                    new XAttribute("maNCC", ncc.MaNCC ?? string.Empty),
                    new XElement("TenNCC", ncc.TenNCC ?? string.Empty),
                    new XElement("SoDienThoai", ncc.SoDienThoai ?? string.Empty),
                    new XElement("DiaChi", ncc.DiaChi ?? string.Empty),
                    new XElement("Email", ncc.Email ?? string.Empty)
                ));
            }

            return new XDocument(new XDeclaration("1.0", "utf-8", null), root);
        }

        #endregion

        #region KIỂM TRA & NHẬP XML VÀO SQL SERVER

        /// <summary>
        /// Đọc file XML, kiểm tra cấu trúc, dữ liệu, trùng mã và khóa ngoại trong SQL Server.
        /// Không ghi dữ liệu vào SQL Server ở bước này.
        /// </summary>
        public XmlImportPreviewResult PreviewImportFromXml(LoaiDuLieuXml loaiDuLieu, string filePath)
        {
            XmlImportPreviewResult result = new XmlImportPreviewResult
            {
                LoaiDuLieu = loaiDuLieu,
                FilePath = filePath ?? string.Empty
            };

            if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath))
            {
                result.Errors.Add(new XmlImportIssue
                {
                    MaBanGhi = "-",
                    LoaiVanDe = "Lỗi tệp",
                    ChiTiet = "File XML không tồn tại hoặc không thể truy cập."
                });
                return result;
            }

            XDocument doc;
            try
            {
                doc = XDocument.Load(filePath);
            }
            catch (XmlException ex)
            {
                result.Errors.Add(new XmlImportIssue
                {
                    MaBanGhi = "-",
                    LoaiVanDe = "Sai cấu trúc XML",
                    ChiTiet = string.Format("Lỗi cú pháp XML tại dòng {0}, cột {1}: {2}", ex.LineNumber, ex.LinePosition, ex.Message)
                });
                return result;
            }
            catch (Exception ex)
            {
                result.Errors.Add(new XmlImportIssue
                {
                    MaBanGhi = "-",
                    LoaiVanDe = "Lỗi đọc file",
                    ChiTiet = ex.Message
                });
                return result;
            }

            if (doc.Root == null)
            {
                result.Errors.Add(new XmlImportIssue
                {
                    MaBanGhi = "-",
                    LoaiVanDe = "Sai cấu trúc XML",
                    ChiTiet = "File XML không có thẻ gốc."
                });
                return result;
            }

            switch (loaiDuLieu)
            {
                case LoaiDuLieuXml.SanPham:
                    ValidateSanPhamXml(doc, result);
                    break;
                case LoaiDuLieuXml.DanhMuc:
                    ValidateDanhMucXml(doc, result);
                    break;
                case LoaiDuLieuXml.NhaCungCap:
                    ValidateNhaCungCapXml(doc, result);
                    break;
            }

            return result;
        }

        private void ValidateSanPhamXml(XDocument doc, XmlImportPreviewResult result)
        {
            if (doc.Root.Name.LocalName != "SanPhams")
            {
                result.Errors.Add(new XmlImportIssue
                {
                    MaBanGhi = "-",
                    LoaiVanDe = "Sai cấu trúc XML",
                    ChiTiet = string.Format("Thẻ gốc phải là <SanPhams>, hiện tại là <{0}>.", doc.Root.Name.LocalName)
                });
                return;
            }

            List<XElement> elements = doc.Root.Elements("SanPham").ToList();
            if (elements.Count == 0 && doc.Root.Elements().Any())
            {
                result.Errors.Add(new XmlImportIssue
                {
                    MaBanGhi = "-",
                    LoaiVanDe = "Sai cấu trúc XML",
                    ChiTiet = "Không tìm thấy thẻ con <SanPham> hợp lệ bên trong <SanPhams>."
                });
                return;
            }

            result.TongBanGhiDocDuoc = elements.Count;

            HashSet<string> existingSpCodes = new HashSet<string>(
                _sanPhamService.GetAll().Select(x => x.MaSP),
                StringComparer.OrdinalIgnoreCase);

            HashSet<string> existingDmCodes = new HashSet<string>(
                _danhMucService.GetAll().Select(x => x.MaDM),
                StringComparer.OrdinalIgnoreCase);

            HashSet<string> existingNccCodes = new HashSet<string>(
                _nccService.GetAll().Select(x => x.MaNCC),
                StringComparer.OrdinalIgnoreCase);

            HashSet<string> seenInFile = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            for (int i = 0; i < elements.Count; i++)
            {
                XElement el = elements[i];
                string maSP = ((string)el.Attribute("maSP") ?? (string)el.Element("MaSP") ?? string.Empty).Trim();
                string maHienThi = string.IsNullOrEmpty(maSP) ? ("Dòng #" + (i + 1)) : maSP;

                string tenSP = ((string)el.Element("TenSP") ?? string.Empty).Trim();
                string maDM = ((string)el.Element("MaDM") ?? string.Empty).Trim();
                string maNCC = ((string)el.Element("MaNCC") ?? string.Empty).Trim();

                if (string.IsNullOrEmpty(maSP))
                {
                    result.Errors.Add(new XmlImportIssue { MaBanGhi = maHienThi, LoaiVanDe = "Thiếu dữ liệu", ChiTiet = "Thiếu mã sản phẩm (maSP)." });
                    continue;
                }
                if (!seenInFile.Add(maSP))
                {
                    result.Errors.Add(new XmlImportIssue { MaBanGhi = maSP, LoaiVanDe = "Trùng mã trong file", ChiTiet = "Mã sản phẩm bị lặp lại trong file XML." });
                    continue;
                }
                if (string.IsNullOrEmpty(tenSP))
                {
                    result.Errors.Add(new XmlImportIssue { MaBanGhi = maSP, LoaiVanDe = "Thiếu dữ liệu", ChiTiet = "Tên sản phẩm không được để trống." });
                    continue;
                }
                if (string.IsNullOrEmpty(maDM))
                {
                    result.Errors.Add(new XmlImportIssue { MaBanGhi = maSP, LoaiVanDe = "Thiếu dữ liệu", ChiTiet = "Mã danh mục (MaDM) không được để trống." });
                    continue;
                }
                if (string.IsNullOrEmpty(maNCC))
                {
                    result.Errors.Add(new XmlImportIssue { MaBanGhi = maSP, LoaiVanDe = "Thiếu dữ liệu", ChiTiet = "Mã nhà cung cấp (MaNCC) không được để trống." });
                    continue;
                }

                decimal giaNhap;
                decimal giaBan;
                int soLuongTon;
                string giaNhapText = ((string)el.Element("GiaNhap") ?? string.Empty).Trim();
                string giaBanText = ((string)el.Element("GiaBan") ?? string.Empty).Trim();
                string tonText = ((string)el.Element("SoLuongTon") ?? string.Empty).Trim();

                if (!decimal.TryParse(giaNhapText, NumberStyles.Any, CultureInfo.InvariantCulture, out giaNhap) || giaNhap < 0)
                {
                    result.Errors.Add(new XmlImportIssue { MaBanGhi = maSP, LoaiVanDe = "Sai định dạng số", ChiTiet = "Giá nhập phải là số >= 0." });
                    continue;
                }
                if (!decimal.TryParse(giaBanText, NumberStyles.Any, CultureInfo.InvariantCulture, out giaBan) || giaBan < 0)
                {
                    result.Errors.Add(new XmlImportIssue { MaBanGhi = maSP, LoaiVanDe = "Sai định dạng số", ChiTiet = "Giá bán phải là số >= 0." });
                    continue;
                }
                if (!int.TryParse(tonText, NumberStyles.Integer, CultureInfo.InvariantCulture, out soLuongTon) || soLuongTon < 0)
                {
                    result.Errors.Add(new XmlImportIssue { MaBanGhi = maSP, LoaiVanDe = "Sai định dạng số", ChiTiet = "Số lượng tồn phải là số nguyên >= 0." });
                    continue;
                }

                if (!existingDmCodes.Contains(maDM))
                {
                    result.Errors.Add(new XmlImportIssue
                    {
                        MaBanGhi = maSP,
                        LoaiVanDe = "Lỗi tham chiếu SQL",
                        ChiTiet = string.Format("Mã danh mục '{0}' không tồn tại trong SQL Server.", maDM)
                    });
                    continue;
                }
                if (!existingNccCodes.Contains(maNCC))
                {
                    result.Errors.Add(new XmlImportIssue
                    {
                        MaBanGhi = maSP,
                        LoaiVanDe = "Lỗi tham chiếu SQL",
                        ChiTiet = string.Format("Mã nhà cung cấp '{0}' không tồn tại trong SQL Server.", maNCC)
                    });
                    continue;
                }

                if (existingSpCodes.Contains(maSP))
                {
                    result.DuplicateInSql.Add(new XmlImportIssue
                    {
                        MaBanGhi = maSP,
                        LoaiVanDe = "Trùng mã trong SQL",
                        ChiTiet = "Mã sản phẩm đã tồn tại trong SQL Server (sẽ bỏ qua, không ghi đè)."
                    });
                    continue;
                }

                result.ValidSanPhams.Add(new SanPham
                {
                    MaSP = maSP,
                    TenSP = tenSP,
                    MaDM = maDM,
                    MaNCC = maNCC,
                    ChatLieu = ((string)el.Element("ChatLieu") ?? string.Empty).Trim(),
                    KichThuoc = ((string)el.Element("KichThuoc") ?? string.Empty).Trim(),
                    MauSac = ((string)el.Element("MauSac") ?? string.Empty).Trim(),
                    GiaNhap = giaNhap,
                    GiaBan = giaBan,
                    SoLuongTon = soLuongTon,
                    DonViTinh = ((string)el.Element("DonViTinh") ?? string.Empty).Trim(),
                    HinhAnh = ((string)el.Element("HinhAnh") ?? string.Empty).Trim()
                });
            }
        }

        private void ValidateDanhMucXml(XDocument doc, XmlImportPreviewResult result)
        {
            if (doc.Root.Name.LocalName != "DanhMucs")
            {
                result.Errors.Add(new XmlImportIssue
                {
                    MaBanGhi = "-",
                    LoaiVanDe = "Sai cấu trúc XML",
                    ChiTiet = string.Format("Thẻ gốc phải là <DanhMucs>, hiện tại là <{0}>.", doc.Root.Name.LocalName)
                });
                return;
            }

            List<XElement> elements = doc.Root.Elements("DanhMuc").ToList();
            if (elements.Count == 0 && doc.Root.Elements().Any())
            {
                result.Errors.Add(new XmlImportIssue
                {
                    MaBanGhi = "-",
                    LoaiVanDe = "Sai cấu trúc XML",
                    ChiTiet = "Không tìm thấy thẻ con <DanhMuc> hợp lệ bên trong <DanhMucs>."
                });
                return;
            }

            result.TongBanGhiDocDuoc = elements.Count;

            HashSet<string> existingDmCodes = new HashSet<string>(
                _danhMucService.GetAll().Select(x => x.MaDM),
                StringComparer.OrdinalIgnoreCase);

            HashSet<string> seenInFile = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            for (int i = 0; i < elements.Count; i++)
            {
                XElement el = elements[i];
                string maDM = ((string)el.Attribute("maDM") ?? (string)el.Element("MaDM") ?? string.Empty).Trim();
                string maHienThi = string.IsNullOrEmpty(maDM) ? ("Dòng #" + (i + 1)) : maDM;
                string tenDM = ((string)el.Element("TenDM") ?? string.Empty).Trim();

                if (string.IsNullOrEmpty(maDM))
                {
                    result.Errors.Add(new XmlImportIssue { MaBanGhi = maHienThi, LoaiVanDe = "Thiếu dữ liệu", ChiTiet = "Thiếu mã danh mục (maDM)." });
                    continue;
                }
                if (!seenInFile.Add(maDM))
                {
                    result.Errors.Add(new XmlImportIssue { MaBanGhi = maDM, LoaiVanDe = "Trùng mã trong file", ChiTiet = "Mã danh mục bị lặp lại trong file XML." });
                    continue;
                }
                if (string.IsNullOrEmpty(tenDM))
                {
                    result.Errors.Add(new XmlImportIssue { MaBanGhi = maDM, LoaiVanDe = "Thiếu dữ liệu", ChiTiet = "Tên danh mục không được để trống." });
                    continue;
                }

                if (existingDmCodes.Contains(maDM))
                {
                    result.DuplicateInSql.Add(new XmlImportIssue
                    {
                        MaBanGhi = maDM,
                        LoaiVanDe = "Trùng mã trong SQL",
                        ChiTiet = "Mã danh mục đã tồn tại trong SQL Server (sẽ bỏ qua, không ghi đè)."
                    });
                    continue;
                }

                result.ValidDanhMucs.Add(new DanhMuc
                {
                    MaDM = maDM,
                    TenDM = tenDM,
                    MoTa = ((string)el.Element("MoTa") ?? string.Empty).Trim()
                });
            }
        }

        private void ValidateNhaCungCapXml(XDocument doc, XmlImportPreviewResult result)
        {
            if (doc.Root.Name.LocalName != "NhaCungCaps")
            {
                result.Errors.Add(new XmlImportIssue
                {
                    MaBanGhi = "-",
                    LoaiVanDe = "Sai cấu trúc XML",
                    ChiTiet = string.Format("Thẻ gốc phải là <NhaCungCaps>, hiện tại là <{0}>.", doc.Root.Name.LocalName)
                });
                return;
            }

            List<XElement> elements = doc.Root.Elements("NhaCungCap").ToList();
            if (elements.Count == 0 && doc.Root.Elements().Any())
            {
                result.Errors.Add(new XmlImportIssue
                {
                    MaBanGhi = "-",
                    LoaiVanDe = "Sai cấu trúc XML",
                    ChiTiet = "Không tìm thấy thẻ con <NhaCungCap> hợp lệ bên trong <NhaCungCaps>."
                });
                return;
            }

            result.TongBanGhiDocDuoc = elements.Count;

            HashSet<string> existingNccCodes = new HashSet<string>(
                _nccService.GetAll().Select(x => x.MaNCC),
                StringComparer.OrdinalIgnoreCase);

            HashSet<string> seenInFile = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            for (int i = 0; i < elements.Count; i++)
            {
                XElement el = elements[i];
                string maNCC = ((string)el.Attribute("maNCC") ?? (string)el.Element("MaNCC") ?? string.Empty).Trim();
                string maHienThi = string.IsNullOrEmpty(maNCC) ? ("Dòng #" + (i + 1)) : maNCC;
                string tenNCC = ((string)el.Element("TenNCC") ?? string.Empty).Trim();

                if (string.IsNullOrEmpty(maNCC))
                {
                    result.Errors.Add(new XmlImportIssue { MaBanGhi = maHienThi, LoaiVanDe = "Thiếu dữ liệu", ChiTiet = "Thiếu mã nhà cung cấp (maNCC)." });
                    continue;
                }
                if (!seenInFile.Add(maNCC))
                {
                    result.Errors.Add(new XmlImportIssue { MaBanGhi = maNCC, LoaiVanDe = "Trùng mã trong file", ChiTiet = "Mã nhà cung cấp bị lặp lại trong file XML." });
                    continue;
                }
                if (string.IsNullOrEmpty(tenNCC))
                {
                    result.Errors.Add(new XmlImportIssue { MaBanGhi = maNCC, LoaiVanDe = "Thiếu dữ liệu", ChiTiet = "Tên nhà cung cấp không được để trống." });
                    continue;
                }

                if (existingNccCodes.Contains(maNCC))
                {
                    result.DuplicateInSql.Add(new XmlImportIssue
                    {
                        MaBanGhi = maNCC,
                        LoaiVanDe = "Trùng mã trong SQL",
                        ChiTiet = "Mã nhà cung cấp đã tồn tại trong SQL Server (sẽ bỏ qua, không ghi đè)."
                    });
                    continue;
                }

                result.ValidNhaCungCaps.Add(new NhaCungCap
                {
                    MaNCC = maNCC,
                    TenNCC = tenNCC,
                    SoDienThoai = ((string)el.Element("SoDienThoai") ?? string.Empty).Trim(),
                    DiaChi = ((string)el.Element("DiaChi") ?? string.Empty).Trim(),
                    Email = ((string)el.Element("Email") ?? string.Empty).Trim()
                });
            }
        }

        /// <summary>
        /// Ghi toàn bộ bản ghi hợp lệ mới vào SQL Server trong một SqlTransaction.
        /// Nếu xảy ra lỗi giữa chừng sẽ Rollback để bảo đảm không lưu dở dang.
        /// </summary>
        public int CommitImport(XmlImportPreviewResult preview)
        {
            if (preview == null || preview.SoBanGhiHopLe == 0)
            {
                return 0;
            }

            using (SqlConnection conn = SqlConnectionFactory.CreateConnection())
            {
                conn.Open();
                using (SqlTransaction tran = conn.BeginTransaction())
                {
                    try
                    {
                        int inserted = 0;

                        if (preview.LoaiDuLieu == LoaiDuLieuXml.SanPham)
                        {
                            const string sql = @"
                                INSERT INTO dbo.SanPham
                                (MaSP, TenSP, MaDM, MaNCC, ChatLieu, KichThuoc, MauSac, GiaNhap, GiaBan, SoLuongTon, DonViTinh, HinhAnh)
                                VALUES
                                (@MaSP, @TenSP, @MaDM, @MaNCC, @ChatLieu, @KichThuoc, @MauSac, @GiaNhap, @GiaBan, @SoLuongTon, @DonViTinh, @HinhAnh)";

                            foreach (SanPham sp in preview.ValidSanPhams)
                            {
                                using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
                                {
                                    cmd.Parameters.Add("@MaSP", SqlDbType.NVarChar, 50).Value = sp.MaSP;
                                    cmd.Parameters.Add("@TenSP", SqlDbType.NVarChar, 200).Value = sp.TenSP;
                                    cmd.Parameters.Add("@MaDM", SqlDbType.NVarChar, 50).Value = sp.MaDM;
                                    cmd.Parameters.Add("@MaNCC", SqlDbType.NVarChar, 50).Value = sp.MaNCC;
                                    cmd.Parameters.Add("@ChatLieu", SqlDbType.NVarChar, 100).Value = (object)sp.ChatLieu ?? DBNull.Value;
                                    cmd.Parameters.Add("@KichThuoc", SqlDbType.NVarChar, 100).Value = (object)sp.KichThuoc ?? DBNull.Value;
                                    cmd.Parameters.Add("@MauSac", SqlDbType.NVarChar, 100).Value = (object)sp.MauSac ?? DBNull.Value;
                                    cmd.Parameters.Add("@GiaNhap", SqlDbType.Decimal).Value = sp.GiaNhap;
                                    cmd.Parameters.Add("@GiaBan", SqlDbType.Decimal).Value = sp.GiaBan;
                                    cmd.Parameters.Add("@SoLuongTon", SqlDbType.Int).Value = sp.SoLuongTon;
                                    cmd.Parameters.Add("@DonViTinh", SqlDbType.NVarChar, 50).Value = (object)sp.DonViTinh ?? DBNull.Value;
                                    cmd.Parameters.Add("@HinhAnh", SqlDbType.NVarChar, 500).Value = (object)sp.HinhAnh ?? DBNull.Value;
                                    cmd.ExecuteNonQuery();
                                    inserted++;
                                }
                            }
                        }
                        else if (preview.LoaiDuLieu == LoaiDuLieuXml.DanhMuc)
                        {
                            const string sql = @"
                                INSERT INTO dbo.DanhMuc (MaDM, TenDM, MoTa)
                                VALUES (@MaDM, @TenDM, @MoTa)";

                            foreach (DanhMuc dm in preview.ValidDanhMucs)
                            {
                                using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
                                {
                                    cmd.Parameters.Add("@MaDM", SqlDbType.NVarChar, 50).Value = dm.MaDM;
                                    cmd.Parameters.Add("@TenDM", SqlDbType.NVarChar, 200).Value = dm.TenDM;
                                    cmd.Parameters.Add("@MoTa", SqlDbType.NVarChar, 500).Value = (object)dm.MoTa ?? DBNull.Value;
                                    cmd.ExecuteNonQuery();
                                    inserted++;
                                }
                            }
                        }
                        else if (preview.LoaiDuLieu == LoaiDuLieuXml.NhaCungCap)
                        {
                            const string sql = @"
                                INSERT INTO dbo.NhaCungCap (MaNCC, TenNCC, SoDienThoai, DiaChi, Email)
                                VALUES (@MaNCC, @TenNCC, @SoDienThoai, @DiaChi, @Email)";

                            foreach (NhaCungCap ncc in preview.ValidNhaCungCaps)
                            {
                                using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
                                {
                                    cmd.Parameters.Add("@MaNCC", SqlDbType.NVarChar, 50).Value = ncc.MaNCC;
                                    cmd.Parameters.Add("@TenNCC", SqlDbType.NVarChar, 200).Value = ncc.TenNCC;
                                    cmd.Parameters.Add("@SoDienThoai", SqlDbType.NVarChar, 30).Value = (object)ncc.SoDienThoai ?? DBNull.Value;
                                    cmd.Parameters.Add("@DiaChi", SqlDbType.NVarChar, 300).Value = (object)ncc.DiaChi ?? DBNull.Value;
                                    cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 150).Value = (object)ncc.Email ?? DBNull.Value;
                                    cmd.ExecuteNonQuery();
                                    inserted++;
                                }
                            }
                        }

                        tran.Commit();
                        return inserted;
                    }
                    catch (Exception ex)
                    {
                        tran.Rollback();
                        throw new InvalidOperationException(
                            "Lỗi khi lưu dữ liệu vào SQL Server (đã hoàn tác toàn bộ giao dịch): " + ex.Message, ex);
                    }
                }
            }
        }

        #endregion
    }
}
