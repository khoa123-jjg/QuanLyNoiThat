using System;
using System.Windows.Forms;
using QuanLyNoiThat.Models;

namespace QuanLyNoiThat.Forms
{
    public partial class FrmChiTietPhieuXuat : Form
    {
        public FrmChiTietPhieuXuat(PhieuXuat px)
        {
            InitializeComponent();
            HienThi(px);
        }

        private void HienThi(PhieuXuat px)
        {
            if (px == null) return;

            lblMaPX.Text = "Mã phiếu xuất: " + px.MaPX;
            lblNgayXuat.Text = "Ngày xuất: " + px.NgayXuat.ToString("dd/MM/yyyy HH:mm");
            lblTrangThai.Text = "Trạng thái: " + px.TrangThai;
            lblMaDH.Text = "Mã đơn hàng: " + px.MaDH;
            lblKho.Text = "Kho xuất: " + (string.IsNullOrWhiteSpace(px.TenKho) ? px.MaKho : px.TenKho);
            lblNguoiLap.Text = "Nhân viên lập: " + (string.IsNullOrWhiteSpace(px.TenNguoiLap) ? px.MaTK : px.TenNguoiLap);

            dgvChiTiet.DataSource = null;
            dgvChiTiet.DataSource = px.ChiTiet;

            if (dgvChiTiet.Columns.Count > 0)
            {
                dgvChiTiet.Columns["MaSP"].HeaderText = "Mã SP";
                dgvChiTiet.Columns["TenSP"].HeaderText = "Tên sản phẩm";
                dgvChiTiet.Columns["SoLuong"].HeaderText = "Số lượng xuất";
            }
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
