
using System;
using System.Drawing;
using System.Windows.Forms;
using QuanLyNoiThat.Models;

namespace QuanLyNoiThat.Forms
{
    public partial class FrmMain : Form
    {
        private readonly TaiKhoan _taiKhoanHienTai;
        private Button _activeButton;

        public bool IsLogout { get; private set; }

        public FrmMain(TaiKhoan taiKhoan)
        {
            InitializeComponent();
            _taiKhoanHienTai = taiKhoan;
        }

        private void FrmMain_Load(object sender, EventArgs e)
        {
            if (_taiKhoanHienTai == null)
            {
                MessageBox.Show(
                    "Không xác định được tài khoản đăng nhập.",
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                Close();
                return;
            }

            lblUserName.Text = _taiKhoanHienTai.HoTen;
            lblUserRole.Text = "Vai trò: " + _taiKhoanHienTai.VaiTro;

            PhanQuyenTheoVaiTro();
        }

        private void PhanQuyenTheoVaiTro()
        {
            string vaiTro = (_taiKhoanHienTai.VaiTro ?? "").Trim();

            if (vaiTro.Equals("Admin", StringComparison.OrdinalIgnoreCase))
            {
                btnDashboard.Visible = true;
                btnSanPham.Visible = true;
                btnDanhMuc.Visible = true;
                btnNhaCungCap.Visible = true;
                btnDonHang.Visible = true;
                btnQuanLyXml.Visible = true;
                btnTaiKhoan.Visible = true;
                btnPhieuNhap.Visible = false;
                btnPhieuXuat.Visible = true;
                btnTonKho.Visible = true;

                ShowDashboard();
                SapXepMenuSidebar();
                return;
            }

            if (vaiTro.Equals("NhanVien", StringComparison.OrdinalIgnoreCase))
            {
                btnDashboard.Visible = false;
                btnSanPham.Visible = false;
                btnDanhMuc.Visible = false;
                btnNhaCungCap.Visible = false;
                btnDonHang.Visible = true;
                btnQuanLyXml.Visible = false;
                btnTaiKhoan.Visible = false;
                btnPhieuNhap.Visible = true;
                btnPhieuXuat.Visible = true;
                btnTonKho.Visible = true;

                SapXepMenuSidebar();
                SetActiveMenu(btnDonHang, "Quản lý đơn hàng");

                LoadUserControl(
                    new UC_DonHang(_taiKhoanHienTai.MaTK, _taiKhoanHienTai.VaiTro));

                return;
            }

            if (vaiTro.Equals("KhachHang", StringComparison.OrdinalIgnoreCase))
            {
                btnDashboard.Visible = false;
                btnSanPham.Visible = false;
                btnDanhMuc.Visible = false;
                btnNhaCungCap.Visible = false;
                btnDonHang.Visible = false;
                btnQuanLyXml.Visible = false;
                btnTaiKhoan.Visible = false;
                btnPhieuNhap.Visible = false;
                btnPhieuXuat.Visible = false;
                btnTonKho.Visible = false;

                lblPageTitle.Text = "Cửa hàng nội thất - Khách hàng";
                SapXepMenuSidebar();
                LoadUserControl(new UC_KhachHang(_taiKhoanHienTai));
                return;
            }

            MessageBox.Show(
                "Vai trò tài khoản không hợp lệ.",
                "Thông báo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);

            Close();
        }

        /// <summary>
        /// Sắp xếp lại các nút menu đang hiển thị liên tiếp ngay dưới phần tiêu đề Sidebar,
        /// giữ khoảng cách đồng đều và không làm thay đổi vị trí nút Đăng xuất ở cuối Sidebar.
        /// </summary>
        private void SapXepMenuSidebar()
        {
            Button[] menuButtons =
            {
                btnDashboard,
                btnSanPham,
                btnDanhMuc,
                btnNhaCungCap,
                btnDonHang,
                btnQuanLyXml,
                btnTaiKhoan,
                btnPhieuNhap,
                btnPhieuXuat,
                btnTonKho
            };

            int currentY = pnlBrand.Bottom + 18; // Bắt đầu tại Y = 94 giống thiết kế gốc
            const int gap = 8;

            foreach (Button btn in menuButtons)
            {
                if (btn != null && btn.Visible)
                {
                    btn.Location = new Point(12, currentY);
                    currentY += btn.Height + gap;
                }
            }
        }

        private void SetActiveMenu(Button button, string title)
        {
            if (button == null)
                return;

            if (_activeButton != null)
            {
                _activeButton.BackColor = Color.FromArgb(30, 41, 59);
                _activeButton.ForeColor = Color.FromArgb(226, 232, 240);
                _activeButton.Font =
                    new Font("Segoe UI", 10F, FontStyle.Regular);
            }

            _activeButton = button;

            _activeButton.BackColor = Color.FromArgb(37, 99, 235);
            _activeButton.ForeColor = Color.White;
            _activeButton.Font =
                new Font("Segoe UI", 10F, FontStyle.Bold);

            lblPageTitle.Text = title;
        }

        private void LoadUserControl(UserControl uc)
        {
            pnlContent.Controls.Clear();

            uc.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(uc);
        }

        private void ShowDashboard()
        {
            SetActiveMenu(btnDashboard, "Tổng quan hệ thống");

            pnlContent.Controls.Clear();

            FrmDashboard frm = new FrmDashboard
            {
                TopLevel = false,
                FormBorderStyle = FormBorderStyle.None,
                Dock = DockStyle.Fill
            };

            pnlContent.Controls.Add(frm);
            frm.Show();
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            if (_taiKhoanHienTai != null &&
                _taiKhoanHienTai.VaiTro == "Admin")
            {
                ShowDashboard();
            }
        }

        private void btnSanPham_Click(object sender, EventArgs e)
        {
            if (_taiKhoanHienTai.VaiTro != "Admin")
                return;

            SetActiveMenu(
                btnSanPham,
                "Quản lý sản phẩm nội thất");

            LoadUserControl(new UC_SanPham());
        }

        private void btnDanhMuc_Click(object sender, EventArgs e)
        {
            if (_taiKhoanHienTai.VaiTro != "Admin")
                return;

            SetActiveMenu(
                btnDanhMuc,
                "Quản lý danh mục sản phẩm");

            LoadUserControl(new UC_DanhMuc());
        }

        private void btnNhaCungCap_Click(object sender, EventArgs e)
        {
            if (_taiKhoanHienTai.VaiTro != "Admin")
                return;

            SetActiveMenu(
                btnNhaCungCap,
                "Quản lý nhà cung cấp");

            LoadUserControl(new UC_NhaCungCap());
        }

        private void btnDonHang_Click(object sender, EventArgs e)
        {
            string vaiTro = _taiKhoanHienTai.VaiTro ?? "";

            if (!vaiTro.Equals("Admin", StringComparison.OrdinalIgnoreCase) &&
                !vaiTro.Equals("NhanVien", StringComparison.OrdinalIgnoreCase))
                return;

            SetActiveMenu(btnDonHang, "Quản lý đơn hàng");

            LoadUserControl(
                new UC_DonHang(_taiKhoanHienTai.MaTK, _taiKhoanHienTai.VaiTro));
        }

        private void btnQuanLyXml_Click(object sender, EventArgs e)
        {
            if (_taiKhoanHienTai == null ||
                !_taiKhoanHienTai.VaiTro.Equals(
                    "Admin", StringComparison.OrdinalIgnoreCase))
                return;

            SetActiveMenu(btnQuanLyXml, "Nhập / Xuất dữ liệu XML");
            LoadUserControl(new UC_QuanLyXML());
        }

        private void btnTaiKhoan_Click(object sender, EventArgs e)
        {
            if (_taiKhoanHienTai == null ||
                !_taiKhoanHienTai.VaiTro.Equals(
                    "Admin", StringComparison.OrdinalIgnoreCase))
                return;

            SetActiveMenu(btnTaiKhoan, "Quản lý tài khoản & Nhân viên kho");
            LoadUserControl(new UC_TaiKhoan(_taiKhoanHienTai.MaTK));
        }

        private void btnPhieuNhap_Click(object sender, EventArgs e)
        {
            if (_taiKhoanHienTai == null ||
                !_taiKhoanHienTai.VaiTro.Equals(
                    "NhanVien", StringComparison.OrdinalIgnoreCase))
                return;

            SetActiveMenu(btnPhieuNhap, "Quản lý phiếu nhập kho");
            LoadUserControl(new UC_PhieuNhap(_taiKhoanHienTai.MaTK));
        }

        private void btnPhieuXuat_Click(object sender, EventArgs e)
        {
            if (_taiKhoanHienTai == null)
                return;

            string vaiTro = _taiKhoanHienTai.VaiTro ?? "";
            if (!vaiTro.Equals("Admin", StringComparison.OrdinalIgnoreCase) &&
                !vaiTro.Equals("NhanVien", StringComparison.OrdinalIgnoreCase))
                return;

            SetActiveMenu(btnPhieuXuat, "Quản lý phiếu xuất kho");
            LoadUserControl(new UC_PhieuXuat(_taiKhoanHienTai.MaTK, vaiTro));
        }

        private void btnTonKho_Click(object sender, EventArgs e)
        {
            if (_taiKhoanHienTai == null)
                return;

            string vaiTro = _taiKhoanHienTai.VaiTro ?? "";
            if (!vaiTro.Equals("Admin", StringComparison.OrdinalIgnoreCase) &&
                !vaiTro.Equals("NhanVien", StringComparison.OrdinalIgnoreCase))
                return;

            SetActiveMenu(btnTonKho, "Theo dõi tồn kho & Kiểm kê");
            LoadUserControl(new UC_TonKhoKho(_taiKhoanHienTai.MaTK, vaiTro));
        }

        private void btnDangXuat_Click(object sender, EventArgs e)
        {
            DialogResult confirm = MessageBox.Show(
                "Bạn có chắc chắn muốn đăng xuất?",
                "Xác nhận đăng xuất",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                IsLogout = true;
                Close();
            }
        }
    }
}
