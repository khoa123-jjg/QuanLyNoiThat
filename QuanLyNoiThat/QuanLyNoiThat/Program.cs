using System;
using System.Windows.Forms;
using QuanLyNoiThat.Forms;

namespace QuanLyNoiThat
{
    internal static class Program
    {
        /// <summary>
        /// Điểm khởi chạy chính của ứng dụng Quản lý cửa hàng nội thất.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Vòng lặp đăng nhập -> vào màn hình chính -> hỗ trợ đăng xuất quay lại đăng nhập
            while (true)
            {
                using (FrmLogin frmLogin = new FrmLogin())
                {
                    if (frmLogin.ShowDialog() != DialogResult.OK || frmLogin.TaiKhoanDangNhap == null)
                    {
                        break;
                    }

                    using (FrmMain frmMain = new FrmMain(frmLogin.TaiKhoanDangNhap))
                    {
                        Application.Run(frmMain);
                        if (!frmMain.IsLogout)
                        {
                            break;
                        }
                    }
                }
            }
        }
    }
}
