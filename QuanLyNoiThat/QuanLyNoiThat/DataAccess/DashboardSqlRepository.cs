
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using QuanLyNoiThat.Models;

namespace QuanLyNoiThat.DataAccess
{
    public class DashboardSqlRepository
    {
        public int CountSanPham()
        {
            return ExecuteCount(
                "SELECT COUNT(*) FROM dbo.SanPham");
        }

        public int CountDanhMuc()
        {
            return ExecuteCount(
                "SELECT COUNT(*) FROM dbo.DanhMuc");
        }

        public int CountNhaCungCap()
        {
            return ExecuteCount(
                "SELECT COUNT(*) FROM dbo.NhaCungCap");
        }

        public int SumSoLuongTon()
        {
            const string sql = @"
                SELECT ISNULL(SUM(SoLuongTon), 0)
                FROM dbo.SanPham";

            using (SqlConnection connection =
                SqlConnectionFactory.CreateConnection())
            using (SqlCommand command =
                new SqlCommand(sql, connection))
            {
                connection.Open();
                return Convert.ToInt32(command.ExecuteScalar());
            }
        }

        public List<SanPham> GetSanPhamSapHet()
        {
            const string sql = @"
                SELECT
                    MaSP,
                    TenSP,
                    MaDM,
                    MaNCC,
                    ChatLieu,
                    KichThuoc,
                    MauSac,
                    GiaNhap,
                    GiaBan,
                    SoLuongTon,
                    DonViTinh,
                    HinhAnh
                FROM dbo.SanPham
                WHERE SoLuongTon <= 10
                ORDER BY SoLuongTon ASC";

            List<SanPham> danhSach = new List<SanPham>();

            using (SqlConnection connection =
                SqlConnectionFactory.CreateConnection())
            using (SqlCommand command =
                new SqlCommand(sql, connection))
            {
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        danhSach.Add(new SanPham
                        {
                            MaSP = Convert.ToString(reader["MaSP"]),
                            TenSP = Convert.ToString(reader["TenSP"]),
                            MaDM = Convert.ToString(reader["MaDM"]),
                            MaNCC = Convert.ToString(reader["MaNCC"]),
                            ChatLieu = Convert.ToString(reader["ChatLieu"]),
                            KichThuoc = Convert.ToString(reader["KichThuoc"]),
                            MauSac = Convert.ToString(reader["MauSac"]),
                            GiaNhap = Convert.ToDecimal(reader["GiaNhap"]),
                            GiaBan = Convert.ToDecimal(reader["GiaBan"]),
                            SoLuongTon = Convert.ToInt32(reader["SoLuongTon"]),
                            DonViTinh = Convert.ToString(reader["DonViTinh"]),
                            HinhAnh = Convert.ToString(reader["HinhAnh"])
                        });
                    }
                }
            }

            return danhSach;
        }

        private int ExecuteCount(string sql)
        {
            using (SqlConnection connection =
                SqlConnectionFactory.CreateConnection())
            using (SqlCommand command =
                new SqlCommand(sql, connection))
            {
                connection.Open();
                return Convert.ToInt32(command.ExecuteScalar());
            }
        }
    }
}
