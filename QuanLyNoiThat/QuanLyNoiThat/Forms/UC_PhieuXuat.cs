using System;
using System.Collections.Generic;
using System.Windows.Forms;
using QuanLyNoiThat.Models;
using QuanLyNoiThat.Services;

namespace QuanLyNoiThat.Forms
{
    /// <summary>
    /// UserControl quản lý phiếu xuất kho và tiếp nhận đơn hàng.
    /// Nhân viên kho thực hiện đầy đủ quy trình; Admin chỉ được xem thông tin.
    /// </summary>
    public partial class UC_PhieuXuat : UserControl
    {
        private readonly PhieuXuatService _service = new PhieuXuatService();
        private readonly string _maTK;
        private readonly string _vaiTro;
        private bool _isLoadingFilter = false;

        public UC_PhieuXuat(string maTK = "", string vaiTro = "NhanVien")
        {
            InitializeComponent();
            _maTK = maTK;
            _vaiTro = string.IsNullOrWhiteSpace(vaiTro) ? "NhanVien" : vaiTro.Trim();
            ApDungPhanQuyen();
        }

        private bool IsWarehouseStaff()
        {
            return string.Equals(_vaiTro, "NhanVien", StringComparison.OrdinalIgnoreCase);
        }

        private void ApDungPhanQuyen()
        {
            bool laNVKho = IsWarehouseStaff();
            btnTiepNhanDon.Visible = laNVKho;
            btnTiepNhanDon.Enabled = laNVKho;
            btnLapPhieuXuat.Visible = laNVKho;
            btnLapPhieuXuat.Enabled = laNVKho;
            btnXacNhanXuat.Visible = laNVKho;
            btnXacNhanXuat.Enabled = laNVKho;
            cboKho.Enabled = laNVKho;
        }

        private void UC_PhieuXuat_Load(object sender, EventArgs e)
        {
            _isLoadingFilter = true;
            try
            {
                cboTrangThaiPX.Items.Clear();
                cboTrangThaiPX.Items.Add("ALL");
                cboTrangThaiPX.Items.Add(PhieuXuatService.TrangThaiLap);
                cboTrangThaiPX.Items.Add(PhieuXuatService.TrangThaiHoanThanh);
                cboTrangThaiPX.Items.Add(PhieuXuatService.TrangThaiHuy);
                cboTrangThaiPX.SelectedIndex = 0;

                cboKho.DataSource = _service.GetKhos();
                cboKho.DisplayMember = "TenKho";
                cboKho.ValueMember = "MaKho";
            }
            catch
            {
                cboKho.DataSource = null;
            }
            finally
            {
                _isLoadingFilter = false;
            }

            LoadDonCanXuat();
            LoadDanhSachPhieuXuat();
        }

        private void LoadDonCanXuat()
        {
            try
            {
                List<DonHang> list = _service.GetOrdersForExport();
                dgvDonCanXuat.DataSource = null;
                dgvDonCanXuat.DataSource = list;

                if (dgvDonCanXuat.Columns.Count > 0)
                {
                    dgvDonCanXuat.Columns["MaDH"].HeaderText = "Mã đơn hàng";
                    dgvDonCanXuat.Columns["NgayDat"].HeaderText = "Ngày đặt";
                    dgvDonCanXuat.Columns["NgayDat"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
                    dgvDonCanXuat.Columns["TenKhachHang"].HeaderText = "Khách hàng";
                    dgvDonCanXuat.Columns["SoDienThoai"].HeaderText = "SĐT";
                    dgvDonCanXuat.Columns["TongTien"].HeaderText = "Tổng tiền (VNĐ)";
                    dgvDonCanXuat.Columns["TongTien"].DefaultCellStyle.Format = "N0";
                    dgvDonCanXuat.Columns["TrangThai"].HeaderText = "Trạng thái";

                    string[] hidden = { "DiaChiGiao", "MaTK", "GhiChu" };
                    foreach (string col in hidden)
                    {
                        if (dgvDonCanXuat.Columns[col] != null)
                            dgvDonCanXuat.Columns[col].Visible = false;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải đơn hàng cần xuất: " + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadDanhSachPhieuXuat()
        {
            try
            {
                string status = cboTrangThaiPX.SelectedItem != null ? cboTrangThaiPX.SelectedItem.ToString() : "ALL";
                List<PhieuXuat> list = _service.GetAll(txtTimMaPX.Text, status);
                dgvPhieuXuat.DataSource = null;
                dgvPhieuXuat.DataSource = list;

                if (dgvPhieuXuat.Columns.Count > 0)
                {
                    dgvPhieuXuat.Columns["MaPX"].HeaderText = "Mã phiếu xuất";
                    dgvPhieuXuat.Columns["NgayXuat"].HeaderText = "Ngày xuất";
                    dgvPhieuXuat.Columns["NgayXuat"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
                    dgvPhieuXuat.Columns["MaDH"].HeaderText = "Mã đơn hàng";
                    dgvPhieuXuat.Columns["TenKho"].HeaderText = "Kho xuất";
                    dgvPhieuXuat.Columns["TenNguoiLap"].HeaderText = "Nhân viên lập";
                    dgvPhieuXuat.Columns["TrangThai"].HeaderText = "Trạng thái";

                    string[] hidden = { "MaKho", "MaTK" };
                    foreach (string col in hidden)
                    {
                        if (dgvPhieuXuat.Columns[col] != null)
                            dgvPhieuXuat.Columns[col].Visible = false;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách phiếu xuất: " + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string GetSelectedMaDH()
        {
            if (dgvDonCanXuat.CurrentRow == null) return string.Empty;
            return Convert.ToString(dgvDonCanXuat.CurrentRow.Cells["MaDH"].Value);
        }

        private string GetSelectedMaPX()
        {
            if (dgvPhieuXuat.CurrentRow == null) return string.Empty;
            return Convert.ToString(dgvPhieuXuat.CurrentRow.Cells["MaPX"].Value);
        }

        private void btnTiepNhanDon_Click(object sender, EventArgs e)
        {
            string maDH = GetSelectedMaDH();
            if (string.IsNullOrEmpty(maDH))
            {
                MessageBox.Show("Vui lòng chọn đơn hàng cần tiếp nhận.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                _service.ReceiveOrder(maDH, _maTK);
                MessageBox.Show("Đã tiếp nhận đơn hàng '" + maDH + "' (Trạng thái: DangChuanBi).",
                    "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDonCanXuat();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Không thể tiếp nhận đơn", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnLapPhieuXuat_Click(object sender, EventArgs e)
        {
            string maDH = GetSelectedMaDH();
            if (string.IsNullOrEmpty(maDH))
            {
                MessageBox.Show("Vui lòng chọn đơn hàng cần lập phiếu xuất.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string maKho = cboKho.SelectedValue != null ? cboKho.SelectedValue.ToString() : "";
            try
            {
                string maPX = _service.CreateExportDraft(maDH, maKho, _maTK);
                MessageBox.Show(
                    string.Format("Đã lập phiếu xuất '{0}' cho đơn '{1}' (Trạng thái: Lap, chưa trừ tồn kho).", maPX, maDH),
                    "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDanhSachPhieuXuat();
                tabPhieuXuat.SelectedTab = tabDanhSachPhieu;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Không thể lập phiếu xuất", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnLamMoiDon_Click(object sender, EventArgs e)
        {
            LoadDonCanXuat();
        }

        private void btnXemChiTietPX_Click(object sender, EventArgs e)
        {
            MoChiTietPX();
        }

        private void dgvPhieuXuat_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) MoChiTietPX();
        }

        private void MoChiTietPX()
        {
            string maPX = GetSelectedMaPX();
            if (string.IsNullOrEmpty(maPX))
            {
                MessageBox.Show("Vui lòng chọn phiếu xuất cần xem.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                PhieuXuat px = _service.GetById(maPX);
                if (px == null) return;
                using (FrmChiTietPhieuXuat frm = new FrmChiTietPhieuXuat(px))
                {
                    frm.ShowDialog(this);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXacNhanXuat_Click(object sender, EventArgs e)
        {
            string maPX = GetSelectedMaPX();
            if (string.IsNullOrEmpty(maPX))
            {
                MessageBox.Show("Vui lòng chọn phiếu xuất cần xác nhận.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                string.Format("Xác nhận hoàn tất xuất kho cho phiếu '{0}'?\nHệ thống sẽ trừ tồn kho sản phẩm, ghi lịch sử và chuyển đơn hàng sang DaXuatKho.", maPX),
                "Xác nhận xuất kho",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            try
            {
                _service.CompleteExport(maPX, _maTK);
                MessageBox.Show("Xác nhận xuất kho thành công!",
                    "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDonCanXuat();
                LoadDanhSachPhieuXuat();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Không thể xác nhận xuất kho", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnTimPX_Click(object sender, EventArgs e)
        {
            LoadDanhSachPhieuXuat();
        }

        private void cboTrangThaiPX_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!_isLoadingFilter) LoadDanhSachPhieuXuat();
        }

        private void btnLamMoiPX_Click(object sender, EventArgs e)
        {
            txtTimMaPX.Text = string.Empty;
            _isLoadingFilter = true;
            cboTrangThaiPX.SelectedIndex = 0;
            _isLoadingFilter = false;
            LoadDanhSachPhieuXuat();
        }
    }
}
