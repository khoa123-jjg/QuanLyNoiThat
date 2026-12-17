using System;
using System.Windows.Forms;
using QuanLyNoiThat.Models;

namespace QuanLyNoiThat.Forms
{
    public partial class FrmChiTietPhieuNhap : Form
    {
        public FrmChiTietPhieuNhap(PhieuNhap pn)
        {
            InitializeComponent();
            HienThi(pn);
        }

        private void HienThi(PhieuNhap pn)
        {
            if (pn == null) return;

            lblMaPN.Text = "Mã phiếu: " + pn.MaPN;
            lblNgayNhap.Text = "Ngày nhập: " + pn.NgayNhap.ToString("dd/MM/yyyy HH:mm");
            lblTrangThai.Text = "Trạng thái: " + pn.TrangThai;
            lblNCC.Text = "Nhà cung cấp: " + (string.IsNullOrWhiteSpace(pn.TenNCC) ? pn.MaNCC : pn.TenNCC);
            lblKho.Text = "Kho: " + (string.IsNullOrWhiteSpace(pn.TenKho) ? pn.MaKho : pn.TenKho);
            lblNguoiLap.Text = "Người lập: " + (string.IsNullOrWhiteSpace(pn.TenNguoiLap) ? pn.MaTK : pn.TenNguoiLap);
            lblTongTien.Text = "Tổng tiền: " + pn.TongTien.ToString("N0") + " VNĐ";

            dgvChiTiet.DataSource = null;
            dgvChiTiet.DataSource = pn.ChiTiet;

            if (dgvChiTiet.Columns.Count > 0)
            {
                dgvChiTiet.Columns["MaSP"].HeaderText = "Mã SP";
                dgvChiTiet.Columns["TenSP"].HeaderText = "Tên sản phẩm";
                dgvChiTiet.Columns["SoLuong"].HeaderText = "Số lượng";
                dgvChiTiet.Columns["DonGiaNhap"].HeaderText = "Đơn giá nhập (VNĐ)";
                dgvChiTiet.Columns["DonGiaNhap"].DefaultCellStyle.Format = "N0";
                dgvChiTiet.Columns["ThanhTien"].HeaderText = "Thành tiền (VNĐ)";
                dgvChiTiet.Columns["ThanhTien"].DefaultCellStyle.Format = "N0";
            }
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
