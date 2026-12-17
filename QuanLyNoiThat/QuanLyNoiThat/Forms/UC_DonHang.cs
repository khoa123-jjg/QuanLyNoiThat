using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using QuanLyNoiThat.Models;
using QuanLyNoiThat.Services;

namespace QuanLyNoiThat.Forms
{
    /// <summary>
    /// UserControl quản lý danh sách đơn hàng theo vai trò (Admin hoặc Nhân viên kho).
    /// </summary>
    public partial class UC_DonHang : UserControl
    {
        private readonly DonHangService _donHangService = new DonHangService();
        private readonly string _maTKNhanVien;
        private readonly string _vaiTro;
        private bool _isLoadingFilter = false;

        public UC_DonHang(string maTKNhanVien = "", string vaiTro = "Admin")
        {
            InitializeComponent();
            _maTKNhanVien = maTKNhanVien;
            _vaiTro = string.IsNullOrWhiteSpace(vaiTro) ? "Admin" : vaiTro.Trim();

            btnTaoMoi.Visible = false;
            ApDungPhanQuyenGiaoDien();
        }

        private bool IsAdmin()
        {
            return string.Equals(_vaiTro, "Admin", StringComparison.OrdinalIgnoreCase);
        }

        private void ApDungPhanQuyenGiaoDien()
        {
            bool laAdmin = IsAdmin();
            btnXacNhanDon.Visible = laAdmin;
            btnXacNhanDon.Enabled = laAdmin;
            btnTuChoi.Visible = laAdmin;
            btnTuChoi.Enabled = laAdmin;
            btnHuyDon.Visible = laAdmin;
            btnHuyDon.Enabled = laAdmin;

            if (!laAdmin)
            {
                // Nhân viên kho chỉ xem chi tiết đơn được phép tiếp nhận
                btnXemChiTiet.Location = new Point(880, 14);
            }
        }

        private void UC_DonHang_Load(object sender, EventArgs e)
        {
            _isLoadingFilter = true;
            cboTrangThai.Items.Clear();
            cboTrangThai.Items.Add("Tất cả");

            if (IsAdmin())
            {
                cboTrangThai.Items.Add(DonHangService.TrangThaiChoXacNhan);
                cboTrangThai.Items.Add(DonHangService.TrangThaiDaXacNhan);
                cboTrangThai.Items.Add(DonHangService.TrangThaiDangChuanBi);
                cboTrangThai.Items.Add(DonHangService.TrangThaiDaXuatKho);
                cboTrangThai.Items.Add(DonHangService.TrangThaiHoanThanh);
                cboTrangThai.Items.Add(DonHangService.TrangThaiDaHuy);
                cboTrangThai.Items.Add(DonHangService.TrangThaiTuChoi);
            }
            else
            {
                cboTrangThai.Items.Add(DonHangService.TrangThaiDaXacNhan);
                cboTrangThai.Items.Add(DonHangService.TrangThaiDangChuanBi);
            }

            cboTrangThai.SelectedIndex = 0;
            _isLoadingFilter = false;

            LoadDanhSach();
        }

        private void LoadDanhSach()
        {
            try
            {
                List<DonHang> list = _donHangService.GetOrdersForRole(_vaiTro);
                HienThiDanhSach(list);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách đơn hàng: " + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void HienThiDanhSach(List<DonHang> list)
        {
            dgvDonHang.DataSource = null;
            dgvDonHang.DataSource = list;

            if (dgvDonHang.Columns.Count > 0)
            {
                dgvDonHang.Columns["MaDH"].HeaderText = "Mã đơn hàng";
                dgvDonHang.Columns["NgayDat"].HeaderText = "Ngày lập";
                dgvDonHang.Columns["NgayDat"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
                dgvDonHang.Columns["TenKhachHang"].HeaderText = "Tên người nhận";
                dgvDonHang.Columns["SoDienThoai"].HeaderText = "Số điện thoại";
                dgvDonHang.Columns["TongTien"].HeaderText = "Tổng tiền (VNĐ)";
                dgvDonHang.Columns["TongTien"].DefaultCellStyle.Format = "N0";
                dgvDonHang.Columns["TrangThai"].HeaderText = "Trạng thái";

                string[] hidden = { "DiaChiGiao", "MaTK", "GhiChu" };
                foreach (string col in hidden)
                {
                    if (dgvDonHang.Columns[col] != null)
                    {
                        dgvDonHang.Columns[col].Visible = false;
                    }
                }
            }
        }

        private string GetSelectedMaDH()
        {
            if (dgvDonHang.CurrentRow == null) return string.Empty;
            return Convert.ToString(dgvDonHang.CurrentRow.Cells["MaDH"].Value);
        }

        private void btnTaoMoi_Click(object sender, EventArgs e)
        {
            using (FrmTaoDonHang frm = new FrmTaoDonHang(_maTKNhanVien))
            {
                if (frm.ShowDialog(this) == DialogResult.OK)
                {
                    LoadDanhSach();
                }
            }
        }

        private void btnXemChiTiet_Click(object sender, EventArgs e)
        {
            MoChiTietDonHang();
        }

        private void dgvDonHang_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                MoChiTietDonHang();
            }
        }

        private void MoChiTietDonHang()
        {
            string maDH = GetSelectedMaDH();
            if (string.IsNullOrEmpty(maDH))
            {
                MessageBox.Show("Vui lòng chọn đơn hàng cần xem.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                DonHang dh = _donHangService.GetById(maDH);
                if (dh == null)
                {
                    MessageBox.Show("Không tìm thấy đơn hàng.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                List<ChiTietDonHang> chiTiet = _donHangService.LayChiTietBangXPath(maDH);
                using (FrmChiTietDonHang frm = new FrmChiTietDonHang(dh, chiTiet))
                {
                    frm.ShowDialog(this);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xem chi tiết đơn hàng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXacNhanDon_Click(object sender, EventArgs e)
        {
            string maDH = GetSelectedMaDH();
            if (string.IsNullOrEmpty(maDH))
            {
                MessageBox.Show("Vui lòng chọn đơn hàng cần xác nhận.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                string.Format("Xác nhận đơn hàng '{0}' (ChoXacNhan -> DaXacNhan)?\nLưu ý: Tồn kho chưa bị trừ ở bước này.", maDH),
                "Xác nhận đơn hàng",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            try
            {
                _donHangService.XacNhanDonHang(maDH, _maTKNhanVien);
                MessageBox.Show("Xác nhận đơn hàng thành công (đơn đã chuyển sang DaXacNhan).",
                    "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDanhSach();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Không thể xác nhận đơn hàng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnTuChoi_Click(object sender, EventArgs e)
        {
            string maDH = GetSelectedMaDH();
            if (string.IsNullOrEmpty(maDH))
            {
                MessageBox.Show("Vui lòng chọn đơn hàng cần từ chối.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string lyDo = PromptLyDo("Từ chối đơn hàng " + maDH, "Nhập lý do từ chối đơn hàng:");
            if (lyDo == null) return;

            try
            {
                _donHangService.TuChoiDonHang(maDH, _maTKNhanVien, lyDo);
                MessageBox.Show("Đã từ chối đơn hàng thành công.",
                    "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDanhSach();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Không thể từ chối đơn hàng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnHuyDon_Click(object sender, EventArgs e)
        {
            string maDH = GetSelectedMaDH();
            if (string.IsNullOrEmpty(maDH))
            {
                MessageBox.Show("Vui lòng chọn đơn hàng cần hủy.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string lyDo = PromptLyDo("Hủy đơn hàng " + maDH, "Nhập lý do hủy đơn hàng:");
            if (lyDo == null) return;

            try
            {
                _donHangService.HuyDonHangAdmin(maDH, _maTKNhanVien, lyDo);
                MessageBox.Show("Đã hủy đơn hàng thành công.",
                    "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDanhSach();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Không thể hủy đơn hàng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private static string PromptLyDo(string title, string caption)
        {
            using (Form prompt = new Form())
            {
                prompt.Width = 420;
                prompt.Height = 185;
                prompt.FormBorderStyle = FormBorderStyle.FixedDialog;
                prompt.Text = title;
                prompt.StartPosition = FormStartPosition.CenterParent;
                prompt.MaximizeBox = false;
                prompt.MinimizeBox = false;

                Label lbl = new Label { Left = 16, Top = 14, Width = 370, Text = caption, Font = new Font("Segoe UI", 9.5F) };
                TextBox txt = new TextBox { Left = 16, Top = 42, Width = 370, Font = new Font("Segoe UI", 10F) };
                Button ok = new Button { Text = "Xác nhận", Left = 205, Width = 90, Top = 92, DialogResult = DialogResult.OK };
                Button cancel = new Button { Text = "Hủy", Left = 302, Width = 84, Top = 92, DialogResult = DialogResult.Cancel };

                prompt.Controls.Add(lbl);
                prompt.Controls.Add(txt);
                prompt.Controls.Add(ok);
                prompt.Controls.Add(cancel);
                prompt.AcceptButton = ok;
                prompt.CancelButton = cancel;

                return prompt.ShowDialog() == DialogResult.OK ? txt.Text : null;
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string maDH = txtTimMaDH.Text.Trim();
            if (string.IsNullOrEmpty(maDH))
            {
                LoadDanhSach();
                return;
            }

            try
            {
                List<DonHang> allowed = _donHangService.GetOrdersForRole(_vaiTro)
                    .Where(d => string.Equals(d.MaDH, maDH, StringComparison.OrdinalIgnoreCase))
                    .ToList();
                HienThiDanhSach(allowed);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tìm kiếm đơn hàng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cboTrangThai_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isLoadingFilter) return;

            string trangThai = cboTrangThai.SelectedItem != null ? cboTrangThai.SelectedItem.ToString() : "Tất cả";
            try
            {
                List<DonHang> list = _donHangService.GetOrdersForRole(_vaiTro);
                if (!string.Equals(trangThai, "Tất cả", StringComparison.OrdinalIgnoreCase))
                {
                    list = list.Where(d => string.Equals(d.TrangThai, trangThai, StringComparison.OrdinalIgnoreCase)).ToList();
                }
                HienThiDanhSach(list);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lọc trạng thái: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtTimMaDH.Text = string.Empty;
            _isLoadingFilter = true;
            cboTrangThai.SelectedIndex = 0;
            _isLoadingFilter = false;
            LoadDanhSach();
        }
    }
}
