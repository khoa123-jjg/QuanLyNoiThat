
using System;
using System.Windows.Forms;
using QuanLyNoiThat.DataAccess;

namespace QuanLyNoiThat
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            MessageBox.Show(
                DatabaseConnectionTest.TestConnection(),
                "Kiểm tra kết nối SQL Server",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }
    }
}
