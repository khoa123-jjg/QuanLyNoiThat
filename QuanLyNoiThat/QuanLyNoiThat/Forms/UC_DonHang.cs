using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using QuanLyNoiThat.Models;
using QuanLyNoiThat.Services;

namespace QuanLyNoiThat.Forms
{
    /// <summary>
    /// UserControl quản lý danh sách đơn hàng, tìm kiếm, lọc trạng thái, xem chi tiết và xác nhận đơn.
    /// </summary>
    public partial class UC_DonHang : UserControl
    {
        private readonly DonHangService _donHangService = new DonHangService();
        private readonly string _maTKNhanVien;
        private bool _isLoadingFilter = false;

        public UC_DonHang(string maTKNhanVien = "")
        {
            InitializeComponent();
            _maTKNhanVien = maTKNhanVien;

            // Admin không được tự tạo đơn hàng.
            btnTaoMoi.Visible = false;

            // Căn chỉnh lại hai nút còn lại.
            btnXemChiTiet.Location = new System.Drawing.Point(702, 14);
            btnXacNhanDon.Location = new System.Drawing.Point(844, 14);
        }

        private void UC_DonHang_Load(object sender, EventArgs e)
        {
            _isLoadingFilter = true;
            cboTrangThai.Items.Clear();
            cboTrangThai.Items.Add("Tất cả");
            cboTrangThai.Items.Add(DonHangService.TrangThaiChoXacNhan);
            cboTrangThai.Items.Add(DonHangService.TrangThaiDaXacNhan);
            cboTrangThai.Items.Add("HoanThanh");
            cboTrangThai.SelectedIndex = 0;
            _isLoadingFilter = false;

            LoadDanhSach();
        }

        private void LoadDanhSach()
        {
            try
            {
                List<DonHang> list = _donHangService.GetAll();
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
                DonHang dh = _donHangService.TimTheoMaBangXPath(maDH);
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
                string.Format("Xác nhận đơn hàng '{0}' và trừ tồn kho sản phẩm?", maDH),
                "Xác nhận đơn hàng",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            try
            {
                _donHangService.XacNhanDonHang(maDH);
                MessageBox.Show("Xác nhận đơn hàng và cập nhật tồn kho thành công.",
                    "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDanhSach();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Không thể xác nhận đơn hàng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
                DonHang dh = _donHangService.TimTheoMaBangXPath(maDH);
                HienThiDanhSach(dh != null ? new List<DonHang> { dh } : new List<DonHang>());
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
                List<DonHang> filtered = _donHangService.LocTheoTrangThaiBangXPath(trangThai);
                HienThiDanhSach(filtered);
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
