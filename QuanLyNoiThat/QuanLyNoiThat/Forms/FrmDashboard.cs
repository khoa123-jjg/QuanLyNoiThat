using System;
using System.Windows.Forms;
using QuanLyNoiThat.Services;

namespace QuanLyNoiThat.Forms
{
    /// <summary>
    /// Màn hình Tổng quan hiển thị các chỉ số thống kê trực tiếp từ dữ liệu XML.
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

        /// <summary>
        /// Tải số liệu từ XML thông qua DashboardService và hiển thị lên các thẻ thống kê.
        /// </summary>
        public void LoadThongKe()
        {
            try
            {
                DashboardSummary summary = _dashboardService.GetSummary();

                lblValSanPham.Text = summary.TongSanPham.ToString("N0");
                lblValDanhMuc.Text = summary.TongDanhMuc.ToString("N0");
                lblValNCC.Text = summary.TongNhaCungCap.ToString("N0");
                lblValTonKho.Text = summary.TongSoLuongTon.ToString("N0");

                dgvSapHet.DataSource = null;
                dgvSapHet.DataSource = summary.SanPhamSapHet;
                FormatGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể tải dữ liệu tổng quan: " + ex.Message,
                    "Lỗi dữ liệu XML", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

            // Ẩn các cột chi tiết không cần thiết trên Dashboard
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
