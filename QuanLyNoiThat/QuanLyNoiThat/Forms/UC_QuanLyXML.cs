using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using QuanLyNoiThat.Services;

namespace QuanLyNoiThat.Forms
{
    /// <summary>
    /// UserControl thực hiện Nhập / Xuất dữ liệu XML kết nối trực tiếp với SQL Server.
    /// </summary>
    public partial class UC_QuanLyXML : UserControl
    {
        private readonly XmlImportExportService _service = new XmlImportExportService();
        private XmlImportPreviewResult _lastPreview;

        public UC_QuanLyXML()
        {
            InitializeComponent();
        }

        private void UC_QuanLyXML_Load(object sender, EventArgs e)
        {
            cboLoaiDuLieu.Items.Clear();
            cboLoaiDuLieu.Items.Add("Sản phẩm");
            cboLoaiDuLieu.Items.Add("Danh mục sản phẩm");
            cboLoaiDuLieu.Items.Add("Nhà cung cấp");
            cboLoaiDuLieu.SelectedIndex = 0;
        }

        private LoaiDuLieuXml GetSelectedLoai()
        {
            switch (cboLoaiDuLieu.SelectedIndex)
            {
                case 1: return LoaiDuLieuXml.DanhMuc;
                case 2: return LoaiDuLieuXml.NhaCungCap;
                default: return LoaiDuLieuXml.SanPham;
            }
        }

        private string GetDefaultFileName(LoaiDuLieuXml loai)
        {
            string prefix;
            switch (loai)
            {
                case LoaiDuLieuXml.DanhMuc: prefix = "DanhMuc"; break;
                case LoaiDuLieuXml.NhaCungCap: prefix = "NhaCungCap"; break;
                default: prefix = "SanPham"; break;
            }
            return string.Format("{0}_{1}.xml", prefix, DateTime.Now.ToString("yyyyMMdd_HHmmss"));
        }

        private void btnXuatXml_Click(object sender, EventArgs e)
        {
            LoaiDuLieuXml loai = GetSelectedLoai();

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Title = "Chọn nơi lưu file XML";
                sfd.Filter = "XML Files (*.xml)|*.xml";
                sfd.DefaultExt = "xml";
                sfd.AddExtension = true;
                sfd.FileName = GetDefaultFileName(loai);

                if (sfd.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }

                try
                {
                    int exportedCount = _service.ExportToXml(loai, sfd.FileName);
                    lblFilePath.Text = sfd.FileName;
                    lblThongBao.ForeColor = Color.FromArgb(22, 163, 74);
                    lblThongBao.Text = string.Format("Xuất XML thành công ({0} bản ghi từ SQL Server).", exportedCount);

                    MessageBox.Show(
                        string.Format("Xuất thành công {0} bản ghi ra file:\n{1}", exportedCount, sfd.FileName),
                        "Xuất XML thành công",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    lblThongBao.ForeColor = Color.FromArgb(220, 38, 38);
                    lblThongBao.Text = "Xuất XML thất bại: " + ex.Message;
                    MessageBox.Show("Lỗi khi xuất XML:\n" + ex.Message,
                        "Lỗi xuất XML", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnNhapXml_Click(object sender, EventArgs e)
        {
            LoaiDuLieuXml loai = GetSelectedLoai();

            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "Chọn file XML cần nhập vào SQL Server";
                ofd.Filter = "XML Files (*.xml)|*.xml";

                if (ofd.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }

                try
                {
                    _lastPreview = _service.PreviewImportFromXml(loai, ofd.FileName);
                    HienThiKetQuaKiemTra(_lastPreview);
                }
                catch (Exception ex)
                {
                    _lastPreview = null;
                    btnXacNhanNhap.Enabled = false;
                    lblThongBao.ForeColor = Color.FromArgb(220, 38, 38);
                    lblThongBao.Text = "Không thể kiểm tra file XML: " + ex.Message;
                    MessageBox.Show("Lỗi kiểm tra file XML:\n" + ex.Message,
                        "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void HienThiKetQuaKiemTra(XmlImportPreviewResult preview)
        {
            lblFilePath.Text = preview.FilePath;
            lblTongDoc.Text = "Tổng đọc: " + preview.TongBanGhiDocDuoc;
            lblHopLe.Text = "Hợp lệ (mới): " + preview.SoBanGhiHopLe;
            lblTrungSql.Text = "Trùng mã SQL (bỏ qua): " + preview.DuplicateInSql.Count;
            lblSoLoi.Text = "Không hợp lệ / Lỗi: " + preview.Errors.Count;

            List<XmlImportIssue> issues = new List<XmlImportIssue>();
            issues.AddRange(preview.Errors);
            issues.AddRange(preview.DuplicateInSql);

            dgvChiTietLoi.DataSource = null;
            dgvChiTietLoi.DataSource = issues;
            if (dgvChiTietLoi.Columns.Count > 0)
            {
                dgvChiTietLoi.Columns["MaBanGhi"].HeaderText = "Mã bản ghi";
                dgvChiTietLoi.Columns["LoaiVanDe"].HeaderText = "Phân loại";
                dgvChiTietLoi.Columns["ChiTiet"].HeaderText = "Nguyên nhân chi tiết";
            }

            btnXacNhanNhap.Enabled = preview.SoBanGhiHopLe > 0;

            if (preview.SoBanGhiHopLe > 0)
            {
                lblThongBao.ForeColor = Color.FromArgb(37, 99, 235);
                lblThongBao.Text = string.Format(
                    "Kiểm tra xong: có {0} bản ghi hợp lệ sẵn sàng nhập vào SQL Server. Bấm 'Xác nhận nhập vào SQL' để lưu.",
                    preview.SoBanGhiHopLe);
            }
            else
            {
                lblThongBao.ForeColor = Color.FromArgb(220, 38, 38);
                lblThongBao.Text = "Không có bản ghi hợp lệ mới để nhập vào SQL Server.";
            }
        }

        private void btnXacNhanNhap_Click(object sender, EventArgs e)
        {
            if (_lastPreview == null || _lastPreview.SoBanGhiHopLe == 0)
            {
                MessageBox.Show("Không có bản ghi hợp lệ để nhập.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string msg = string.Format(
                "Xác nhận nhập {0} bản ghi hợp lệ vào SQL Server?\n" +
                "- Bản ghi trùng mã trong SQL Server (sẽ bỏ qua): {1}\n" +
                "- Bản ghi lỗi (không nhập): {2}",
                _lastPreview.SoBanGhiHopLe,
                _lastPreview.DuplicateInSql.Count,
                _lastPreview.Errors.Count);

            DialogResult confirm = MessageBox.Show(msg, "Xác nhận nhập dữ liệu XML",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
            {
                return;
            }

            try
            {
                int inserted = _service.CommitImport(_lastPreview);
                btnXacNhanNhap.Enabled = false;
                lblThongBao.ForeColor = Color.FromArgb(22, 163, 74);
                lblThongBao.Text = string.Format("Đã nhập thành công {0} bản ghi vào SQL Server.", inserted);

                MessageBox.Show(
                    string.Format("Đã nhập thành công {0} bản ghi mới vào SQL Server!", inserted),
                    "Nhập XML thành công",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                lblThongBao.ForeColor = Color.FromArgb(220, 38, 38);
                lblThongBao.Text = "Lỗi khi lưu vào SQL Server: " + ex.Message;
                MessageBox.Show(ex.Message, "Lỗi nhập SQL Server", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
