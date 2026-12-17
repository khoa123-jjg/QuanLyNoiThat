using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using QuanLyNoiThat.Models;

namespace QuanLyNoiThat.DataAccess
{
    public class TaiKhoanSqlRepository
    {
        public TaiKhoan GetByUsername(string tenDangNhap)
        {
            const string sql = @"
                SELECT MaTK, TenDangNhap, MatKhau, HoTen, MaVaiTro, TrangThai, NgayTao
                FROM dbo.TaiKhoan
                WHERE TenDangNhap = @TenDangNhap";

            using (SqlConnection connection = SqlConnectionFactory.CreateConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add("@TenDangNhap", SqlDbType.NVarChar, 100).Value = tenDangNhap;
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (!reader.Read()) return null;
                    return MapTaiKhoan(reader);
                }
            }
        }

        public TaiKhoan GetById(string maTK)
        {
            if (string.IsNullOrWhiteSpace(maTK)) return null;

            const string sql = @"
                SELECT MaTK, TenDangNhap, MatKhau, HoTen, MaVaiTro, TrangThai, NgayTao
                FROM dbo.TaiKhoan
                WHERE MaTK = @MaTK";

            using (SqlConnection connection = SqlConnectionFactory.CreateConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add("@MaTK", SqlDbType.NVarChar, 20).Value = maTK.Trim();
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (!reader.Read()) return null;
                    return MapTaiKhoan(reader);
                }
            }
        }

        /// <summary>
        /// Lấy danh sách tài khoản kèm thông tin nhân viên kho (không trả về mật khẩu).
        /// </summary>
        public List<TaiKhoanView> GetAllViews(string keyword = "", string maVaiTro = "ALL")
        {
            List<TaiKhoanView> list = new List<TaiKhoanView>();

            const string sql = @"
                SELECT tk.MaTK, tk.TenDangNhap, tk.HoTen, tk.MaVaiTro, tk.TrangThai, tk.NgayTao,
                       nvk.MaNhanVien, nvk.MaKho, k.TenKho, nvk.ChucVu, nvk.NgayVaoLam
                FROM dbo.TaiKhoan tk
                LEFT JOIN dbo.NhanVienKho nvk ON nvk.MaTK = tk.MaTK
                LEFT JOIN dbo.Kho k ON k.MaKho = nvk.MaKho
                WHERE (@MaVaiTro = N'ALL' OR tk.MaVaiTro = @MaVaiTro)
                  AND (@Keyword = N''
                       OR tk.MaTK LIKE N'%' + @Keyword + N'%'
                       OR tk.TenDangNhap LIKE N'%' + @Keyword + N'%'
                       OR tk.HoTen LIKE N'%' + @Keyword + N'%')
                ORDER BY tk.MaTK";

            using (SqlConnection conn = SqlConnectionFactory.CreateConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@MaVaiTro", SqlDbType.NVarChar, 30).Value =
                    string.IsNullOrWhiteSpace(maVaiTro) ? "ALL" : maVaiTro.Trim();
                cmd.Parameters.Add("@Keyword", SqlDbType.NVarChar, 150).Value =
                    string.IsNullOrWhiteSpace(keyword) ? "" : keyword.Trim();

                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new TaiKhoanView
                        {
                            MaTK = reader["MaTK"].ToString(),
                            TenDangNhap = reader["TenDangNhap"].ToString(),
                            HoTen = reader["HoTen"].ToString(),
                            VaiTro = reader["MaVaiTro"].ToString(),
                            TrangThai = Convert.ToBoolean(reader["TrangThai"]),
                            NgayTao = Convert.ToDateTime(reader["NgayTao"]),
                            MaNhanVien = reader["MaNhanVien"] == DBNull.Value ? "" : reader["MaNhanVien"].ToString(),
                            MaKho = reader["MaKho"] == DBNull.Value ? "" : reader["MaKho"].ToString(),
                            TenKho = reader["TenKho"] == DBNull.Value ? "" : reader["TenKho"].ToString(),
                            ChucVu = reader["ChucVu"] == DBNull.Value ? "" : reader["ChucVu"].ToString(),
                            NgayVaoLam = reader["NgayVaoLam"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(reader["NgayVaoLam"])
                        });
                    }
                }
            }

            return list;
        }

        public List<Kho> GetAllKho()
        {
            List<Kho> list = new List<Kho>();
            const string sql = @"
                SELECT MaKho, TenKho, DiaChi, SoDienThoai, TrangThai
                FROM dbo.Kho
                WHERE TrangThai = 1
                ORDER BY MaKho";

            using (SqlConnection conn = SqlConnectionFactory.CreateConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Kho
                        {
                            MaKho = reader["MaKho"].ToString(),
                            TenKho = reader["TenKho"].ToString(),
                            DiaChi = reader["DiaChi"] == DBNull.Value ? "" : reader["DiaChi"].ToString(),
                            SoDienThoai = reader["SoDienThoai"] == DBNull.Value ? "" : reader["SoDienThoai"].ToString(),
                            TrangThai = Convert.ToBoolean(reader["TrangThai"])
                        });
                    }
                }
            }
            return list;
        }

        public string GenerateNewMaTK()
        {
            const string sql = @"
                SELECT ISNULL(MAX(TRY_CONVERT(INT, SUBSTRING(MaTK, 3, 18))), 0)
                FROM dbo.TaiKhoan
                WHERE MaTK LIKE N'TK[0-9]%'";

            using (SqlConnection conn = SqlConnectionFactory.CreateConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                conn.Open();
                int next = Convert.ToInt32(cmd.ExecuteScalar()) + 1;
                return "TK" + next.ToString("D3");
            }
        }

        public string GenerateNewMaNhanVien()
        {
            const string sql = @"
                SELECT ISNULL(MAX(TRY_CONVERT(INT, SUBSTRING(MaNhanVien, 4, 17))), 0)
                FROM dbo.NhanVienKho
                WHERE MaNhanVien LIKE N'NVK[0-9]%'";

            using (SqlConnection conn = SqlConnectionFactory.CreateConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                conn.Open();
                int next = Convert.ToInt32(cmd.ExecuteScalar()) + 1;
                return "NVK" + next.ToString("D3");
            }
        }

        public bool ExistsUsername(string tenDangNhap, string excludeMaTK = null)
        {
            const string sql = @"
                SELECT COUNT(*)
                FROM dbo.TaiKhoan
                WHERE TenDangNhap = @TenDangNhap
                  AND (@ExcludeMaTK IS NULL OR MaTK <> @ExcludeMaTK)";

            using (SqlConnection conn = SqlConnectionFactory.CreateConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@TenDangNhap", SqlDbType.NVarChar, 100).Value = tenDangNhap.Trim();
                cmd.Parameters.Add("@ExcludeMaTK", SqlDbType.NVarChar, 20).Value =
                    string.IsNullOrWhiteSpace(excludeMaTK) ? (object)DBNull.Value : excludeMaTK.Trim();

                conn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        public bool ExistsMaNhanVien(string maNhanVien, string excludeMaTK = null)
        {
            const string sql = @"
                SELECT COUNT(*)
                FROM dbo.NhanVienKho
                WHERE MaNhanVien = @MaNhanVien
                  AND (@ExcludeMaTK IS NULL OR MaTK <> @ExcludeMaTK)";

            using (SqlConnection conn = SqlConnectionFactory.CreateConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@MaNhanVien", SqlDbType.NVarChar, 20).Value = maNhanVien.Trim();
                cmd.Parameters.Add("@ExcludeMaTK", SqlDbType.NVarChar, 20).Value =
                    string.IsNullOrWhiteSpace(excludeMaTK) ? (object)DBNull.Value : excludeMaTK.Trim();

                conn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        public int CountActiveAdmins(string excludeMaTK = null)
        {
            const string sql = @"
                SELECT COUNT(*)
                FROM dbo.TaiKhoan
                WHERE MaVaiTro = N'Admin' AND TrangThai = 1
                  AND (@ExcludeMaTK IS NULL OR MaTK <> @ExcludeMaTK)";

            using (SqlConnection conn = SqlConnectionFactory.CreateConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@ExcludeMaTK", SqlDbType.NVarChar, 20).Value =
                    string.IsNullOrWhiteSpace(excludeMaTK) ? (object)DBNull.Value : excludeMaTK.Trim();

                conn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        /// <summary>
        /// Thêm mới tài khoản (và bản ghi NhanVienKho nếu MaVaiTro = NhanVien) trong cùng SqlTransaction.
        /// </summary>
        public void AddAccountWithWarehouse(TaiKhoan tk, NhanVienKho nvk)
        {
            using (SqlConnection conn = SqlConnectionFactory.CreateConnection())
            {
                conn.Open();
                using (SqlTransaction tran = conn.BeginTransaction())
                {
                    try
                    {
                        const string insertTk = @"
                            INSERT INTO dbo.TaiKhoan (MaTK, TenDangNhap, MatKhau, HoTen, MaVaiTro, TrangThai)
                            VALUES (@MaTK, @TenDangNhap, @MatKhau, @HoTen, @MaVaiTro, @TrangThai)";

                        using (SqlCommand cmd = new SqlCommand(insertTk, conn, tran))
                        {
                            cmd.Parameters.Add("@MaTK", SqlDbType.NVarChar, 20).Value = tk.MaTK;
                            cmd.Parameters.Add("@TenDangNhap", SqlDbType.NVarChar, 100).Value = tk.TenDangNhap;
                            cmd.Parameters.Add("@MatKhau", SqlDbType.NVarChar, 255).Value = tk.MatKhau;
                            cmd.Parameters.Add("@HoTen", SqlDbType.NVarChar, 150).Value = tk.HoTen;
                            cmd.Parameters.Add("@MaVaiTro", SqlDbType.NVarChar, 30).Value = tk.VaiTro;
                            cmd.Parameters.Add("@TrangThai", SqlDbType.Bit).Value = tk.TrangThai;
                            cmd.ExecuteNonQuery();
                        }

                        if (string.Equals(tk.VaiTro, "NhanVien", StringComparison.OrdinalIgnoreCase) && nvk != null)
                        {
                            const string insertNvk = @"
                                INSERT INTO dbo.NhanVienKho (MaTK, MaNhanVien, MaKho, ChucVu, NgayVaoLam)
                                VALUES (@MaTK, @MaNhanVien, @MaKho, @ChucVu, @NgayVaoLam)";

                            using (SqlCommand cmd = new SqlCommand(insertNvk, conn, tran))
                            {
                                cmd.Parameters.Add("@MaTK", SqlDbType.NVarChar, 20).Value = tk.MaTK;
                                cmd.Parameters.Add("@MaNhanVien", SqlDbType.NVarChar, 20).Value = nvk.MaNhanVien;
                                cmd.Parameters.Add("@MaKho", SqlDbType.NVarChar, 20).Value =
                                    string.IsNullOrWhiteSpace(nvk.MaKho) ? (object)DBNull.Value : nvk.MaKho;
                                cmd.Parameters.Add("@ChucVu", SqlDbType.NVarChar, 80).Value =
                                    string.IsNullOrWhiteSpace(nvk.ChucVu) ? (object)DBNull.Value : nvk.ChucVu;
                                cmd.Parameters.Add("@NgayVaoLam", SqlDbType.Date).Value =
                                    nvk.NgayVaoLam.HasValue ? (object)nvk.NgayVaoLam.Value.Date : DBNull.Value;
                                cmd.ExecuteNonQuery();
                            }
                        }

                        tran.Commit();
                    }
                    catch
                    {
                        tran.Rollback();
                        throw;
                    }
                }
            }
        }

        /// <summary>
        /// Cập nhật tài khoản và đồng bộ bảng NhanVienKho trong cùng SqlTransaction.
        /// </summary>
        public void UpdateAccountWithWarehouse(TaiKhoan tk, NhanVienKho nvk, string newHashedPasswordOrNull)
        {
            using (SqlConnection conn = SqlConnectionFactory.CreateConnection())
            {
                conn.Open();
                using (SqlTransaction tran = conn.BeginTransaction())
                {
                    try
                    {
                        string updateTk = newHashedPasswordOrNull != null
                            ? @"UPDATE dbo.TaiKhoan
                                SET HoTen = @HoTen, MaVaiTro = @MaVaiTro, TrangThai = @TrangThai, MatKhau = @MatKhau
                                WHERE MaTK = @MaTK"
                            : @"UPDATE dbo.TaiKhoan
                                SET HoTen = @HoTen, MaVaiTro = @MaVaiTro, TrangThai = @TrangThai
                                WHERE MaTK = @MaTK";

                        using (SqlCommand cmd = new SqlCommand(updateTk, conn, tran))
                        {
                            cmd.Parameters.Add("@MaTK", SqlDbType.NVarChar, 20).Value = tk.MaTK;
                            cmd.Parameters.Add("@HoTen", SqlDbType.NVarChar, 150).Value = tk.HoTen;
                            cmd.Parameters.Add("@MaVaiTro", SqlDbType.NVarChar, 30).Value = tk.VaiTro;
                            cmd.Parameters.Add("@TrangThai", SqlDbType.Bit).Value = tk.TrangThai;
                            if (newHashedPasswordOrNull != null)
                            {
                                cmd.Parameters.Add("@MatKhau", SqlDbType.NVarChar, 255).Value = newHashedPasswordOrNull;
                            }

                            if (cmd.ExecuteNonQuery() == 0)
                                throw new KeyNotFoundException("Không tìm thấy tài khoản " + tk.MaTK);
                        }

                        if (string.Equals(tk.VaiTro, "NhanVien", StringComparison.OrdinalIgnoreCase) && nvk != null)
                        {
                            const string upsertNvk = @"
                                IF EXISTS (SELECT 1 FROM dbo.NhanVienKho WHERE MaTK = @MaTK)
                                    UPDATE dbo.NhanVienKho
                                    SET MaNhanVien = @MaNhanVien, MaKho = @MaKho, ChucVu = @ChucVu, NgayVaoLam = @NgayVaoLam
                                    WHERE MaTK = @MaTK
                                ELSE
                                    INSERT INTO dbo.NhanVienKho (MaTK, MaNhanVien, MaKho, ChucVu, NgayVaoLam)
                                    VALUES (@MaTK, @MaNhanVien, @MaKho, @ChucVu, @NgayVaoLam)";

                            using (SqlCommand cmd = new SqlCommand(upsertNvk, conn, tran))
                            {
                                cmd.Parameters.Add("@MaTK", SqlDbType.NVarChar, 20).Value = tk.MaTK;
                                cmd.Parameters.Add("@MaNhanVien", SqlDbType.NVarChar, 20).Value = nvk.MaNhanVien;
                                cmd.Parameters.Add("@MaKho", SqlDbType.NVarChar, 20).Value =
                                    string.IsNullOrWhiteSpace(nvk.MaKho) ? (object)DBNull.Value : nvk.MaKho;
                                cmd.Parameters.Add("@ChucVu", SqlDbType.NVarChar, 80).Value =
                                    string.IsNullOrWhiteSpace(nvk.ChucVu) ? (object)DBNull.Value : nvk.ChucVu;
                                cmd.Parameters.Add("@NgayVaoLam", SqlDbType.Date).Value =
                                    nvk.NgayVaoLam.HasValue ? (object)nvk.NgayVaoLam.Value.Date : DBNull.Value;
                                cmd.ExecuteNonQuery();
                            }
                        }
                        else
                        {
                            // Đảm bảo tài khoản không phải NhanVien không giữ bản ghi thừa trong NhanVienKho
                            using (SqlCommand cmd = new SqlCommand("DELETE FROM dbo.NhanVienKho WHERE MaTK = @MaTK", conn, tran))
                            {
                                cmd.Parameters.Add("@MaTK", SqlDbType.NVarChar, 20).Value = tk.MaTK;
                                cmd.ExecuteNonQuery();
                            }
                        }

                        tran.Commit();
                    }
                    catch
                    {
                        tran.Rollback();
                        throw;
                    }
                }
            }
        }

        public void SetTrangThai(string maTK, bool trangThai)
        {
            const string sql = "UPDATE dbo.TaiKhoan SET TrangThai = @TrangThai WHERE MaTK = @MaTK";
            using (SqlConnection conn = SqlConnectionFactory.CreateConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@MaTK", SqlDbType.NVarChar, 20).Value = maTK.Trim();
                cmd.Parameters.Add("@TrangThai", SqlDbType.Bit).Value = trangThai;
                conn.Open();
                if (cmd.ExecuteNonQuery() == 0)
                    throw new KeyNotFoundException("Không tìm thấy tài khoản " + maTK);
            }
        }

        private static TaiKhoan MapTaiKhoan(SqlDataReader reader)
        {
            return new TaiKhoan
            {
                MaTK = reader["MaTK"].ToString(),
                TenDangNhap = reader["TenDangNhap"].ToString(),
                MatKhau = reader["MatKhau"].ToString(),
                HoTen = reader["HoTen"].ToString(),
                VaiTro = reader["MaVaiTro"].ToString(),
                TrangThai = Convert.ToBoolean(reader["TrangThai"]),
                NgayTao = reader["NgayTao"] == DBNull.Value ? DateTime.Now : Convert.ToDateTime(reader["NgayTao"])
            };
        }
    }
}
