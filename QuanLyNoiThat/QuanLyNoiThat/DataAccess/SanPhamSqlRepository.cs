
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Collections.ObjectModel;
using System.IO;
using QuanLyNoiThat.Models;

namespace QuanLyNoiThat.DataAccess
{
    /// <summary>
    /// Repository quản lý sản phẩm trực tiếp trên SQL Server.
    /// </summary>
    public class SanPhamSqlRepository
    {
        private const string SelectColumns = @"
            SELECT MaSP, TenSP, MaDM, MaNCC,
                   ChatLieu, KichThuoc, MauSac,
                   GiaNhap, GiaBan, SoLuongTon,
                   DonViTinh, HinhAnh
            FROM dbo.SanPham";

        public List<SanPham> GetAll()
        {
            List<SanPham> danhSach = new List<SanPham>();

            using (SqlConnection connection =
                SqlConnectionFactory.CreateConnection())
            using (SqlCommand command = new SqlCommand(
                SelectColumns + " ORDER BY MaSP", connection))
            {
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                        danhSach.Add(MapToSanPham(reader));
                }
            }

            return danhSach;
        }

        public SanPham GetById(string maSP)
        {
            if (string.IsNullOrWhiteSpace(maSP))
                return null;

            using (SqlConnection connection =
                SqlConnectionFactory.CreateConnection())
            using (SqlCommand command = new SqlCommand(
                SelectColumns + " WHERE MaSP = @MaSP", connection))
            {
                command.Parameters.Add("@MaSP", SqlDbType.NVarChar, 50)
                    .Value = maSP.Trim();

                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                        return MapToSanPham(reader);
                }
            }

            return null;
        }

        public void Add(SanPham sanPham)
        {
            ValidateSanPham(sanPham);

            const string sql = @"
                INSERT INTO dbo.SanPham
                (
                    MaSP, TenSP, MaDM, MaNCC,
                    ChatLieu, KichThuoc, MauSac,
                    GiaNhap, GiaBan, SoLuongTon,
                    DonViTinh, HinhAnh
                )
                VALUES
                (
                    @MaSP, @TenSP, @MaDM, @MaNCC,
                    @ChatLieu, @KichThuoc, @MauSac,
                    @GiaNhap, @GiaBan, @SoLuongTon,
                    @DonViTinh, @HinhAnh
                )";

            using (SqlConnection connection =
                SqlConnectionFactory.CreateConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                AddParameters(command, sanPham);
                connection.Open();

                try
                {
                    command.ExecuteNonQuery();
                }
                catch (SqlException ex)
                {
                    HandleSqlException(ex, sanPham.MaSP);
                }
            }
        }

        public void Update(SanPham sanPham)
        {
            ValidateSanPham(sanPham);

            const string sql = @"
                UPDATE dbo.SanPham
                SET
                    TenSP = @TenSP,
                    MaDM = @MaDM,
                    MaNCC = @MaNCC,
                    ChatLieu = @ChatLieu,
                    KichThuoc = @KichThuoc,
                    MauSac = @MauSac,
                    GiaNhap = @GiaNhap,
                    GiaBan = @GiaBan,
                    SoLuongTon = @SoLuongTon,
                    DonViTinh = @DonViTinh,
                    HinhAnh = @HinhAnh
                WHERE MaSP = @MaSP";

            using (SqlConnection connection =
                SqlConnectionFactory.CreateConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                AddParameters(command, sanPham);
                connection.Open();

                try
                {
                    int rows = command.ExecuteNonQuery();

                    if (rows == 0)
                        throw new KeyNotFoundException(
                            "Không tìm thấy sản phẩm có mã '" +
                            sanPham.MaSP + "'.");
                }
                catch (SqlException ex)
                {
                    HandleSqlException(ex, sanPham.MaSP);
                }
            }
        }

        public void Delete(string maSP)
        {
            if (string.IsNullOrWhiteSpace(maSP))
                throw new ArgumentException(
                    "Vui lòng chọn sản phẩm cần xóa.");

            const string sql =
                "DELETE FROM dbo.SanPham WHERE MaSP = @MaSP";

            using (SqlConnection connection =
                SqlConnectionFactory.CreateConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add("@MaSP", SqlDbType.NVarChar, 50)
                    .Value = maSP.Trim();

                connection.Open();

                try
                {
                    int rows = command.ExecuteNonQuery();

                    if (rows == 0)
                        throw new KeyNotFoundException(
                            "Không tìm thấy sản phẩm có mã '" +
                            maSP + "'.");
                }
                catch (SqlException ex)
                {
                    if (ex.Number == 547)
                        throw new InvalidOperationException(
                            "Không thể xóa sản phẩm vì đang được sử dụng " +
                            "trong đơn hàng hoặc phiếu nhập/xuất.");

                    throw;
                }
            }
        }

        public List<SanPham> SearchAndFilter(
            string keyword, string maDM)
        {
            List<SanPham> danhSach = new List<SanPham>();

            string sql = SelectColumns + @"
                WHERE
                (
                    @Keyword = N''
                    OR MaSP LIKE @Pattern
                    OR TenSP LIKE @Pattern
                    OR ChatLieu LIKE @Pattern
                    OR MauSac LIKE @Pattern
                )
                AND
                (
                    @MaDM IS NULL
                    OR MaDM = @MaDM
                )
                ORDER BY MaSP";

            using (SqlConnection connection =
                SqlConnectionFactory.CreateConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                string tuKhoa = (keyword ?? string.Empty).Trim();

                command.Parameters.Add("@Keyword", SqlDbType.NVarChar, 255)
                    .Value = tuKhoa;

                command.Parameters.Add("@Pattern", SqlDbType.NVarChar, 260)
                    .Value = "%" + tuKhoa + "%";

                SqlParameter categoryParameter =
                    command.Parameters.Add("@MaDM", SqlDbType.NVarChar, 50);

                categoryParameter.Value =
                    string.IsNullOrWhiteSpace(maDM) ||
                    string.Equals(maDM, "ALL",
                        StringComparison.OrdinalIgnoreCase)
                        ? (object)DBNull.Value
                        : maDM.Trim();

                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                        danhSach.Add(MapToSanPham(reader));
                }
            }

            return danhSach;
        }

        private static SanPham MapToSanPham(SqlDataReader reader)
        {
            return new SanPham
            {
                MaSP = GetString(reader, "MaSP"),
                TenSP = GetString(reader, "TenSP"),
                MaDM = GetString(reader, "MaDM"),
                MaNCC = GetString(reader, "MaNCC"),
                ChatLieu = GetString(reader, "ChatLieu"),
                KichThuoc = GetString(reader, "KichThuoc"),
                MauSac = GetString(reader, "MauSac"),
                GiaNhap = GetDecimal(reader, "GiaNhap"),
                GiaBan = GetDecimal(reader, "GiaBan"),
                SoLuongTon = GetInt(reader, "SoLuongTon"),
                DonViTinh = GetString(reader, "DonViTinh"),
                HinhAnh = GetString(reader, "HinhAnh")
            };
        }

        private static string GetString(
            SqlDataReader reader, string column)
        {
            return reader[column] == DBNull.Value
                ? string.Empty
                : Convert.ToString(reader[column]);
        }

        private static decimal GetDecimal(
            SqlDataReader reader, string column)
        {
            return reader[column] == DBNull.Value
                ? 0m
                : Convert.ToDecimal(reader[column]);
        }

        private static int GetInt(
            SqlDataReader reader, string column)
        {
            return reader[column] == DBNull.Value
                ? 0
                : Convert.ToInt32(reader[column]);
        }

        private static void AddParameters(
            SqlCommand command, SanPham sanPham)
        {
            command.Parameters.Add("@MaSP", SqlDbType.NVarChar, 50)
                .Value = sanPham.MaSP.Trim();

            command.Parameters.Add("@TenSP", SqlDbType.NVarChar, 255)
                .Value = (sanPham.TenSP ?? string.Empty).Trim();

            command.Parameters.Add("@MaDM", SqlDbType.NVarChar, 50)
                .Value = sanPham.MaDM.Trim();

            command.Parameters.Add("@MaNCC", SqlDbType.NVarChar, 50)
                .Value = string.IsNullOrWhiteSpace(sanPham.MaNCC)
                    ? (object)DBNull.Value
                    : sanPham.MaNCC.Trim();

            command.Parameters.Add("@ChatLieu", SqlDbType.NVarChar, 255)
                .Value = (sanPham.ChatLieu ?? string.Empty).Trim();

            command.Parameters.Add("@KichThuoc", SqlDbType.NVarChar, 100)
                .Value = (sanPham.KichThuoc ?? string.Empty).Trim();

            command.Parameters.Add("@MauSac", SqlDbType.NVarChar, 100)
                .Value = (sanPham.MauSac ?? string.Empty).Trim();

            SqlParameter giaNhap =
                command.Parameters.Add("@GiaNhap", SqlDbType.Decimal);
            giaNhap.Precision = 18;
            giaNhap.Scale = 2;
            giaNhap.Value = sanPham.GiaNhap;

            SqlParameter giaBan =
                command.Parameters.Add("@GiaBan", SqlDbType.Decimal);
            giaBan.Precision = 18;
            giaBan.Scale = 2;
            giaBan.Value = sanPham.GiaBan;

            command.Parameters.Add("@SoLuongTon", SqlDbType.Int)
                .Value = sanPham.SoLuongTon;

            command.Parameters.Add("@DonViTinh", SqlDbType.NVarChar, 50)
                .Value = (sanPham.DonViTinh ?? string.Empty).Trim();

            command.Parameters.Add("@HinhAnh", SqlDbType.NVarChar, 500)
                .Value = (sanPham.HinhAnh ?? string.Empty).Trim();
        }

        private static void ValidateSanPham(SanPham sanPham)
        {
            if (sanPham == null)
                throw new ArgumentNullException("sanPham");

            if (string.IsNullOrWhiteSpace(sanPham.MaSP))
                throw new ArgumentException(
                    "Mã sản phẩm không được để trống.");

            if (string.IsNullOrWhiteSpace(sanPham.TenSP))
                throw new ArgumentException(
                    "Tên sản phẩm không được để trống.");

            if (string.IsNullOrWhiteSpace(sanPham.MaDM))
                throw new ArgumentException(
                    "Vui lòng chọn danh mục sản phẩm.");

            if (sanPham.GiaNhap < 0 || sanPham.GiaBan < 0)
                throw new ArgumentException(
                    "Giá nhập và giá bán phải lớn hơn hoặc bằng 0.");

            if (sanPham.SoLuongTon < 0)
                throw new ArgumentException(
                    "Số lượng tồn kho phải lớn hơn hoặc bằng 0.");
        }

        private static void HandleSqlException(
            SqlException ex, string maSP)
        {
            if (ex.Number == 2627 || ex.Number == 2601)
                throw new InvalidOperationException(
                    "Mã sản phẩm '" + maSP +
                    "' đã tồn tại trong hệ thống.");

            if (ex.Number == 547)
                throw new InvalidOperationException(
                    "Danh mục hoặc nhà cung cấp không tồn tại, " +
                    "hoặc sản phẩm đang được liên kết với dữ liệu khác.");

            throw ex;
        }
    }
}
