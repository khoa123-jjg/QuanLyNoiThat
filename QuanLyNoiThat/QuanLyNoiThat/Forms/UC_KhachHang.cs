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
    /// Giao diện dành riêng cho vai trò Khách hàng:
    /// Trang chủ, Xem/Tìm sản phẩm, Giỏ hàng theo tài khoản, Đặt hàng, Đơn hàng cá nhân.
    /// </summary>
    public partial class UC_KhachHang : UserControl
    {
        private readonly TaiKhoan _taiKhoan;
        private readonly KhachHangService _khService = new KhachHangService();
        private readonly SanPhamService _spService = new SanPhamService();
        private bool _isLoadingFilter = false;
        private long _selectedMaDiaChi = 0;

        public UC_KhachHang(TaiKhoan taiKhoan)
        {
            InitializeComponent();
            _taiKhoan = taiKhoan;
        }

        private void UC_KhachHang_Load(object sender, EventArgs e)
        {
            if (_taiKhoan != null)
            {
                lblChaoMung.Text = "Xin chào, " + _taiKhoan.HoTen + "!";
            }

            LoadFilters();
            RefreshAll();
        }

        private void LoadFilters()
        {
            _isLoadingFilter = true;
            try
            {
                List<DanhMuc> dms = new List<DanhMuc>
                {
                    new DanhMuc { MaDM = "ALL", TenDM = "-- Tất cả danh mục --" }
                };
                dms.AddRange(_khService.GetDanhMucs());
                cboLocDanhMuc.DataSource = dms;
                cboLocDanhMuc.DisplayMember = "TenDM";
                cboLocDanhMuc.ValueMember = "MaDM";

                cboLocGia.Items.Clear();
                cboLocGia.Items.Add(new KeyValuePair<string, string>("ALL", "-- Tất cả mức giá --"));
                cboLocGia.Items.Add(new KeyValuePair<string, string>("DUOI_3TR", "Dưới 3 triệu"));
                cboLocGia.Items.Add(new KeyValuePair<string, string>("3TR_10TR", "Từ 3 - 10 triệu"));
                cboLocGia.Items.Add(new KeyValuePair<string, string>("TREN_10TR", "Trên 10 triệu"));
                cboLocGia.DisplayMember = "Value";
                cboLocGia.ValueMember = "Key";
                cboLocGia.SelectedIndex = 0;
            }
            finally
            {
                _isLoadingFilter = false;
            }
        }

        private void RefreshAll()
        {
            LoadSanPham();
            LoadGioHang();
            LoadDonHangCuaToi();
            LoadDiaChi();
            RefreshHomeStats();
        }

        private void RefreshHomeStats()
        {
            try
            {
                int spCount = _khService.GetSanPhamDangBan().Count;
                int cartCount = _khService.GetCart(_taiKhoan.MaTK).Count;
                int orderCount = _khService.GetMyOrders(_taiKhoan.MaTK).Count;

                lblHomeSpCount.Text = "Sản phẩm đang bán: " + spCount;
                lblHomeCartCount.Text = "Trong giỏ hàng: " + cartCount + " mặt hàng";
                lblHomeOrderCount.Text = "Đơn hàng của tôi: " + orderCount;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải thông tin trang chủ: " + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #region TAB SẢN PHẨM

        private void LoadSanPham()
        {
            try
            {
                string maDM = cboLocDanhMuc.SelectedValue != null ? cboLocDanhMuc.SelectedValue.ToString() : "ALL";
                string khoangGia = cboLocGia.SelectedItem is KeyValuePair<string, string>
                    ? ((KeyValuePair<string, string>)cboLocGia.SelectedItem).Key
                    : "ALL";

                List<SanPham> list = _khService.GetSanPhamDangBan(txtTimSP.Text, maDM, khoangGia);
                dgvSanPham.DataSource = null;
                dgvSanPham.DataSource = list;

                if (dgvSanPham.Columns.Count > 0)
                {
                    dgvSanPham.Columns["MaSP"].HeaderText = "Mã SP";
                    dgvSanPham.Columns["TenSP"].HeaderText = "Tên sản phẩm";
                    dgvSanPham.Columns["ChatLieu"].HeaderText = "Chất liệu";
                    dgvSanPham.Columns["KichThuoc"].HeaderText = "Kích thước";
                    dgvSanPham.Columns["MauSac"].HeaderText = "Màu sắc";
                    dgvSanPham.Columns["GiaBan"].HeaderText = "Giá bán (VNĐ)";
                    dgvSanPham.Columns["GiaBan"].DefaultCellStyle.Format = "N0";
                    dgvSanPham.Columns["SoLuongTon"].HeaderText = "Còn lại";
                    dgvSanPham.Columns["DonViTinh"].HeaderText = "ĐVT";

                    string[] hidden = { "MaDM", "MaNCC", "GiaNhap", "HinhAnh" };
                    foreach (string col in hidden)
                    {
                        if (dgvSanPham.Columns[col] != null)
                        {
                            dgvSanPham.Columns[col].Visible = false;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách sản phẩm: " + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private SanPham GetSelectedSanPham()
        {
            if (dgvSanPham.CurrentRow == null) return null;
            return dgvSanPham.CurrentRow.DataBoundItem as SanPham;
        }

        private void dgvSanPham_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            SanPham sp = GetSelectedSanPham();
            if (sp == null) return;

            lblSpChon.Text = string.Format("{0}\nGiá: {1:N0} VNĐ", sp.TenSP, sp.GiaBan);
            if (picSanPham.Image != null)
            {
                picSanPham.Image.Dispose();
                picSanPham.Image = null;
            }

            string fullPath = _spService.ResolveImagePath(sp.HinhAnh);
            if (!string.IsNullOrEmpty(fullPath) && File.Exists(fullPath))
            {
                using (FileStream fs = new FileStream(fullPath, FileMode.Open, FileAccess.Read))
                {
                    picSanPham.Image = Image.FromStream(fs);
                }
            }
        }

        private void btnTimSP_Click(object sender, EventArgs e)
        {
            LoadSanPham();
        }

        private void FilterChanged(object sender, EventArgs e)
        {
            if (!_isLoadingFilter)
            {
                LoadSanPham();
            }
        }

        private void btnThemVaoGio_Click(object sender, EventArgs e)
        {
            SanPham sp = GetSelectedSanPham();
            if (sp == null)
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần mua.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                _khService.AddToCart(_taiKhoan.MaTK, sp.MaSP, (int)nudSoLuongMua.Value);
                LoadGioHang();
                RefreshHomeStats();
                MessageBox.Show("Đã thêm sản phẩm vào giỏ hàng.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Không thể thêm vào giỏ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnXemChiTietSP_Click(object sender, EventArgs e)
        {
            SanPham sp = GetSelectedSanPham();
            if (sp == null)
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần xem chi tiết.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (FrmChiTietSanPhamKH frm = new FrmChiTietSanPhamKH(sp, _taiKhoan.MaTK))
            {
                if (frm.ShowDialog(this) == DialogResult.OK)
                {
                    LoadGioHang();
                    RefreshHomeStats();
                }
            }
        }

        #endregion

        #region TAB GIỎ HÀNG

        private void LoadGioHang()
        {
            List<ChiTietGioHang> cart = _khService.GetCart(_taiKhoan.MaTK);
            dgvGioHang.DataSource = null;
            dgvGioHang.DataSource = cart;

            if (dgvGioHang.Columns.Count > 0)
            {
                dgvGioHang.Columns["MaSP"].HeaderText = "Mã SP";
                dgvGioHang.Columns["TenSP"].HeaderText = "Tên sản phẩm";
                dgvGioHang.Columns["DonGia"].HeaderText = "Đơn giá (VNĐ)";
                dgvGioHang.Columns["DonGia"].DefaultCellStyle.Format = "N0";
                dgvGioHang.Columns["SoLuong"].HeaderText = "Số lượng";
                dgvGioHang.Columns["ThanhTien"].HeaderText = "Thành tiền (VNĐ)";
                dgvGioHang.Columns["ThanhTien"].DefaultCellStyle.Format = "N0";
                dgvGioHang.Columns["TonKhoHienTai"].HeaderText = "Tồn kho";

                string[] hidden = { "MaChiTietGioHang", "MaGioHang" };
                foreach (string col in hidden)
                {
                    if (dgvGioHang.Columns[col] != null)
                        dgvGioHang.Columns[col].Visible = false;
                }
            }

            lblTongTienGio.Text = "Tổng tiền: " + _khService.GetCartTotal(_taiKhoan.MaTK).ToString("N0") + " VNĐ";
        }

        private ChiTietGioHang GetSelectedCartItem()
        {
            if (dgvGioHang.CurrentRow == null) return null;
            return dgvGioHang.CurrentRow.DataBoundItem as ChiTietGioHang;
        }

        private void dgvGioHang_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            ChiTietGioHang item = GetSelectedCartItem();
            if (item != null && item.SoLuong >= 1)
            {
                nudSoLuongGio.Value = Math.Min(nudSoLuongGio.Maximum, item.SoLuong);
            }
        }

        private void btnCapNhatSL_Click(object sender, EventArgs e)
        {
            ChiTietGioHang item = GetSelectedCartItem();
            if (item == null)
            {
                MessageBox.Show("Vui lòng chọn sản phẩm trong giỏ hàng.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                _khService.UpdateCartQuantity(_taiKhoan.MaTK, item.MaSP, (int)nudSoLuongGio.Value);
                LoadGioHang();
                RefreshHomeStats();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Không thể cập nhật số lượng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnXoaKhoiGio_Click(object sender, EventArgs e)
        {
            ChiTietGioHang item = GetSelectedCartItem();
            if (item == null)
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần xóa khỏi giỏ.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _khService.RemoveFromCart(_taiKhoan.MaTK, item.MaSP);
            LoadGioHang();
            RefreshHomeStats();
        }

        private void btnXoaTatCaGio_Click(object sender, EventArgs e)
        {
            _khService.ClearCart(_taiKhoan.MaTK);
            LoadGioHang();
            RefreshHomeStats();
        }

        private void btnDatHang_Click(object sender, EventArgs e)
        {
            if (_khService.GetCart(_taiKhoan.MaTK).Count == 0)
            {
                MessageBox.Show("Giỏ hàng đang trống.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (FrmDatHangKH frm = new FrmDatHangKH(_taiKhoan))
            {
                if (frm.ShowDialog(this) == DialogResult.OK)
                {
                    RefreshAll();
                    tabKhachHang.SelectedTab = tabDonHang;
                }
            }
        }

        #endregion

        #region TAB ĐƠN HÀNG CỦA TÔI

        private void LoadDonHangCuaToi()
        {
            try
            {
                List<DonHang> list = _khService.GetMyOrders(_taiKhoan.MaTK);
                dgvDonHangCuaToi.DataSource = null;
                dgvDonHangCuaToi.DataSource = list;

                if (dgvDonHangCuaToi.Columns.Count > 0)
                {
                    dgvDonHangCuaToi.Columns["MaDH"].HeaderText = "Mã đơn";
                    dgvDonHangCuaToi.Columns["NgayDat"].HeaderText = "Ngày đặt";
                    dgvDonHangCuaToi.Columns["NgayDat"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
                    dgvDonHangCuaToi.Columns["TenKhachHang"].HeaderText = "Người nhận";
                    dgvDonHangCuaToi.Columns["SoDienThoai"].HeaderText = "SĐT";
                    dgvDonHangCuaToi.Columns["TongTien"].HeaderText = "Tổng tiền (VNĐ)";
                    dgvDonHangCuaToi.Columns["TongTien"].DefaultCellStyle.Format = "N0";
                    dgvDonHangCuaToi.Columns["TrangThai"].HeaderText = "Trạng thái";

                    string[] hidden = { "DiaChiGiao", "MaTK", "GhiChu" };
                    foreach (string col in hidden)
                    {
                        if (dgvDonHangCuaToi.Columns[col] != null)
                        {
                            dgvDonHangCuaToi.Columns[col].Visible = false;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải đơn hàng cá nhân: " + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string GetSelectedOrderMaDH()
        {
            if (dgvDonHangCuaToi.CurrentRow == null) return string.Empty;
            return Convert.ToString(dgvDonHangCuaToi.CurrentRow.Cells["MaDH"].Value);
        }

        private void btnXemChiTietDH_Click(object sender, EventArgs e)
        {
            string maDH = GetSelectedOrderMaDH();
            if (string.IsNullOrEmpty(maDH))
            {
                MessageBox.Show("Vui lòng chọn đơn hàng cần xem.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                DonHang dh = _khService.GetMyOrderDetail(maDH, _taiKhoan.MaTK);
                using (FrmChiTietDonHang frm = new FrmChiTietDonHang(dh))
                {
                    frm.ShowDialog(this);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Không thể xem chi tiết", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnHuyDon_Click(object sender, EventArgs e)
        {
            string maDH = GetSelectedOrderMaDH();
            if (string.IsNullOrEmpty(maDH))
            {
                MessageBox.Show("Vui lòng chọn đơn hàng cần hủy.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                string.Format("Bạn có chắc chắn muốn hủy đơn hàng '{0}'?", maDH),
                "Xác nhận hủy đơn",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            try
            {
                _khService.CancelMyOrder(maDH, _taiKhoan.MaTK);
                MessageBox.Show("Đã hủy đơn hàng thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDonHangCuaToi();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Không thể hủy đơn", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnDaNhanHang_Click(object sender, EventArgs e)
        {
            string maDH = GetSelectedOrderMaDH();
            if (string.IsNullOrEmpty(maDH))
            {
                MessageBox.Show("Vui lòng chọn đơn hàng cần xác nhận đã nhận.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                _khService.ConfirmReceived(maDH, _taiKhoan.MaTK);
                MessageBox.Show("Cảm ơn bạn! Đơn hàng đã chuyển sang trạng thái Hoàn thành.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDonHangCuaToi();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Không thể xác nhận", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnLamMoiDH_Click(object sender, EventArgs e)
        {
            LoadDonHangCuaToi();
            RefreshHomeStats();
        }

        #endregion

        #region ĐIỀU HƯỚNG NHANH TRANG CHỦ

        private void btnGoMuaSam_Click(object sender, EventArgs e)
        {
            tabKhachHang.SelectedTab = tabSanPham;
        }

        private void btnGoGioHang_Click(object sender, EventArgs e)
        {
            tabKhachHang.SelectedTab = tabGioHang;
        }

        private void btnGoDonHang_Click(object sender, EventArgs e)
        {
            tabKhachHang.SelectedTab = tabDonHang;
        }

        #endregion

        #region TAB ĐỊA CHỈ NHẬN HÀNG

        private void LoadDiaChi()
        {
            try
            {
                List<DiaChi> list = _khService.GetAddresses(_taiKhoan.MaTK);
                dgvDiaChi.DataSource = null;
                dgvDiaChi.DataSource = list;

                if (dgvDiaChi.Columns.Count > 0)
                {
                    dgvDiaChi.Columns["MaDiaChi"].HeaderText = "Mã ĐC";
                    dgvDiaChi.Columns["TenNguoiNhan"].HeaderText = "Người nhận";
                    dgvDiaChi.Columns["SoDienThoai"].HeaderText = "Số điện thoại";
                    dgvDiaChi.Columns["DiaChiChiTiet"].HeaderText = "Địa chỉ chi tiết";
                    dgvDiaChi.Columns["LaMacDinh"].HeaderText = "Mặc định";

                    string[] hidden = { "MaTK", "HienThi" };
                    foreach (string col in hidden)
                    {
                        if (dgvDiaChi.Columns[col] != null)
                            dgvDiaChi.Columns[col].Visible = false;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải địa chỉ: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearDiaChiInputs()
        {
            _selectedMaDiaChi = 0;
            txtDcTenNN.Text = string.Empty;
            txtDcSDT.Text = string.Empty;
            txtDcChiTiet.Text = string.Empty;
            chkDcMacDinh.Checked = false;
        }

        private void dgvDiaChi_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvDiaChi.Rows.Count) return;
            DiaChi dc = dgvDiaChi.Rows[e.RowIndex].DataBoundItem as DiaChi;
            if (dc == null) return;

            _selectedMaDiaChi = dc.MaDiaChi;
            txtDcTenNN.Text = dc.TenNguoiNhan;
            txtDcSDT.Text = dc.SoDienThoai;
            txtDcChiTiet.Text = dc.DiaChiChiTiet;
            chkDcMacDinh.Checked = dc.LaMacDinh;
        }

        private void btnThemDC_Click(object sender, EventArgs e)
        {
            try
            {
                DiaChi dc = new DiaChi
                {
                    TenNguoiNhan = txtDcTenNN.Text,
                    SoDienThoai = txtDcSDT.Text,
                    DiaChiChiTiet = txtDcChiTiet.Text,
                    LaMacDinh = chkDcMacDinh.Checked
                };
                _khService.AddAddress(_taiKhoan.MaTK, dc);
                MessageBox.Show("Thêm địa chỉ thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDiaChi();
                ClearDiaChiInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Không thể thêm địa chỉ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnSuaDC_Click(object sender, EventArgs e)
        {
            try
            {
                DiaChi dc = new DiaChi
                {
                    MaDiaChi = _selectedMaDiaChi,
                    TenNguoiNhan = txtDcTenNN.Text,
                    SoDienThoai = txtDcSDT.Text,
                    DiaChiChiTiet = txtDcChiTiet.Text,
                    LaMacDinh = chkDcMacDinh.Checked
                };
                _khService.UpdateAddress(_taiKhoan.MaTK, dc);
                MessageBox.Show("Cập nhật địa chỉ thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDiaChi();
                ClearDiaChiInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Không thể cập nhật địa chỉ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnXoaDC_Click(object sender, EventArgs e)
        {
            if (_selectedMaDiaChi <= 0)
            {
                MessageBox.Show("Vui lòng chọn địa chỉ cần xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                _khService.DeleteAddress(_taiKhoan.MaTK, _selectedMaDiaChi);
                MessageBox.Show("Đã xóa địa chỉ thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDiaChi();
                ClearDiaChiInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Không thể xóa địa chỉ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnMacDinhDC_Click(object sender, EventArgs e)
        {
            if (_selectedMaDiaChi <= 0)
            {
                MessageBox.Show("Vui lòng chọn địa chỉ cần đặt mặc định.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                _khService.SetDefaultAddress(_taiKhoan.MaTK, _selectedMaDiaChi);
                MessageBox.Show("Đã thiết lập địa chỉ mặc định.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDiaChi();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnLamMoiDC_Click(object sender, EventArgs e)
        {
            ClearDiaChiInputs();
            LoadDiaChi();
        }

        #endregion
    }
}
