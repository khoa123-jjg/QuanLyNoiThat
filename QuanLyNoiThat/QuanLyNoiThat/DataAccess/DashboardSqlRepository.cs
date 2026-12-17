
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
                "SELECT COUNT(*) FROM dbo.SanPham WHERE TrangThai = 1");
        }

        public int CountDanhMuc()
        {
            return ExecuteCount(
                "SELECT COUNT(*) FROM dbo.DanhMuc WHERE TrangThai = 1");
        }

        public int CountNhaCungCap()
        {
            return ExecuteCount(
                "SELECT COUNT(*) FROM dbo.NhaCungCap WHERE TrangThai = 1");
        }

        public int CountTaiKhoan()
        {
            return ExecuteCount(
                "SELECT COUNT(*) FROM dbo.TaiKhoan");
        }

        public int CountDonHang(string trangThai = null)
        {
            if (string.IsNullOrWhiteSpace(trangThai))
                return ExecuteCount("SELECT COUNT(*) FROM dbo.DonHang");

            const string sql = "SELECT COUNT(*) FROM dbo.DonHang WHERE TrangThai = @TrangThai";
            using (SqlConnection connection = SqlConnectionFactory.CreateConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add("@TrangThai", System.Data.SqlDbType.NVarChar, 30).Value = trangThai.Trim();
                connection.Open();
                return Convert.ToInt32(command.ExecuteScalar());
            }
        }

        public int SumSoLuongTon()
        {
            const string sql = @"
                SELECT ISNULL(SUM(SoLuongTon), 0)
                FROM dbo.SanPham
                WHERE TrangThai = 1";

            using (SqlConnection connection =
                SqlConnectionFactory.CreateConnection())
            using (SqlCommand command =
                new SqlCommand(sql, connection))
            {
                connection.Open();
                return Convert.ToInt32(command.ExecuteScalar());
            }
        }

        /// <summary>
        /// Tổng doanh thu chỉ tính từ các đơn hàng đã Hoàn thành (HoanThanh), không tính DaHuy/TuChoi.
        /// </summary>
        public decimal GetTongDoanhThuHoanThanh()
        {
            return ExecuteDecimal(
                "SELECT ISNULL(SUM(TongTien), 0) FROM dbo.DonHang WHERE TrangThai = N'HoanThanh'");
        }

        /// <summary>
        /// Tổng giá trị nhập kho chỉ tính từ các phiếu nhập đã Hoàn thành (HoanThanh).
        /// </summary>
        public decimal GetTongGiaTriNhapKho()
        {
            return ExecuteDecimal(
                "SELECT ISNULL(SUM(TongTien), 0) FROM dbo.PhieuNhap WHERE TrangThai = N'HoanThanh'");
        }

        /// <summary>
        /// Giá trị hàng tồn kho hiện tại = SUM(SoLuongTon * GiaNhap).
        /// </summary>
        public decimal GetGiaTriHangTonKho()
        {
            return ExecuteDecimal(
                "SELECT ISNULL(SUM(CAST(SoLuongTon AS DECIMAL(18,2)) * GiaNhap), 0) FROM dbo.SanPham WHERE TrangThai = 1");
        }

        private decimal ExecuteDecimal(string sql)
        {
            using (SqlConnection connection = SqlConnectionFactory.CreateConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                connection.Open();
                return Convert.ToDecimal(command.ExecuteScalar());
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
