using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using QuanLyNoiThat.DataAccess;

namespace QuanLyNoiThat.Services
{
    /// <summary>
    /// Kết quả kiểm tra tính hợp lệ của một file XML theo XSD.
    /// </summary>
    public class XmlValidationResult
    {
        public string XmlFileName { get; set; }
        public string XsdFileName { get; set; }
        public bool IsValid { get; set; }
        public List<string> Errors { get; set; }

        public XmlValidationResult()
        {
            Errors = new List<string>();
        }
    }

    /// <summary>
    /// Dịch vụ kiểm tra tính hợp lệ của file XML bằng XML Schema (XSD).
    /// Sử dụng XmlReaderSettings, XmlSchemaSet, XmlReader, XmlSchema và ValidationEventHandler.
    /// </summary>
    public class XmlValidationService
    {
        /// <summary>
        /// Xác định thư mục XMLSchema chứa các file .xsd.
        /// </summary>
        public static string GetSchemaDirectory()
        {
            string xmlDir = XmlHelper.GetXmlDirectory();
            DirectoryInfo parent = Directory.GetParent(xmlDir);
            string schemaDir = parent != null
                ? Path.Combine(parent.FullName, "XMLSchema")
                : Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "XMLSchema");

            if (!Directory.Exists(schemaDir))
            {
                Directory.CreateDirectory(schemaDir);
            }

            return schemaDir;
        }

        /// <summary>
        /// Kiểm tra một file XML bất kỳ với file XSD tương ứng (không tự ý sửa dữ liệu XML khi có lỗi).
        /// </summary>
        public XmlValidationResult ValidateXmlFile(string xmlFileName, string xsdFileName)
        {
            string xmlPath = XmlHelper.GetFilePath(xmlFileName);
            string xsdPath = Path.Combine(GetSchemaDirectory(), xsdFileName);
            return ValidateXmlByPath(xmlPath, xsdPath);
        }

        /// <summary>
        /// Kiểm tra file XML theo đường dẫn đầy đủ với file XSD theo đường dẫn đầy đủ.
        /// </summary>
        public XmlValidationResult ValidateXmlByPath(string xmlPath, string xsdPath)
        {
            XmlValidationResult result = new XmlValidationResult
            {
                XmlFileName = Path.GetFileName(xmlPath),
                XsdFileName = Path.GetFileName(xsdPath),
                IsValid = true
            };

            if (!File.Exists(xmlPath))
            {
                result.IsValid = false;
                result.Errors.Add(string.Format("Không tìm thấy file XML: {0}", xmlPath));
                return result;
            }

            if (!File.Exists(xsdPath))
            {
                result.IsValid = false;
                result.Errors.Add(string.Format("Không tìm thấy file Schema XSD: {0}", xsdPath));
                return result;
            }

            try
            {
                XmlSchemaSet schemaSet = new XmlSchemaSet();
                using (XmlReader schemaReader = XmlReader.Create(xsdPath))
                {
                    XmlSchema schema = XmlSchema.Read(schemaReader, (sender, e) =>
                    {
                        result.IsValid = false;
                        result.Errors.Add(string.Format("[Lỗi Schema] Dòng {0}, cột {1}: {2}",
                            e.Exception != null ? e.Exception.LineNumber : 0,
                            e.Exception != null ? e.Exception.LinePosition : 0,
                            e.Message));
                    });
                    if (schema != null)
                    {
                        schemaSet.Add(schema);
                    }
                }

                XmlReaderSettings settings = new XmlReaderSettings();
                settings.ValidationType = ValidationType.Schema;
                settings.Schemas = schemaSet;
                settings.ValidationEventHandler += (sender, args) =>
                {
                    result.IsValid = false;
                    int line = args.Exception != null ? args.Exception.LineNumber : 0;
                    int pos = args.Exception != null ? args.Exception.LinePosition : 0;
                    result.Errors.Add(string.Format("[{0}] Dòng {1}, cột {2}: {3}",
                        args.Severity, line, pos, args.Message));
                };

                using (XmlReader reader = XmlReader.Create(xmlPath, settings))
                {
                    while (reader.Read())
                    {
                        // Đọc tuần tự toàn bộ tài liệu để kích hoạt kiểm tra XSD
                    }
                }
            }
            catch (XmlException xmlEx)
            {
                result.IsValid = false;
                result.Errors.Add(string.Format("[Lỗi cú pháp XML] Dòng {0}, cột {1}: {2}",
                    xmlEx.LineNumber, xmlEx.LinePosition, xmlEx.Message));
            }
            catch (Exception ex)
            {
                result.IsValid = false;
                result.Errors.Add("Lỗi kiểm tra XML: " + ex.Message);
            }

            return result;
        }
    }
}
