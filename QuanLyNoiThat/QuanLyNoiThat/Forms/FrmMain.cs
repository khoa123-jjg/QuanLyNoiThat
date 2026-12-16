using System;
using System.Drawing;
using System.Windows.Forms;
using QuanLyNoiThat.Models;

namespace QuanLyNoiThat.Forms
{
    /// <summary>
    /// Form chính chứa Sidebar điều hướng, Header thông tin tài khoản và Panel nội dung.
    /// </summary>
    public partial class FrmMain : Form
    {
        private readonly TaiKhoan _taiKhoanHienTai;
        private Button _activeButton;

        /// <summary>
        /// Đánh dấu người dùng bấm Đăng xuất để Program.cs mở lại FrmLogin.
        /// </summary>
        public bool IsLogout { get; private set; }

        public FrmMain(TaiKhoan taiKhoan)
        {
            InitializeComponent();
            _taiKhoanHienTai = taiKhoan;
        }

        private void FrmMain_Load(object sender, EventArgs e)
        {
            if (_taiKhoanHienTai != null)
            {
                lblUserName.Text = _taiKhoanHienTai.HoTen;
                lblUserRole.Text = "Vai trò: " + _taiKhoanHienTai.VaiTro;
            }

            // Mặc định mở màn hình Tổng quan khi vào hệ thống
            ShowDashboard();
        }
        //Đổi màu sach và font chữ của button khi click vào
        private void SetActiveMenu(Button button, string title)
        {
            if (_activeButton != null)
            {
                _activeButton.BackColor = Color.FromArgb(30, 41, 59);
                _activeButton.ForeColor = Color.FromArgb(226, 232, 240);
                _activeButton.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            }

            _activeButton = button;
            _activeButton.BackColor = Color.FromArgb(37, 99, 235);
            _activeButton.ForeColor = Color.White;
            _activeButton.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblPageTitle.Text = title;
        }

        /// <summary>
        /// Nạp một UserControl vào Panel nội dung chính.
        /// </summary>
        private void LoadUserControl(UserControl uc)
        {
            pnlContent.Controls.Clear();
            uc.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(uc);
        }

        /// <summary>
        /// Nạp FrmDashboard nhúng vào Panel nội dung chính.
        /// </summary>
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
            ShowDashboard();
        }

        private void btnSanPham_Click(object sender, EventArgs e)
        {
            SetActiveMenu(btnSanPham, "Quản lý sản phẩm nội thất");
            LoadUserControl(new UC_SanPham());
        }

        private void btnDanhMuc_Click(object sender, EventArgs e)
        {
            SetActiveMenu(btnDanhMuc, "Quản lý danh mục sản phẩm");
            LoadUserControl(new UC_DanhMuc());
        }

        private void btnNhaCungCap_Click(object sender, EventArgs e)
        {
            SetActiveMenu(btnNhaCungCap, "Quản lý nhà cung cấp");
            LoadUserControl(new UC_NhaCungCap());
        }

        private void btnDonHang_Click(object sender, EventArgs e)
        {
            SetActiveMenu(btnDonHang, "Quản lý đơn hàng");
            string maTK = _taiKhoanHienTai != null ? _taiKhoanHienTai.MaTK : string.Empty;
            LoadUserControl(new UC_DonHang(maTK));
        }

        private void btnKiemTraXml_Click(object sender, EventArgs e)
        {
            using (FrmKiemTraXml frm = new FrmKiemTraXml())
            {
                frm.ShowDialog(this);
            }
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
                this.Close();
            }
        }
    }
}
