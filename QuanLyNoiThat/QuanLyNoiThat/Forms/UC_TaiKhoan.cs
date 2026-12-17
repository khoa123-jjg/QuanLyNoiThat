using System;
using System.Collections.Generic;
using System.Windows.Forms;
using QuanLyNoiThat.Models;
using QuanLyNoiThat.Services;

namespace QuanLyNoiThat.Forms
{
    /// <summary>
    /// UserControl quản lý tài khoản và nhân viên kho dành cho Admin.
    /// </summary>
    public partial class UC_TaiKhoan : UserControl
    {
        private readonly TaiKhoanService _service = new TaiKhoanService();
        private readonly string _maTKAdmin;
        private bool _isLoadingFilter = false;
        private bool _isEditMode = false;

        public UC_TaiKhoan(string maTKAdmin = "")
        {
            InitializeComponent();
            _maTKAdmin = maTKAdmin;
        }

        private void UC_TaiKhoan_Load(object sender, EventArgs e)
        {
            _isLoadingFilter = true;
            try
            {
                cboVaiTro.Items.Clear();
                cboVaiTro.Items.Add("Admin");
                cboVaiTro.Items.Add("NhanVien");
                cboVaiTro.Items.Add("KhachHang");
                cboVaiTro.SelectedIndex = 2;

                cboLocVaiTro.Items.Clear();
                cboLocVaiTro.Items.Add("ALL");
                cboLocVaiTro.Items.Add("Admin");
                cboLocVaiTro.Items.Add("NhanVien");
                cboLocVaiTro.Items.Add("KhachHang");
                cboLocVaiTro.SelectedIndex = 0;

                LoadKhos();
                PrepareNewInputs();
            }
            finally
            {
                _isLoadingFilter = false;
            }

            LoadDanhSach();
        }

        private void LoadKhos()
        {
            try
            {
                List<Kho> khos = _service.GetAllKho();
                cboKho.DataSource = khos;
                cboKho.DisplayMember = "TenKho";
                cboKho.ValueMember = "MaKho";
            }
            catch
            {
                cboKho.DataSource = null;
            }
        }

        private void LoadDanhSach()
        {
            try
            {
                string vaiTro = cboLocVaiTro.SelectedItem != null ? cboLocVaiTro.SelectedItem.ToString() : "ALL";
                List<TaiKhoanView> list = _service.GetAllAccounts(_maTKAdmin, txtTimKiem.Text, vaiTro);
                dgvTaiKhoan.DataSource = null;
                dgvTaiKhoan.DataSource = list;

                if (dgvTaiKhoan.Columns.Count > 0)
                {
                    dgvTaiKhoan.Columns["MaTK"].HeaderText = "Mã TK";
                    dgvTaiKhoan.Columns["TenDangNhap"].HeaderText = "Tên đăng nhập";
                    dgvTaiKhoan.Columns["HoTen"].HeaderText = "Họ tên";
                    dgvTaiKhoan.Columns["VaiTro"].HeaderText = "Vai trò";
                    dgvTaiKhoan.Columns["TrangThai"].HeaderText = "Hoạt động";
                    dgvTaiKhoan.Columns["NgayTao"].HeaderText = "Ngày tạo";
                    dgvTaiKhoan.Columns["NgayTao"].DefaultCellStyle.Format = "dd/MM/yyyy";
                    dgvTaiKhoan.Columns["MaNhanVien"].HeaderText = "Mã NV kho";
                    dgvTaiKhoan.Columns["TenKho"].HeaderText = "Kho phân công";
                    dgvTaiKhoan.Columns["ChucVu"].HeaderText = "Chức vụ";
                    dgvTaiKhoan.Columns["NgayVaoLam"].HeaderText = "Ngày vào làm";
                    dgvTaiKhoan.Columns["NgayVaoLam"].DefaultCellStyle.Format = "dd/MM/yyyy";

                    if (dgvTaiKhoan.Columns["MaKho"] != null)
                        dgvTaiKhoan.Columns["MaKho"].Visible = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách tài khoản: " + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ToggleKhoPanel()
        {
            string role = cboVaiTro.SelectedItem != null ? cboVaiTro.SelectedItem.ToString() : "";
            bool isWarehouseStaff = string.Equals(role, "NhanVien", StringComparison.OrdinalIgnoreCase);
            grpNhanVienKho.Enabled = isWarehouseStaff;
            grpNhanVienKho.Visible = isWarehouseStaff;
        }

        private void cboVaiTro_SelectedIndexChanged(object sender, EventArgs e)
        {
            ToggleKhoPanel();
        }

        private void PrepareNewInputs()
        {
            _isEditMode = false;
            txtTenDN.ReadOnly = false;
            txtTenDN.Text = string.Empty;
            txtMatKhau.Text = string.Empty;
            txtHoTen.Text = string.Empty;
            chkTrangThai.Checked = true;
            txtChucVu.Text = "Nhân viên kho";
            dtpNgayVaoLam.Value = DateTime.Today;

            try
            {
                txtMaTK.Text = _service.GenerateNewMaTK();
                txtMaNV.Text = _service.GenerateNewMaNhanVien();
            }
            catch
            {
                txtMaTK.Text = string.Empty;
                txtMaNV.Text = string.Empty;
            }

            ToggleKhoPanel();
            txtTenDN.Focus();
        }

        private TaiKhoan BuildTaiKhoan()
        {
            return new TaiKhoan
            {
                MaTK = txtMaTK.Text.Trim(),
                TenDangNhap = txtTenDN.Text.Trim(),
                MatKhau = txtMatKhau.Text,
                HoTen = txtHoTen.Text.Trim(),
                VaiTro = cboVaiTro.SelectedItem != null ? cboVaiTro.SelectedItem.ToString() : "",
                TrangThai = chkTrangThai.Checked
            };
        }

        private NhanVienKho BuildNhanVienKho()
        {
            string role = cboVaiTro.SelectedItem != null ? cboVaiTro.SelectedItem.ToString() : "";
            if (!string.Equals(role, "NhanVien", StringComparison.OrdinalIgnoreCase))
                return null;

            return new NhanVienKho
            {
                MaTK = txtMaTK.Text.Trim(),
                MaNhanVien = txtMaNV.Text.Trim(),
                MaKho = cboKho.SelectedValue != null ? cboKho.SelectedValue.ToString() : null,
                ChucVu = txtChucVu.Text.Trim(),
                NgayVaoLam = dtpNgayVaoLam.Value.Date
            };
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                if (_isEditMode)
                {
                    MessageBox.Show("Đang ở chế độ xem/sửa tài khoản cũ. Hãy bấm 'Làm mới' trước khi thêm tài khoản mới.",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                _service.CreateAccount(_maTKAdmin, BuildTaiKhoan(), BuildNhanVienKho());
                MessageBox.Show("Thêm tài khoản thành công.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDanhSach();
                PrepareNewInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Không thể thêm tài khoản", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            try
            {
                _service.UpdateAccount(_maTKAdmin, BuildTaiKhoan(), BuildNhanVienKho(), txtMatKhau.Text);
                MessageBox.Show("Cập nhật tài khoản thành công.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDanhSach();
                PrepareNewInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Không thể cập nhật tài khoản", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnKhoaMo_Click(object sender, EventArgs e)
        {
            TaiKhoanView selected = dgvTaiKhoan.CurrentRow != null
                ? dgvTaiKhoan.CurrentRow.DataBoundItem as TaiKhoanView
                : null;

            if (selected == null)
            {
                MessageBox.Show("Vui lòng chọn tài khoản cần khóa hoặc mở khóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool trangThaiMoi = !selected.TrangThai;
            string actionText = trangThaiMoi ? "mở khóa" : "khóa";

            DialogResult confirm = MessageBox.Show(
                string.Format("Bạn có chắc chắn muốn {0} tài khoản '{1}' ({2})?", actionText, selected.TenDangNhap, selected.MaTK),
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            try
            {
                _service.SetTrangThai(_maTKAdmin, selected.MaTK, trangThaiMoi);
                MessageBox.Show("Đã " + actionText + " tài khoản thành công.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDanhSach();
                PrepareNewInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Không thể thực hiện", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtTimKiem.Text = string.Empty;
            _isLoadingFilter = true;
            cboLocVaiTro.SelectedIndex = 0;
            _isLoadingFilter = false;
            PrepareNewInputs();
            LoadDanhSach();
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            LoadDanhSach();
        }

        private void cboLocVaiTro_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!_isLoadingFilter)
            {
                LoadDanhSach();
            }
        }

        private void dgvTaiKhoan_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvTaiKhoan.Rows.Count) return;

            TaiKhoanView row = dgvTaiKhoan.Rows[e.RowIndex].DataBoundItem as TaiKhoanView;
            if (row == null) return;

            _isEditMode = true;
            txtMaTK.Text = row.MaTK;
            txtTenDN.Text = row.TenDangNhap;
            txtTenDN.ReadOnly = true;
            txtMatKhau.Text = string.Empty; // Không hiển thị mật khẩu cũ
            txtHoTen.Text = row.HoTen;
            cboVaiTro.SelectedItem = row.VaiTro;
            chkTrangThai.Checked = row.TrangThai;

            if (string.Equals(row.VaiTro, "NhanVien", StringComparison.OrdinalIgnoreCase))
            {
                txtMaNV.Text = string.IsNullOrWhiteSpace(row.MaNhanVien) ? _service.GenerateNewMaNhanVien() : row.MaNhanVien;
                txtChucVu.Text = string.IsNullOrWhiteSpace(row.ChucVu) ? "Nhân viên kho" : row.ChucVu;
                if (!string.IsNullOrWhiteSpace(row.MaKho))
                    cboKho.SelectedValue = row.MaKho;
                dtpNgayVaoLam.Value = row.NgayVaoLam ?? DateTime.Today;
            }

            ToggleKhoPanel();
        }
    }
}
