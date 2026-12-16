
using System;
using System.Windows.Forms;
using QuanLyNoiThat.Forms;
using QuanLyNoiThat.DataAccess;

namespace QuanLyNoiThat
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Kiểm tra kết nối SQL Server
            string ketQua = DatabaseConnectionTest.TestConnection();

            if (!ketQua.Contains("KẾT NỐI SQL SERVER THÀNH CÔNG"))
            {
                MessageBox.Show(
                    ketQua,
                    "Lỗi kết nối SQL Server",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                return;
            }

            MessageBox.Show(
                ketQua,
                "Kiểm tra SQL Server",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );

            while (true)
            {
                using (FrmLogin frmLogin = new FrmLogin())
                {
                    if (frmLogin.ShowDialog() != DialogResult.OK ||
                        frmLogin.TaiKhoanDangNhap == null)
                    {
                        break;
                    }

                    using (FrmMain frmMain =
                        new FrmMain(frmLogin.TaiKhoanDangNhap))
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
