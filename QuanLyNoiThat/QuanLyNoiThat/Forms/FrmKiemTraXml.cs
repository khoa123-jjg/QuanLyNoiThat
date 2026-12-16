using System;
using System.Text;
using System.Windows.Forms;
using QuanLyNoiThat.Services;

namespace QuanLyNoiThat.Forms
{
    /// <summary>
    /// Form tiện ích kiểm tra tính hợp lệ của SanPham.xml và DonHang.xml bằng XSD.
    /// </summary>
    public partial class FrmKiemTraXml : Form
    {
        private readonly XmlValidationService _validationService = new XmlValidationService();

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

        private void ChayKiemTra()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("=== KẾT QUẢ KIỂM TRA DỮ LIỆU XML BẰNG XSD ===");
            sb.AppendLine("Thời gian: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"));
            sb.AppendLine();

            AppendResult(sb, _validationService.ValidateXmlFile("SanPham.xml", "SanPham.xsd"));
            sb.AppendLine();
            AppendResult(sb, _validationService.ValidateXmlFile("DonHang.xml", "DonHang.xsd"));

            txtKetQua.Text = sb.ToString();
        }

        private static void AppendResult(StringBuilder sb, XmlValidationResult res)
        {
            sb.AppendFormat("File XML: {0}  |  Schema: {1}", res.XmlFileName, res.XsdFileName);
            sb.AppendLine();
            if (res.IsValid)
            {
                sb.AppendLine("  => TRẠNG THÁI: HỢP LỆ (0 lỗi)");
            }
            else
            {
                sb.AppendFormat("  => TRẠNG THÁI: KHÔNG HỢP LỆ ({0} lỗi)", res.Errors.Count);
                sb.AppendLine();
                foreach (string err in res.Errors)
                {
                    sb.AppendLine("     - " + err);
                }
            }
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
