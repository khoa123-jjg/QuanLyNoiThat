using System;
using System.Collections.Generic;
using System.Windows.Forms;
using QuanLyNoiThat.Models;
using QuanLyNoiThat.Services;

namespace QuanLyNoiThat.Forms
{
    /// <summary>
    /// Form xem thông tin chi tiết đơn hàng và lịch sử trạng thái từ SQL Server (không làm thay đổi tồn kho).
    /// </summary>
    public partial class FrmChiTietDonHang : Form
    {
        private readonly DonHangService _donHangService = new DonHangService();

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

            try
            {
                List<LichSuTrangThaiDonHang> lichSu = _donHangService.GetStatusHistory(dh.MaDH);
                dgvLichSu.DataSource = null;
                dgvLichSu.DataSource = lichSu;

                if (dgvLichSu.Columns.Count > 0)
                {
                    dgvLichSu.Columns["TrangThaiCu"].HeaderText = "Trạng thái cũ";
                    dgvLichSu.Columns["TrangThaiMoi"].HeaderText = "Trạng thái mới";
                    dgvLichSu.Columns["TenNguoiThucHien"].HeaderText = "Người thực hiện";
                    dgvLichSu.Columns["ThoiGian"].HeaderText = "Thời gian";
                    dgvLichSu.Columns["ThoiGian"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm:ss";
                    dgvLichSu.Columns["GhiChu"].HeaderText = "Ghi chú";

                    string[] hidden = { "MaLichSu", "MaDH", "MaTKThucHien" };
                    foreach (string col in hidden)
                    {
                        if (dgvLichSu.Columns[col] != null)
                        {
                            dgvLichSu.Columns[col].Visible = false;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể tải lịch sử trạng thái: " + ex.Message,
                    "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
