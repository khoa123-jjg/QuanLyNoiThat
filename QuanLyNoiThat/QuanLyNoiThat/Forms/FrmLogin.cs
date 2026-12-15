using System;
using System.Windows.Forms;
using QuanLyNoiThat.Models;
using QuanLyNoiThat.Services;

namespace QuanLyNoiThat.Forms
{
    /// <summary>
    /// Form đăng nhập hệ thống, xác thực tài khoản trực tiếp từ TaiKhoan.xml.
    /// </summary>
    public partial class FrmLogin : Form
    {
        private readonly TaiKhoanService _taiKhoanService = new TaiKhoanService();

        /// <summary>
        /// Lưu thông tin tài khoản sau khi đăng nhập thành công.
        /// </summary>
        public TaiKhoan TaiKhoanDangNhap { get; private set; }

        public FrmLogin()
        {
            InitializeComponent();
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            lblError.Text = string.Empty;

            try
            {
                TaiKhoanDangNhap = _taiKhoanService.DangNhap(txtUsername.Text, txtPassword.Text);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                lblError.Text = ex.Message;
                txtPassword.Focus();
                txtPassword.SelectAll();
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
