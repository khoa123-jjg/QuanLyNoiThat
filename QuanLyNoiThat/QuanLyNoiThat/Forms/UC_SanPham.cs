using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using QuanLyNoiThat.Models;
using QuanLyNoiThat.Services;

namespace QuanLyNoiThat.Forms
{
    /// <summary>
    /// UserControl quản lý sản phẩm nội thất (CRUD, tìm kiếm, lọc theo danh mục, chọn hình ảnh).
    /// </summary>
    public partial class UC_SanPham : UserControl
    {
        private readonly SanPhamService _sanPhamService = new SanPhamService();
        private readonly DanhMucService _danhMucService = new DanhMucService();
        private readonly NhaCungCapService _nccService = new NhaCungCapService();
        private bool _isLoadingFilter = false;

        public UC_SanPham()
        {
            InitializeComponent();
        }

        private void UC_SanPham_Load(object sender, EventArgs e)
        {
            LoadComboBoxes();
            LoadDanhSach();
        }

        private void LoadComboBoxes()
        {
            _isLoadingFilter = true;
            try
            {
                List<DanhMuc> danhMucs = _danhMucService.GetAll();
                cboDanhMuc.DataSource = new List<DanhMuc>(danhMucs);
                cboDanhMuc.DisplayMember = "TenDM";
                cboDanhMuc.ValueMember = "MaDM";

                List<DanhMuc> filterList = new List<DanhMuc>
                {
                    new DanhMuc { MaDM = "ALL", TenDM = "-- Tất cả danh mục --" }
                };
                filterList.AddRange(danhMucs);
                cboLocDanhMuc.DataSource = filterList;
                cboLocDanhMuc.DisplayMember = "TenDM";
                cboLocDanhMuc.ValueMember = "MaDM";

                List<NhaCungCap> nccs = _nccService.GetAll();
                cboNhaCungCap.DataSource = nccs;
                cboNhaCungCap.DisplayMember = "TenNCC";
                cboNhaCungCap.ValueMember = "MaNCC";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh mục/nhà cung cấp: " + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _isLoadingFilter = false;
            }
        }

        private void LoadDanhSach()
        {
            try
            {
                string keyword = txtTimKiem.Text;
                string maDM = cboLocDanhMuc.SelectedValue != null
                    ? cboLocDanhMuc.SelectedValue.ToString()
                    : "ALL";

                List<SanPham> list = _sanPhamService.SearchAndFilter(keyword, maDM);
                dgvSanPham.DataSource = null;
                dgvSanPham.DataSource = list;
                FormatGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách sản phẩm: " + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormatGrid()
        {
            if (dgvSanPham.Columns.Count == 0) return;

            dgvSanPham.Columns["MaSP"].HeaderText = "Mã SP";
            dgvSanPham.Columns["TenSP"].HeaderText = "Tên sản phẩm";
            dgvSanPham.Columns["MaDM"].HeaderText = "Mã DM";
            dgvSanPham.Columns["MaNCC"].HeaderText = "Mã NCC";
            dgvSanPham.Columns["ChatLieu"].HeaderText = "Chất liệu";
            dgvSanPham.Columns["KichThuoc"].HeaderText = "Kích thước";
            dgvSanPham.Columns["MauSac"].HeaderText = "Màu sắc";
            dgvSanPham.Columns["GiaNhap"].HeaderText = "Giá nhập";
            dgvSanPham.Columns["GiaNhap"].DefaultCellStyle.Format = "N0";
            dgvSanPham.Columns["GiaBan"].HeaderText = "Giá bán";
            dgvSanPham.Columns["GiaBan"].DefaultCellStyle.Format = "N0";
            dgvSanPham.Columns["SoLuongTon"].HeaderText = "Tồn kho";
            dgvSanPham.Columns["DonViTinh"].HeaderText = "ĐVT";
            dgvSanPham.Columns["HinhAnh"].Visible = false;
        }

        private SanPham BuildSanPhamFromInputs()
        {
            decimal giaNhap;
            decimal giaBan;
            int soLuongTon;

            if (!decimal.TryParse(txtGiaNhap.Text.Trim(), out giaNhap) || giaNhap < 0)
            {
                throw new ArgumentException("Giá nhập phải là số lớn hơn hoặc bằng 0.");
            }
            if (!decimal.TryParse(txtGiaBan.Text.Trim(), out giaBan) || giaBan < 0)
            {
                throw new ArgumentException("Giá bán phải là số lớn hơn hoặc bằng 0.");
            }
            if (!int.TryParse(txtSoLuongTon.Text.Trim(), out soLuongTon) || soLuongTon < 0)
            {
                throw new ArgumentException("Số lượng tồn phải là số nguyên lớn hơn hoặc bằng 0.");
            }

            return new SanPham
            {
                MaSP = txtMaSP.Text.Trim(),
                TenSP = txtTenSP.Text.Trim(),
                MaDM = cboDanhMuc.SelectedValue != null ? cboDanhMuc.SelectedValue.ToString() : string.Empty,
                MaNCC = cboNhaCungCap.SelectedValue != null ? cboNhaCungCap.SelectedValue.ToString() : string.Empty,
                ChatLieu = txtChatLieu.Text.Trim(),
                KichThuoc = txtKichThuoc.Text.Trim(),
                MauSac = txtMauSac.Text.Trim(),
                GiaNhap = giaNhap,
                GiaBan = giaBan,
                SoLuongTon = soLuongTon,
                DonViTinh = txtDonViTinh.Text.Trim(),
                HinhAnh = txtHinhAnh.Text.Trim()
            };
        }

        private void ClearInputs()
        {
            txtMaSP.Text = string.Empty;
            txtTenSP.Text = string.Empty;
            txtChatLieu.Text = string.Empty;
            txtKichThuoc.Text = string.Empty;
            txtMauSac.Text = string.Empty;
            txtDonViTinh.Text = string.Empty;
            txtGiaNhap.Text = "0";
            txtGiaBan.Text = "0";
            txtSoLuongTon.Text = "0";
            txtHinhAnh.Text = string.Empty;
            SetPicture(string.Empty);
            txtMaSP.ReadOnly = false;
            txtMaSP.Focus();
        }

        private void SetPicture(string relativePath)
        {
            if (picHinhAnh.Image != null)
            {
                picHinhAnh.Image.Dispose();
                picHinhAnh.Image = null;
            }

            string fullPath = _sanPhamService.ResolveImagePath(relativePath);
            if (!string.IsNullOrEmpty(fullPath) && File.Exists(fullPath))
            {
                // Đọc qua FileStream để tránh khóa file ảnh trên đĩa
                using (FileStream fs = new FileStream(fullPath, FileMode.Open, FileAccess.Read))
                {
                    picHinhAnh.Image = Image.FromStream(fs);
                }
            }
        }

        private void btnChonAnh_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "Chọn hình ảnh sản phẩm";
                ofd.Filter = "Hình ảnh|*.jpg;*.jpeg;*.png;*.bmp;*.gif";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        string relativePath = _sanPhamService.CopyImageToProject(ofd.FileName, txtMaSP.Text);
                        txtHinhAnh.Text = relativePath;
                        SetPicture(relativePath);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Không thể nạp hình ảnh: " + ex.Message,
                            "Lỗi hình ảnh", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                _sanPhamService.Add(BuildSanPhamFromInputs());
                MessageBox.Show("Thêm sản phẩm thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDanhSach();
                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Không thể thêm", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            try
            {
                _sanPhamService.Update(BuildSanPhamFromInputs());
                MessageBox.Show("Cập nhật sản phẩm thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDanhSach();
                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Không thể cập nhật", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            string maSP = txtMaSP.Text.Trim();
            if (string.IsNullOrEmpty(maSP))
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                string.Format("Bạn có chắc muốn xóa sản phẩm '{0}'?", maSP),
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            try
            {
                _sanPhamService.Delete(maSP);
                MessageBox.Show("Xóa sản phẩm thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDanhSach();
                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Không thể xóa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtTimKiem.Text = string.Empty;
            if (cboLocDanhMuc.Items.Count > 0)
            {
                cboLocDanhMuc.SelectedIndex = 0;
            }
            ClearInputs();
            LoadDanhSach();
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            LoadDanhSach();
        }

        private void cboLocDanhMuc_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!_isLoadingFilter)
            {
                LoadDanhSach();
            }
        }

        private void dgvSanPham_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvSanPham.Rows.Count) return;

            DataGridViewRow row = dgvSanPham.Rows[e.RowIndex];
            txtMaSP.Text = Convert.ToString(row.Cells["MaSP"].Value);
            txtTenSP.Text = Convert.ToString(row.Cells["TenSP"].Value);
            cboDanhMuc.SelectedValue = Convert.ToString(row.Cells["MaDM"].Value);
            cboNhaCungCap.SelectedValue = Convert.ToString(row.Cells["MaNCC"].Value);
            txtChatLieu.Text = Convert.ToString(row.Cells["ChatLieu"].Value);
            txtKichThuoc.Text = Convert.ToString(row.Cells["KichThuoc"].Value);
            txtMauSac.Text = Convert.ToString(row.Cells["MauSac"].Value);
            txtGiaNhap.Text = Convert.ToString(row.Cells["GiaNhap"].Value);
            txtGiaBan.Text = Convert.ToString(row.Cells["GiaBan"].Value);
            txtSoLuongTon.Text = Convert.ToString(row.Cells["SoLuongTon"].Value);
            txtDonViTinh.Text = Convert.ToString(row.Cells["DonViTinh"].Value);

            string hinhAnh = Convert.ToString(row.Cells["HinhAnh"].Value);
            txtHinhAnh.Text = hinhAnh;
            SetPicture(hinhAnh);
            txtMaSP.ReadOnly = true;
        }
    }
}
