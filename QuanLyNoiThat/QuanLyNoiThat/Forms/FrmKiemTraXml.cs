
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Windows.Forms;
using System.Xml;
using QuanLyNoiThat.Services;

namespace QuanLyNoiThat.Forms
{
    public partial class FrmKiemTraXml : Form
    {
        private readonly XmlValidationService _validationService =
            new XmlValidationService();

        private readonly List<XmlValidationResult> _ketQuaGanNhat =
            new List<XmlValidationResult>();

        private DateTime _thoiGianKiemTra;

        public FrmKiemTraXml()
        {
            InitializeComponent();
        }

        private void FrmKiemTraXml_Load(object sender, EventArgs e)
        {
            ChayKiemTra();
        }

        private void btnKiemTra_Click(object sender, EventArgs e)
        {
            ChayKiemTra();
        }

        // Kiểm tra các file XML theo XSD
        private void ChayKiemTra()
        {
            try
            {
                _thoiGianKiemTra = DateTime.Now;
                _ketQuaGanNhat.Clear();

                _ketQuaGanNhat.Add(
                    _validationService.ValidateXmlFile(
                        "SanPham.xml",
                        "SanPham.xsd"));

                _ketQuaGanNhat.Add(
                    _validationService.ValidateXmlFile(
                        "DonHang.xml",
                        "DonHang.xsd"));

                HienThiKetQua();

                btnXuatBaoCao.Enabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể thực hiện kiểm tra XML: " + ex.Message,
                    "Lỗi kiểm tra",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Hiển thị kết quả kiểm tra lên giao diện
        private void HienThiKetQua()
        {
            StringBuilder sb = new StringBuilder();

            int soFileHopLe = 0;
            int soFileLoi = 0;
            int tongSoLoi = 0;

            sb.AppendLine("==================================================");
            sb.AppendLine("                 BÁO CÁO / XML");
            sb.AppendLine("==================================================");
            sb.AppendLine(
                "Thời gian kiểm tra: " +
                _thoiGianKiemTra.ToString("dd/MM/yyyy HH:mm:ss"));

            sb.AppendLine();

            foreach (XmlValidationResult result in _ketQuaGanNhat)
            {
                sb.AppendLine("FILE XML: " + result.XmlFileName);
                sb.AppendLine("SCHEMA: " + result.XsdFileName);

                if (result.IsValid)
                {
                    soFileHopLe++;

                    sb.AppendLine("TRẠNG THÁI: HỢP LỆ");
                    sb.AppendLine("SỐ LỖI: 0");
                }
                else
                {
                    soFileLoi++;
                    tongSoLoi += result.Errors.Count;

                    sb.AppendLine("TRẠNG THÁI: KHÔNG HỢP LỆ");
                    sb.AppendLine(
                        "SỐ LỖI: " + result.Errors.Count);

                    foreach (string error in result.Errors)
                    {
                        sb.AppendLine("  - " + error);
                    }
                }

                sb.AppendLine(
                    "--------------------------------------------------");
            }

            sb.AppendLine();
            sb.AppendLine("================ TỔNG KẾT ================");
            sb.AppendLine(
                "Tổng số file kiểm tra: " + _ketQuaGanNhat.Count);

            sb.AppendLine(
                "Số file hợp lệ: " + soFileHopLe);

            sb.AppendLine(
                "Số file không hợp lệ: " + soFileLoi);

            sb.AppendLine(
                "Tổng số lỗi: " + tongSoLoi);

            sb.AppendLine("==========================================");

            txtKetQua.Text = sb.ToString();
            txtKetQua.SelectionStart = 0;
            txtKetQua.SelectionLength = 0;
        }

        // Xuất kết quả kiểm tra ra file XML
        private void btnXuatBaoCao_Click(object sender, EventArgs e)
        {
            if (_ketQuaGanNhat.Count == 0)
            {
                MessageBox.Show(
                    "Chưa có kết quả kiểm tra để xuất báo cáo.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Title = "Xuất báo cáo kiểm tra XML";
                dialog.Filter = "Tệp báo cáo XML (*.xml)|*.xml";
                dialog.DefaultExt = "xml";
                dialog.AddExtension = true;

                dialog.FileName =
                    "BaoCaoXML_" +
                    _thoiGianKiemTra.ToString("yyyyMMdd_HHmmss") +
                    ".xml";

                if (dialog.ShowDialog(this) != DialogResult.OK)
                    return;

                try
                {
                    XuatBaoCaoXml(dialog.FileName);

                    MessageBox.Show(
                        "Xuất báo cáo thành công!\n\n" +
                        "Đường dẫn:\n" + dialog.FileName,
                        "Thành công",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Không thể xuất báo cáo XML:\n" + ex.Message,
                        "Lỗi",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }

        // Ghi dữ liệu báo cáo thành XML
        private void XuatBaoCaoXml(string filePath)
        {
            int soFileHopLe = 0;
            int soFileLoi = 0;
            int tongSoLoi = 0;

            foreach (XmlValidationResult result in _ketQuaGanNhat)
            {
                if (result.IsValid)
                {
                    soFileHopLe++;
                }
                else
                {
                    soFileLoi++;
                    tongSoLoi += result.Errors.Count;
                }
            }

            XmlWriterSettings settings = new XmlWriterSettings
            {
                Indent = true,
                Encoding = new UTF8Encoding(false)
            };

            using (XmlWriter writer = XmlWriter.Create(filePath, settings))
            {
                writer.WriteStartDocument();

                writer.WriteStartElement("BaoCaoXML");

                writer.WriteElementString(
                    "ThoiGianKiemTra",
                    _thoiGianKiemTra.ToString("yyyy-MM-dd HH:mm:ss"));

                writer.WriteStartElement("TongKet");

                writer.WriteElementString(
                    "TongSoFile",
                    _ketQuaGanNhat.Count.ToString());

                writer.WriteElementString(
                    "SoFileHopLe",
                    soFileHopLe.ToString());

                writer.WriteElementString(
                    "SoFileKhongHopLe",
                    soFileLoi.ToString());

                writer.WriteElementString(
                    "TongSoLoi",
                    tongSoLoi.ToString());

                writer.WriteEndElement();

                writer.WriteStartElement("DanhSachFile");

                foreach (XmlValidationResult result in _ketQuaGanNhat)
                {
                    writer.WriteStartElement("File");

                    writer.WriteElementString(
                        "TenFileXML",
                        result.XmlFileName ?? "");

                    writer.WriteElementString(
                        "TenSchema",
                        result.XsdFileName ?? "");

                    writer.WriteElementString(
                        "TrangThai",
                        result.IsValid ? "HopLe" : "KhongHopLe");

                    writer.WriteElementString(
                        "SoLoi",
                        result.Errors.Count.ToString());

                    writer.WriteStartElement("DanhSachLoi");

                    foreach (string error in result.Errors)
                    {
                        writer.WriteElementString(
                            "Loi",
                            error);
                    }

                    writer.WriteEndElement();
                    writer.WriteEndElement();
                }

                writer.WriteEndElement();
                writer.WriteEndElement();

                writer.WriteEndDocument();
            }
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
