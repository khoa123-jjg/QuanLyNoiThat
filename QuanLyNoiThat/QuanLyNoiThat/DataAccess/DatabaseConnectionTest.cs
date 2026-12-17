
using System;
using System.Data.SqlClient;

namespace QuanLyNoiThat.DataAccess
{
    public class DatabaseConnectionTest
    {
        public static string TestConnection()
        {
            try
            {
                using (SqlConnection connection =
                    SqlConnectionFactory.CreateConnection())
                {
                    connection.Open();

                    string sql = @"
                        SELECT
                            DB_NAME() AS DatabaseName,
                            @@SERVERNAME AS ServerName,
                            SYSTEM_USER AS SqlLogin,
                            COUNT(*) AS TotalAccounts
                        FROM dbo.TaiKhoan";

                    using (SqlCommand command =
                        new SqlCommand(sql, connection))
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return
                                "KẾT NỐI SQL SERVER THÀNH CÔNG!\n\n" +
                                "Server: " + reader["ServerName"] + "\n" +
                                "Database: " + reader["DatabaseName"] + "\n" +
                                "SQL Login: " + reader["SqlLogin"] + "\n" +
                                "Tổng số tài khoản: " + reader["TotalAccounts"];
                        }
                    }
                }

                return "Không đọc được dữ liệu SQL Server.";
            }
            catch (Exception ex)
            {
                return "KẾT NỐI THẤT BẠI!\n\n" + ex.Message;
            }
        }
    }
}
