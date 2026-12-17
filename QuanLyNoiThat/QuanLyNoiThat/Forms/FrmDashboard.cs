using System;
using System.Windows.Forms;
using QuanLyNoiThat.Services;

namespace QuanLyNoiThat.Forms
{
    /// <summary>
    /// Màn hình Tổng quan hiển thị các chỉ số thống kê trực tiếp từ SQL Server.
    /// </summary>
    public partial class FrmDashboard : Form
    {
        private readonly DashboardService _dashboardService = new DashboardService();

        public FrmDashboard()
        {
            InitializeComponent();
        }

        private void FrmDashboard_Load(object sender, EventArgs e)
        {
            LoadThongKe();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadThongKe();
        }

        public void LoadThongKe()
        {
            try
            {
                DashboardSummary summary = _dashboardService.GetSummary();

                lblValSanPham.Text = summary.TongSanPham.ToString("N0");
                lblSubSanPham.Text = string.Format("Danh mục: {0} | NCC: {1} | Tài khoản: {2}",
                    summary.TongDanhMuc, summary.TongNhaCungCap, summary.TongTaiKhoan);

                lblValTonKho.Text = summary.TongSoLuongTon.ToString("N0");
                lblSubTonKho.Text = string.Format("Giá trị tồn: {0:N0} VNĐ", summary.GiaTriHangTonKho);

                lblValDoanhThu.Text = summary.TongDoanhThu.ToString("N0") + " VNĐ";
                lblSubDoanhThu.Text = string.Format("Từ {0} đơn hoàn thành (không tính hủy/từ chối)", summary.DonHoanThanh);

                lblValNhapKho.Text = summary.TongGiaTriNhapKho.ToString("N0") + " VNĐ";

                lblOrderStats.Text = string.Format(
                    "Đơn hàng — Tổng: {0}  |  Chờ xác nhận: {1}  |  Đang chuẩn bị: {2}  |  Đã xuất kho: {3}  |  Hoàn thành: {4}  |  Đã hủy: {5}",
                    summary.TongDonHang,
                    summary.DonChoXacNhan,
                    summary.DonDangChuanBi,
                    summary.DonDaXuatKho,
                    summary.DonHoanThanh,
                    summary.DonDaHuy);

                dgvSapHet.DataSource = null;
                dgvSapHet.DataSource = summary.SanPhamSapHet;
                FormatGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể tải dữ liệu tổng quan từ SQL Server: " + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormatGrid()
        {
            if (dgvSapHet.Columns.Count == 0) return;

            dgvSapHet.Columns["MaSP"].HeaderText = "Mã SP";
            dgvSapHet.Columns["TenSP"].HeaderText = "Tên sản phẩm";
            dgvSapHet.Columns["ChatLieu"].HeaderText = "Chất liệu";
            dgvSapHet.Columns["GiaBan"].HeaderText = "Giá bán (VNĐ)";
            dgvSapHet.Columns["GiaBan"].DefaultCellStyle.Format = "N0";
            dgvSapHet.Columns["SoLuongTon"].HeaderText = "Tồn kho";
            dgvSapHet.Columns["DonViTinh"].HeaderText = "ĐVT";

            string[] hiddenCols = { "MaDM", "MaNCC", "KichThuoc", "MauSac", "GiaNhap", "HinhAnh" };
            foreach (string col in hiddenCols)
            {
                if (dgvSapHet.Columns[col] != null)
                {
                    dgvSapHet.Columns[col].Visible = false;
                }
            }
        }
    }
}
