
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using QuanLyNoiThat.Models;

namespace QuanLyNoiThat.DataAccess
{
    /// <summary>
    /// Truy xuất dữ liệu danh mục trực tiếp từ SQL Server.
    /// </summary>
    public class DanhMucSqlRepository
    {
        /// <summary>
        /// Lấy toàn bộ danh mục.
        /// </summary>
        public List<DanhMuc> GetAll()
        {
            const string sql = @"
                SELECT MaDM, TenDM, MoTa
                FROM dbo.DanhMuc
                ORDER BY MaDM";

            List<DanhMuc> danhSach = new List<DanhMuc>();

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
                        danhSach.Add(MapToDanhMuc(reader));
                    }
                }
            }

            return danhSach;
        }

        /// <summary>
        /// Lấy danh mục theo mã.
        /// </summary>
        public DanhMuc GetById(string maDM)
        {
            if (string.IsNullOrWhiteSpace(maDM))
                return null;

            const string sql = @"
                SELECT MaDM, TenDM, MoTa
                FROM dbo.DanhMuc
                WHERE MaDM = @MaDM";

            using (SqlConnection connection =
                SqlConnectionFactory.CreateConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add("@MaDM", SqlDbType.NVarChar, 50)
                    .Value = maDM.Trim();

                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                        return MapToDanhMuc(reader);
                }
            }

            return null;
        }

        /// <summary>
        /// Thêm danh mục mới.
        /// </summary>
        public void Add(DanhMuc danhMuc)
        {
            ValidateDanhMuc(danhMuc);

            const string sql = @"
                INSERT INTO dbo.DanhMuc (MaDM, TenDM, MoTa)
                VALUES (@MaDM, @TenDM, @MoTa)";

            using (SqlConnection connection =
                SqlConnectionFactory.CreateConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                AddParameters(command, danhMuc);

                connection.Open();

                try
                {
                    command.ExecuteNonQuery();
                }
                catch (SqlException ex)
                {
                    if (ex.Number == 2627 || ex.Number == 2601)
                    {
                        throw new InvalidOperationException(
                            "Mã danh mục '" + danhMuc.MaDM +
                            "' đã tồn tại.");
                    }

                    throw;
                }
            }
        }

        /// <summary>
        /// Cập nhật danh mục.
        /// </summary>
        public void Update(DanhMuc danhMuc)
        {
            ValidateDanhMuc(danhMuc);

            const string sql = @"
                UPDATE dbo.DanhMuc
                SET TenDM = @TenDM,
                    MoTa = @MoTa
                WHERE MaDM = @MaDM";

            using (SqlConnection connection =
                SqlConnectionFactory.CreateConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                AddParameters(command, danhMuc);

                connection.Open();

                int rows = command.ExecuteNonQuery();

                if (rows == 0)
                {
                    throw new KeyNotFoundException(
                        "Không tìm thấy danh mục có mã '" +
                        danhMuc.MaDM + "'.");
                }
            }
        }

        /// <summary>
        /// Xóa danh mục theo mã.
        /// </summary>
        public void Delete(string maDM)
        {
            if (string.IsNullOrWhiteSpace(maDM))
            {
                throw new ArgumentException(
                    "Mã danh mục cần xóa không được để trống.");
            }

            const string sql = @"
                DELETE FROM dbo.DanhMuc
                WHERE MaDM = @MaDM";

            using (SqlConnection connection =
                SqlConnectionFactory.CreateConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add("@MaDM", SqlDbType.NVarChar, 50)
                    .Value = maDM.Trim();

                connection.Open();

                try
                {
                    int rows = command.ExecuteNonQuery();

                    if (rows == 0)
                    {
                        throw new KeyNotFoundException(
                            "Không tìm thấy danh mục có mã '" +
                            maDM + "' để xóa.");
                    }
                }
                catch (SqlException ex)
                {
                    if (ex.Number == 547)
                    {
                        throw new InvalidOperationException(
                            "Không thể xóa danh mục này vì đang có " +
                            "sản phẩm thuộc danh mục.");
                    }

                    throw;
                }
            }
        }

        /// <summary>
        /// Tìm kiếm theo mã, tên hoặc mô tả.
        /// </summary>
        public List<DanhMuc> Search(string keyword)
        {
            const string sql = @"
                SELECT MaDM, TenDM, MoTa
                FROM dbo.DanhMuc
                WHERE
                    @Keyword = N''
                    OR MaDM LIKE @Pattern
                    OR TenDM LIKE @Pattern
                    OR MoTa LIKE @Pattern
                ORDER BY MaDM";

            List<DanhMuc> danhSach = new List<DanhMuc>();

            string tuKhoa = (keyword ?? string.Empty).Trim();

            using (SqlConnection connection =
                SqlConnectionFactory.CreateConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add("@Keyword", SqlDbType.NVarChar, 255)
                    .Value = tuKhoa;

                command.Parameters.Add("@Pattern", SqlDbType.NVarChar, 260)
                    .Value = "%" + tuKhoa + "%";

                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        danhSach.Add(MapToDanhMuc(reader));
                    }
                }
            }

            return danhSach;
        }

        /// <summary>
        /// Kiểm tra danh mục có sản phẩm sử dụng hay không.
        /// </summary>
        public bool HasProducts(string maDM)
        {
            const string sql = @"
                SELECT COUNT(1)
                FROM dbo.SanPham
                WHERE MaDM = @MaDM";

            using (SqlConnection connection =
                SqlConnectionFactory.CreateConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add("@MaDM", SqlDbType.NVarChar, 50)
                    .Value = maDM.Trim();

                connection.Open();

                return Convert.ToInt32(command.ExecuteScalar()) > 0;
            }
        }

        private static DanhMuc MapToDanhMuc(SqlDataReader reader)
        {
            return new DanhMuc
            {
                MaDM = reader["MaDM"] == DBNull.Value
                    ? string.Empty
                    : Convert.ToString(reader["MaDM"]),

                TenDM = reader["TenDM"] == DBNull.Value
                    ? string.Empty
                    : Convert.ToString(reader["TenDM"]),

                MoTa = reader["MoTa"] == DBNull.Value
                    ? string.Empty
                    : Convert.ToString(reader["MoTa"])
            };
        }

        private static void AddParameters(
            SqlCommand command, DanhMuc danhMuc)
        {
            command.Parameters.Add("@MaDM", SqlDbType.NVarChar, 50)
                .Value = danhMuc.MaDM.Trim();

            command.Parameters.Add("@TenDM", SqlDbType.NVarChar, 255)
                .Value = danhMuc.TenDM.Trim();

            command.Parameters.Add("@MoTa", SqlDbType.NVarChar, -1)
                .Value = (object)(danhMuc.MoTa ?? string.Empty).Trim();
        }

        private static void ValidateDanhMuc(DanhMuc danhMuc)
        {
            if (danhMuc == null)
            {
                throw new ArgumentNullException(
                    "danhMuc", "Thông tin danh mục không được rỗng.");
            }

            if (string.IsNullOrWhiteSpace(danhMuc.MaDM))
            {
                throw new ArgumentException(
                    "Mã danh mục không được để trống.");
            }

            if (string.IsNullOrWhiteSpace(danhMuc.TenDM))
            {
                throw new ArgumentException(
                    "Tên danh mục không được để trống.");
            }
        }
    }
}
