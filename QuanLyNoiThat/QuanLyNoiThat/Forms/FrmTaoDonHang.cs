using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using QuanLyNoiThat.Models;
using QuanLyNoiThat.Services;

namespace QuanLyNoiThat.Forms
{
    /// <summary>
    /// Form tạo đơn hàng mới với tính toán thành tiền/tổng tiền và kiểm tra tồn kho thực tế từ XML.
    /// </summary>
    public partial class FrmTaoDonHang : Form
    {
        private readonly DonHangService _donHangService = new DonHangService();
        private readonly SanPhamService _sanPhamService = new SanPhamService();
        private readonly string _maTKNhanVien;
        private readonly List<ChiTietDonHang> _chiTietTam = new List<ChiTietDonHang>();
        private List<SanPham> _sanPhams = new List<SanPham>();

        public FrmTaoDonHang(string maTKNhanVien = "")
        {
            InitializeComponent();
            _maTKNhanVien = maTKNhanVien;
        }

        private void FrmTaoDonHang_Load(object sender, EventArgs e)
        {
            txtMaDH.Text = _donHangService.GenerateNewMaDH();
            txtNgayDat.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm");

            _sanPhams = _sanPhamService.GetAll();
            cboSanPham.DataSource = _sanPhams;
            cboSanPham.DisplayMember = "TenSP";
            cboSanPham.ValueMember = "MaSP";

            CapNhatThongTinSanPhamDangChon();
            RefreshGrid();
        }

        private SanPham GetSelectedSanPham()
        {
            return cboSanPham.SelectedItem as SanPham;
        }

        private void CapNhatThongTinSanPhamDangChon()
        {
            SanPham sp = GetSelectedSanPham();
            if (sp == null)
            {
                lblMaSPVal.Text = "Mã SP: -";
                lblDonGiaVal.Text = "Đơn giá: 0 VNĐ";
                lblTonKhoVal.Text = "Tồn kho: 0";
                lblThanhTienVal.Text = "Thành tiền: 0 VNĐ";
                return;
            }

            lblMaSPVal.Text = "Mã SP: " + sp.MaSP;
            lblDonGiaVal.Text = "Đơn giá: " + sp.GiaBan.ToString("N0") + " VNĐ";
            lblTonKhoVal.Text = "Tồn kho: " + sp.SoLuongTon;

            int soLuong = (int)nudSoLuong.Value;
            decimal thanhTien = soLuong * sp.GiaBan;
            lblThanhTienVal.Text = "Thành tiền: " + thanhTien.ToString("N0") + " VNĐ";
        }

        private void cboSanPham_SelectedIndexChanged(object sender, EventArgs e)
        {
            CapNhatThongTinSanPhamDangChon();
        }

        private void nudSoLuong_ValueChanged(object sender, EventArgs e)
        {
            CapNhatThongTinSanPhamDangChon();
        }

        private void btnThemSP_Click(object sender, EventArgs e)
        {
            SanPham sp = GetSelectedSanPham();
            if (sp == null)
            {
                MessageBox.Show("Vui lòng chọn sản phẩm.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int soLuong = (int)nudSoLuong.Value;
            if (soLuong <= 0)
            {
                MessageBox.Show("Số lượng mua phải lớn hơn 0.", "Dữ liệu không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ChiTietDonHang existing = _chiTietTam.FirstOrDefault(x =>
                string.Equals(x.MaSP, sp.MaSP, StringComparison.OrdinalIgnoreCase));

            int tongSoLuongDuKien = soLuong + (existing != null ? existing.SoLuong : 0);
            if (tongSoLuongDuKien > sp.SoLuongTon)
            {
                MessageBox.Show(
                    string.Format("Số lượng đặt vượt quá tồn kho! Sản phẩm '{0}' hiện chỉ còn {1}.", sp.TenSP, sp.SoLuongTon),
                    "Không đủ tồn kho",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (existing != null)
            {
                // Cộng dồn số lượng thay vì thêm dòng trùng
                existing.SoLuong = tongSoLuongDuKien;
                existing.ThanhTien = existing.SoLuong * existing.DonGiaBan;
            }
            else
            {
                _chiTietTam.Add(new ChiTietDonHang
                {
                    MaSP = sp.MaSP,
                    TenSP = sp.TenSP,
                    SoLuong = soLuong,
                    DonGiaBan = sp.GiaBan,
                    ThanhTien = soLuong * sp.GiaBan
                });
            }

            RefreshGrid();
        }

        private void btnXoaSP_Click(object sender, EventArgs e)
        {
            if (dgvChiTiet.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn dòng sản phẩm cần xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string maSP = Convert.ToString(dgvChiTiet.CurrentRow.Cells["MaSP"].Value);
            ChiTietDonHang target = _chiTietTam.FirstOrDefault(x =>
                string.Equals(x.MaSP, maSP, StringComparison.OrdinalIgnoreCase));

            if (target != null)
            {
                _chiTietTam.Remove(target);
                RefreshGrid();
            }
        }

        private void RefreshGrid()
        {
            dgvChiTiet.DataSource = null;
            dgvChiTiet.DataSource = _chiTietTam.ToList();

            if (dgvChiTiet.Columns.Count > 0)
            {
                dgvChiTiet.Columns["MaSP"].HeaderText = "Mã SP";
                dgvChiTiet.Columns["TenSP"].HeaderText = "Tên sản phẩm";
                dgvChiTiet.Columns["SoLuong"].HeaderText = "Số lượng";
                dgvChiTiet.Columns["DonGiaBan"].HeaderText = "Đơn giá (VNĐ)";
                dgvChiTiet.Columns["DonGiaBan"].DefaultCellStyle.Format = "N0";
                dgvChiTiet.Columns["ThanhTien"].HeaderText = "Thành tiền (VNĐ)";
                dgvChiTiet.Columns["ThanhTien"].DefaultCellStyle.Format = "N0";
            }

            decimal tongTien = _chiTietTam.Sum(x => x.ThanhTien);
            lblTongTien.Text = "Tổng tiền đơn hàng: " + tongTien.ToString("N0") + " VNĐ";
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                DonHang donHang = new DonHang
                {
                    MaDH = txtMaDH.Text.Trim(),
                    NgayDat = DateTime.Now,
                    TenKhachHang = txtTenKH.Text.Trim(),
                    SoDienThoai = txtSDT.Text.Trim(),
                    DiaChiGiao = txtDiaChi.Text.Trim(),
                    GhiChu = txtGhiChu.Text.Trim(),
                    MaTK = _maTKNhanVien,
                    ChiTiet = _chiTietTam.ToList()
                };

                _donHangService.TaoDonHang(donHang);
                MessageBox.Show("Lưu đơn hàng thành công (Trạng thái: CHO_XAC_NHAN).",
                    "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Không thể lưu đơn hàng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
