using System;
using System.Collections.Generic;
using System.Windows.Forms;
using QuanLyNoiThat.Models;
using QuanLyNoiThat.Services;

namespace QuanLyNoiThat.Forms
{
    public partial class UC_PhieuNhap : UserControl
    {
        private readonly PhieuNhapService _service = new PhieuNhapService();
        private readonly string _maTKNhanVien;
        private bool _isLoadingFilter = false;

        public UC_PhieuNhap(string maTKNhanVien = "")
        {
            InitializeComponent();
            _maTKNhanVien = maTKNhanVien;
        }

        private void UC_PhieuNhap_Load(object sender, EventArgs e)
        {
            _isLoadingFilter = true;
            cboTrangThai.Items.Clear();
            cboTrangThai.Items.Add("ALL");
            cboTrangThai.Items.Add(PhieuNhapService.TrangThaiNhap);
            cboTrangThai.Items.Add(PhieuNhapService.TrangThaiHoanThanh);
            cboTrangThai.Items.Add(PhieuNhapService.TrangThaiHuy);
            cboTrangThai.SelectedIndex = 0;
            _isLoadingFilter = false;

            LoadDanhSach();
        }

        private void LoadDanhSach()
        {
            try
            {
                string status = cboTrangThai.SelectedItem != null ? cboTrangThai.SelectedItem.ToString() : "ALL";
                List<PhieuNhap> list = _service.GetAll(txtTimMaPN.Text, status);
                dgvPhieuNhap.DataSource = null;
                dgvPhieuNhap.DataSource = list;

                if (dgvPhieuNhap.Columns.Count > 0)
                {
                    dgvPhieuNhap.Columns["MaPN"].HeaderText = "Mã phiếu";
                    dgvPhieuNhap.Columns["NgayNhap"].HeaderText = "Ngày nhập";
                    dgvPhieuNhap.Columns["NgayNhap"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
                    dgvPhieuNhap.Columns["TenNCC"].HeaderText = "Nhà cung cấp";
                    dgvPhieuNhap.Columns["TenKho"].HeaderText = "Kho nhập";
                    dgvPhieuNhap.Columns["TenNguoiLap"].HeaderText = "Người lập";
                    dgvPhieuNhap.Columns["TongTien"].HeaderText = "Tổng tiền (VNĐ)";
                    dgvPhieuNhap.Columns["TongTien"].DefaultCellStyle.Format = "N0";
                    dgvPhieuNhap.Columns["TrangThai"].HeaderText = "Trạng thái";

                    string[] hidden = { "MaNCC", "MaTK", "MaKho" };
                    foreach (string col in hidden)
                    {
                        if (dgvPhieuNhap.Columns[col] != null)
                            dgvPhieuNhap.Columns[col].Visible = false;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách phiếu nhập: " + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string GetSelectedMaPN()
        {
            if (dgvPhieuNhap.CurrentRow == null) return string.Empty;
            return Convert.ToString(dgvPhieuNhap.CurrentRow.Cells["MaPN"].Value);
        }

        private void btnLapPhieu_Click(object sender, EventArgs e)
        {
            using (FrmLapSuaPhieuNhap frm = new FrmLapSuaPhieuNhap(_maTKNhanVien))
            {
                if (frm.ShowDialog(this) == DialogResult.OK)
                {
                    LoadDanhSach();
                }
            }
        }

        private void btnSuaPhieu_Click(object sender, EventArgs e)
        {
            string maPN = GetSelectedMaPN();
            if (string.IsNullOrEmpty(maPN))
            {
                MessageBox.Show("Vui lòng chọn phiếu nhập cần sửa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                PhieuNhap pn = _service.GetById(maPN);
                if (pn == null)
                {
                    MessageBox.Show("Không tìm thấy phiếu nhập.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (!string.Equals(pn.TrangThai, PhieuNhapService.TrangThaiNhap, StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show("Chỉ được sửa phiếu nhập đang ở trạng thái 'Nhap'.", "Không thể sửa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using (FrmLapSuaPhieuNhap frm = new FrmLapSuaPhieuNhap(_maTKNhanVien, pn))
                {
                    if (frm.ShowDialog(this) == DialogResult.OK)
                    {
                        LoadDanhSach();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXemChiTiet_Click(object sender, EventArgs e)
        {
            MoChiTiet();
        }

        private void dgvPhieuNhap_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) MoChiTiet();
        }

        private void MoChiTiet()
        {
            string maPN = GetSelectedMaPN();
            if (string.IsNullOrEmpty(maPN))
            {
                MessageBox.Show("Vui lòng chọn phiếu nhập cần xem.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                PhieuNhap pn = _service.GetById(maPN);
                if (pn == null) return;
                using (FrmChiTietPhieuNhap frm = new FrmChiTietPhieuNhap(pn))
                {
                    frm.ShowDialog(this);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXacNhanHoanTat_Click(object sender, EventArgs e)
        {
            string maPN = GetSelectedMaPN();
            if (string.IsNullOrEmpty(maPN))
            {
                MessageBox.Show("Vui lòng chọn phiếu nhập cần xác nhận.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                string.Format("Xác nhận hoàn tất phiếu nhập '{0}' và cộng tồn kho sản phẩm?", maPN),
                "Xác nhận nhập kho",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            try
            {
                _service.CompleteReceipt(maPN, _maTKNhanVien);
                MessageBox.Show("Xác nhận nhập kho thành công! Tồn kho và lịch sử đã được cập nhật.",
                    "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDanhSach();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Không thể xác nhận phiếu nhập", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnHuyPhieu_Click(object sender, EventArgs e)
        {
            string maPN = GetSelectedMaPN();
            if (string.IsNullOrEmpty(maPN))
            {
                MessageBox.Show("Vui lòng chọn phiếu nhập cần hủy.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                string.Format("Bạn có chắc muốn hủy phiếu nhập '{0}'?", maPN),
                "Xác nhận hủy phiếu",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            try
            {
                _service.CancelReceipt(maPN, _maTKNhanVien);
                MessageBox.Show("Đã hủy phiếu nhập thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDanhSach();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Không thể hủy phiếu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            LoadDanhSach();
        }

        private void cboTrangThai_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!_isLoadingFilter) LoadDanhSach();
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtTimMaPN.Text = string.Empty;
            _isLoadingFilter = true;
            cboTrangThai.SelectedIndex = 0;
            _isLoadingFilter = false;
            LoadDanhSach();
        }
    }
}
