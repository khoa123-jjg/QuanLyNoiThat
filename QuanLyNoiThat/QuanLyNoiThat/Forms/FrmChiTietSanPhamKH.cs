using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using QuanLyNoiThat.Models;
using QuanLyNoiThat.Services;

namespace QuanLyNoiThat.Forms
{
    public partial class FrmChiTietSanPhamKH : Form
    {
        private readonly SanPham _sanPham;
        private readonly string _maTK;
        private readonly KhachHangService _khService = new KhachHangService();
        private readonly SanPhamService _spService = new SanPhamService();

        public FrmChiTietSanPhamKH(SanPham sanPham, string maTK)
        {
            InitializeComponent();
            _sanPham = sanPham;
            _maTK = maTK;
            HienThi();
        }

        private void HienThi()
        {
            if (_sanPham == null) return;

            lblTenSP.Text = _sanPham.TenSP;
            lblMaSP.Text = "Mã sản phẩm: " + _sanPham.MaSP + "  |  Đơn vị tính: " + _sanPham.DonViTinh;
            lblGiaBan.Text = _sanPham.GiaBan.ToString("N0") + " VNĐ";
            lblTonKho.Text = "Tồn kho hiện có: " + _sanPham.SoLuongTon;

            lblThongSo.Text = string.Format(
                "Chất liệu: {0}\r\nKích thước: {1}\r\nMàu sắc: {2}\r\nMã danh mục: {3}",
                string.IsNullOrWhiteSpace(_sanPham.ChatLieu) ? "-" : _sanPham.ChatLieu,
                string.IsNullOrWhiteSpace(_sanPham.KichThuoc) ? "-" : _sanPham.KichThuoc,
                string.IsNullOrWhiteSpace(_sanPham.MauSac) ? "-" : _sanPham.MauSac,
                _sanPham.MaDM);

            string fullPath = _spService.ResolveImagePath(_sanPham.HinhAnh);
            if (!string.IsNullOrEmpty(fullPath) && File.Exists(fullPath))
            {
                using (FileStream fs = new FileStream(fullPath, FileMode.Open, FileAccess.Read))
                {
                    picAnh.Image = Image.FromStream(fs);
                }
            }
        }

        private void btnThemVaoGio_Click(object sender, EventArgs e)
        {
            try
            {
                _khService.AddToCart(_maTK, _sanPham.MaSP, (int)nudSoLuong.Value);
                MessageBox.Show("Đã thêm sản phẩm vào giỏ hàng.", "Thành công",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Không thể thêm vào giỏ",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
