using System;
using System.Collections.Generic;
using System.Windows.Forms;
using QuanLyNoiThat.Models;

namespace QuanLyNoiThat.Forms
{
    /// <summary>
    /// Form chỉ xem thông tin chi tiết đơn hàng (không làm thay đổi tồn kho).
    /// </summary>
    public partial class FrmChiTietDonHang : Form
    {
        public FrmChiTietDonHang(DonHang donHang, List<ChiTietDonHang> chiTietList = null)
        {
            InitializeComponent();
            HienThi(donHang, chiTietList);
        }

        private void HienThi(DonHang dh, List<ChiTietDonHang> chiTietList)
        {
            if (dh == null) return;

            lblMaDH.Text = "Mã đơn: " + dh.MaDH;
            lblNgayDat.Text = "Ngày lập: " + dh.NgayDat.ToString("dd/MM/yyyy HH:mm");
            lblTrangThai.Text = "Trạng thái: " + dh.TrangThai;
            lblKhachHang.Text = "Khách hàng: " + dh.TenKhachHang;
            lblSDT.Text = "SĐT: " + dh.SoDienThoai;
            lblDiaChi.Text = "Địa chỉ: " + dh.DiaChiGiao;
            lblGhiChu.Text = "Ghi chú: " + (string.IsNullOrWhiteSpace(dh.GhiChu) ? "(Không có)" : dh.GhiChu);
            lblTongTien.Text = "Tổng tiền: " + dh.TongTien.ToString("N0") + " VNĐ";

            dgvChiTiet.DataSource = null;
            dgvChiTiet.DataSource = chiTietList ?? dh.ChiTiet;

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
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
