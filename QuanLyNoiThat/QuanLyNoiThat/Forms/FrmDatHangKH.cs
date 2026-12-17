using System;
using System.Collections.Generic;
using System.Windows.Forms;
using QuanLyNoiThat.Models;
using QuanLyNoiThat.Services;

namespace QuanLyNoiThat.Forms
{
    public partial class FrmDatHangKH : Form
    {
        private readonly TaiKhoan _taiKhoan;
        private readonly KhachHangService _khService = new KhachHangService();

        public string MaDHDaTao { get; private set; }

        public FrmDatHangKH(TaiKhoan taiKhoan)
        {
            InitializeComponent();
            _taiKhoan = taiKhoan;
        }

        private void FrmDatHangKH_Load(object sender, EventArgs e)
        {
            if (_taiKhoan != null)
            {
                txtTenNguoiNhan.Text = _taiKhoan.HoTen;
            }

            cboPhuongThuc.Items.Clear();
            cboPhuongThuc.Items.Add("Tiền mặt khi nhận hàng (COD)");
            cboPhuongThuc.Items.Add("Chuyển khoản ngân hàng");
            cboPhuongThuc.SelectedIndex = 0;

            List<CartItem> cart = _khService.GetCart(_taiKhoan.MaTK);
            dgvGioHang.DataSource = null;
            dgvGioHang.DataSource = cart;

            if (dgvGioHang.Columns.Count > 0)
            {
                dgvGioHang.Columns["MaSP"].HeaderText = "Mã SP";
                dgvGioHang.Columns["TenSP"].HeaderText = "Tên sản phẩm";
                dgvGioHang.Columns["DonGia"].HeaderText = "Đơn giá";
                dgvGioHang.Columns["DonGia"].DefaultCellStyle.Format = "N0";
                dgvGioHang.Columns["SoLuong"].HeaderText = "Số lượng";
                dgvGioHang.Columns["ThanhTien"].HeaderText = "Thành tiền";
                dgvGioHang.Columns["ThanhTien"].DefaultCellStyle.Format = "N0";
                dgvGioHang.Columns["TonKhoHienTai"].Visible = false;
            }

            lblTongTien.Text = "Tổng thanh toán: " + _khService.GetCartTotal(_taiKhoan.MaTK).ToString("N0") + " VNĐ";
        }

        private void btnXacNhan_Click(object sender, EventArgs e)
        {
            try
            {
                string phuongThuc = cboPhuongThuc.SelectedItem != null ? cboPhuongThuc.SelectedItem.ToString() : "";
                MaDHDaTao = _khService.DatHang(
                    _taiKhoan.MaTK,
                    txtTenNguoiNhan.Text,
                    txtSDT.Text,
                    txtDiaChi.Text,
                    phuongThuc,
                    txtGhiChu.Text);

                MessageBox.Show(
                    string.Format("Đặt hàng thành công! Mã đơn hàng của bạn là {0} (Trạng thái: ChoXacNhan).", MaDHDaTao),
                    "Đặt hàng thành công",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Không thể đặt hàng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
