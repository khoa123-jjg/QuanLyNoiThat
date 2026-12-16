using System;
using System.Data.SqlClient;
using QuanLyNoiThat.Models;

namespace QuanLyNoiThat.DataAccess
{
    public class TaiKhoanSqlRepository
    {
        public TaiKhoan GetByUsername(string tenDangNhap)
        {
            const string sql = @"
                SELECT
                    MaTK,
                    TenDangNhap,
                    MatKhau,
                    HoTen,
                    MaVaiTro,
                    TrangThai
                FROM dbo.TaiKhoan
                WHERE TenDangNhap = @TenDangNhap";

            using (SqlConnection connection =
                SqlConnectionFactory.CreateConnection())
            using (SqlCommand command =
                new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue(
                    "@TenDangNhap", tenDangNhap);

                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (!reader.Read())
                        return null;

                    return new TaiKhoan
                    {
                        MaTK = reader["MaTK"].ToString(),
                        TenDangNhap = reader["TenDangNhap"].ToString(),
                        MatKhau = reader["MatKhau"].ToString(),
                        HoTen = reader["HoTen"].ToString(),
                        VaiTro = reader["MaVaiTro"].ToString(),
                        TrangThai = Convert.ToBoolean(reader["TrangThai"])
                    };
                }
            }
        }
    }
}
