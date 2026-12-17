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

        /// <summary>
        /// Tìm tài khoản theo mã tài khoản để kiểm tra vai trò và trạng thái hoạt động.
        /// </summary>
        public TaiKhoan GetById(string maTK)
        {
            if (string.IsNullOrWhiteSpace(maTK))
                return null;

            const string sql = @"
                SELECT MaTK, TenDangNhap, MatKhau, HoTen, MaVaiTro, TrangThai
                FROM dbo.TaiKhoan
                WHERE MaTK = @MaTK";

            using (SqlConnection connection = SqlConnectionFactory.CreateConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add("@MaTK", System.Data.SqlDbType.NVarChar, 20).Value = maTK.Trim();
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
