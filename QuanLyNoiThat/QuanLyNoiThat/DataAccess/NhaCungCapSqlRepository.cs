
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using QuanLyNoiThat.Models;

namespace QuanLyNoiThat.DataAccess
{
    /// <summary>
    /// Truy xuất dữ liệu nhà cung cấp trực tiếp từ SQL Server.
    /// </summary>
    public class NhaCungCapSqlRepository
    {
        /// <summary>
        /// Lấy toàn bộ nhà cung cấp.
        /// </summary>
        public List<NhaCungCap> GetAll()
        {
            List<NhaCungCap> danhSach = new List<NhaCungCap>();

            string sql = @"
                SELECT MaNCC, TenNCC, SoDienThoai, DiaChi, Email
                FROM dbo.NhaCungCap
                ORDER BY MaNCC";

            using (SqlConnection conn = SqlConnectionFactory.CreateConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        danhSach.Add(MapFromReader(reader));
                    }
                }
            }

            return danhSach;
        }

        /// <summary>
        /// Tìm nhà cung cấp theo mã.
        /// </summary>
        public NhaCungCap GetById(string maNCC)
        {
            if (string.IsNullOrWhiteSpace(maNCC))
                return null;

            string sql = @"
                SELECT MaNCC, TenNCC, SoDienThoai, DiaChi, Email
                FROM dbo.NhaCungCap
                WHERE MaNCC = @MaNCC";

            using (SqlConnection conn = SqlConnectionFactory.CreateConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@MaNCC", SqlDbType.NVarChar, 20)
                    .Value = maNCC.Trim();

                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                        return MapFromReader(reader);
                }
            }

            return null;
        }

        /// <summary>
        /// Thêm nhà cung cấp.
        /// </summary>
        public void Add(NhaCungCap ncc)
        {
            ValidateNhaCungCap(ncc);

            string sql = @"
                INSERT INTO dbo.NhaCungCap
                    (MaNCC, TenNCC, SoDienThoai, DiaChi, Email)
                VALUES
                    (@MaNCC, @TenNCC, @SoDienThoai, @DiaChi, @Email)";

            using (SqlConnection conn = SqlConnectionFactory.CreateConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                AddParameters(cmd, ncc);

                conn.Open();

                try
                {
                    cmd.ExecuteNonQuery();
                }
                catch (SqlException ex)
                {
                    if (ex.Number == 2627 || ex.Number == 2601)
                    {
                        throw new InvalidOperationException(
                            "Mã nhà cung cấp '" + ncc.MaNCC +
                            "' đã tồn tại.");
                    }

                    throw;
                }
            }
        }

        /// <summary>
        /// Cập nhật nhà cung cấp.
        /// </summary>
        public void Update(NhaCungCap ncc)
        {
            ValidateNhaCungCap(ncc);

            string sql = @"
                UPDATE dbo.NhaCungCap
                SET TenNCC = @TenNCC,
                    SoDienThoai = @SoDienThoai,
                    DiaChi = @DiaChi,
                    Email = @Email
                WHERE MaNCC = @MaNCC";

            using (SqlConnection conn = SqlConnectionFactory.CreateConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                AddParameters(cmd, ncc);

                conn.Open();

                int rows = cmd.ExecuteNonQuery();

                if (rows == 0)
                {
                    throw new KeyNotFoundException(
                        "Không tìm thấy nhà cung cấp có mã '" +
                        ncc.MaNCC + "'.");
                }
            }
        }

        /// <summary>
        /// Kiểm tra nhà cung cấp có sản phẩm đang sử dụng hay không.
        /// </summary>
        public bool HasProducts(string maNCC)
        {
            string sql = @"
                SELECT COUNT(1)
                FROM dbo.SanPham
                WHERE MaNCC = @MaNCC";

            using (SqlConnection conn = SqlConnectionFactory.CreateConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@MaNCC", SqlDbType.NVarChar, 20)
                    .Value = maNCC.Trim();

                conn.Open();

                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        /// <summary>
        /// Xóa nhà cung cấp.
        /// </summary>
        public void Delete(string maNCC)
        {
            if (string.IsNullOrWhiteSpace(maNCC))
            {
                throw new ArgumentException(
                    "Mã nhà cung cấp không được để trống.");
            }

            string sql = @"
                DELETE FROM dbo.NhaCungCap
                WHERE MaNCC = @MaNCC";

            using (SqlConnection conn = SqlConnectionFactory.CreateConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@MaNCC", SqlDbType.NVarChar, 20)
                    .Value = maNCC.Trim();

                conn.Open();

                try
                {
                    int rows = cmd.ExecuteNonQuery();

                    if (rows == 0)
                    {
                        throw new KeyNotFoundException(
                            "Không tìm thấy nhà cung cấp có mã '" +
                            maNCC + "'.");
                    }
                }
                catch (SqlException ex)
                {
                    if (ex.Number == 547)
                    {
                        throw new InvalidOperationException(
                            "Không thể xóa nhà cung cấp vì dữ liệu " +
                            "khác đang tham chiếu đến nhà cung cấp này.");
                    }

                    throw;
                }
            }
        }

        /// <summary>
        /// Tìm kiếm theo mã, tên, số điện thoại, địa chỉ hoặc email.
        /// </summary>
        public List<NhaCungCap> Search(string keyword)
        {
            List<NhaCungCap> danhSach = new List<NhaCungCap>();

            string sql = @"
                SELECT MaNCC, TenNCC, SoDienThoai, DiaChi, Email
                FROM dbo.NhaCungCap
                WHERE
                    @Keyword = N''
                    OR MaNCC LIKE @Pattern
                    OR TenNCC LIKE @Pattern
                    OR SoDienThoai LIKE @Pattern
                    OR DiaChi LIKE @Pattern
                    OR Email LIKE @Pattern
                ORDER BY MaNCC";

            string tuKhoa = (keyword ?? string.Empty).Trim();

            using (SqlConnection conn = SqlConnectionFactory.CreateConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@Keyword", SqlDbType.NVarChar, 200)
                    .Value = tuKhoa;

                cmd.Parameters.Add("@Pattern", SqlDbType.NVarChar, 402)
                    .Value = "%" + tuKhoa + "%";

                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        danhSach.Add(MapFromReader(reader));
                    }
                }
            }

            return danhSach;
        }

        private static void AddParameters(
            SqlCommand cmd, NhaCungCap ncc)
        {
            cmd.Parameters.Add("@MaNCC", SqlDbType.NVarChar, 20)
                .Value = ncc.MaNCC.Trim();

            cmd.Parameters.Add("@TenNCC", SqlDbType.NVarChar, 200)
                .Value = ncc.TenNCC.Trim();

            cmd.Parameters.Add("@SoDienThoai", SqlDbType.NVarChar, 20)
                .Value = (object)ncc.SoDienThoai ?? DBNull.Value;

            cmd.Parameters.Add("@DiaChi", SqlDbType.NVarChar, 500)
                .Value = (object)ncc.DiaChi ?? DBNull.Value;

            cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 100)
                .Value = (object)ncc.Email ?? DBNull.Value;
        }

        private static void ValidateNhaCungCap(NhaCungCap ncc)
        {
            if (ncc == null)
                throw new ArgumentNullException("ncc");

            if (string.IsNullOrWhiteSpace(ncc.MaNCC))
                throw new ArgumentException(
                    "Mã nhà cung cấp không được để trống.");

            if (string.IsNullOrWhiteSpace(ncc.TenNCC))
                throw new ArgumentException(
                    "Tên nhà cung cấp không được để trống.");
        }

        private static NhaCungCap MapFromReader(SqlDataReader reader)
        {
            return new NhaCungCap
            {
                MaNCC = reader["MaNCC"].ToString(),
                TenNCC = reader["TenNCC"].ToString(),
                SoDienThoai = reader["SoDienThoai"] == DBNull.Value
                    ? string.Empty : reader["SoDienThoai"].ToString(),
                DiaChi = reader["DiaChi"] == DBNull.Value
                    ? string.Empty : reader["DiaChi"].ToString(),
                Email = reader["Email"] == DBNull.Value
                    ? string.Empty : reader["Email"].ToString()
            };
        }
    }
}
