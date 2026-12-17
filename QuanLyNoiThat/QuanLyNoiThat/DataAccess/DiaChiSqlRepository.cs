using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using QuanLyNoiThat.Models;

namespace QuanLyNoiThat.DataAccess
{
    /// <summary>
    /// Repository quản lý địa chỉ nhận hàng của khách hàng trong dbo.DiaChi.
    /// </summary>
    public class DiaChiSqlRepository
    {
        public List<DiaChi> GetByMaTK(string maTK)
        {
            List<DiaChi> list = new List<DiaChi>();
            if (string.IsNullOrWhiteSpace(maTK))
                return list;

            const string sql = @"
                SELECT MaDiaChi, MaTK, TenNguoiNhan, SoDienThoai, DiaChiChiTiet, LaMacDinh
                FROM dbo.DiaChi
                WHERE MaTK = @MaTK
                ORDER BY LaMacDinh DESC, MaDiaChi DESC";

            using (SqlConnection conn = SqlConnectionFactory.CreateConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@MaTK", SqlDbType.NVarChar, 20).Value = maTK.Trim();
                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new DiaChi
                        {
                            MaDiaChi = Convert.ToInt64(reader["MaDiaChi"]),
                            MaTK = reader["MaTK"].ToString(),
                            TenNguoiNhan = reader["TenNguoiNhan"].ToString(),
                            SoDienThoai = reader["SoDienThoai"].ToString(),
                            DiaChiChiTiet = reader["DiaChiChiTiet"].ToString(),
                            LaMacDinh = Convert.ToBoolean(reader["LaMacDinh"])
                        });
                    }
                }
            }

            return list;
        }

        public void Add(DiaChi dc)
        {
            using (SqlConnection conn = SqlConnectionFactory.CreateConnection())
            {
                conn.Open();
                using (SqlTransaction tran = conn.BeginTransaction())
                {
                    try
                    {
                        if (dc.LaMacDinh)
                        {
                            ResetDefault(conn, tran, dc.MaTK);
                        }

                        const string sql = @"
                            INSERT INTO dbo.DiaChi (MaTK, TenNguoiNhan, SoDienThoai, DiaChiChiTiet, LaMacDinh)
                            VALUES (@MaTK, @TenNguoiNhan, @SoDienThoai, @DiaChiChiTiet, @LaMacDinh)";

                        using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
                        {
                            cmd.Parameters.Add("@MaTK", SqlDbType.NVarChar, 20).Value = dc.MaTK;
                            cmd.Parameters.Add("@TenNguoiNhan", SqlDbType.NVarChar, 150).Value = dc.TenNguoiNhan;
                            cmd.Parameters.Add("@SoDienThoai", SqlDbType.NVarChar, 20).Value = dc.SoDienThoai;
                            cmd.Parameters.Add("@DiaChiChiTiet", SqlDbType.NVarChar, 500).Value = dc.DiaChiChiTiet;
                            cmd.Parameters.Add("@LaMacDinh", SqlDbType.Bit).Value = dc.LaMacDinh;
                            cmd.ExecuteNonQuery();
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

        public void Update(DiaChi dc, string maTK)
        {
            using (SqlConnection conn = SqlConnectionFactory.CreateConnection())
            {
                conn.Open();
                using (SqlTransaction tran = conn.BeginTransaction())
                {
                    try
                    {
                        // Kiểm tra quyền sở hữu địa chỉ
                        using (SqlCommand chk = new SqlCommand(
                            "SELECT COUNT(*) FROM dbo.DiaChi WHERE MaDiaChi = @MaDiaChi AND MaTK = @MaTK", conn, tran))
                        {
                            chk.Parameters.Add("@MaDiaChi", SqlDbType.BigInt).Value = dc.MaDiaChi;
                            chk.Parameters.Add("@MaTK", SqlDbType.NVarChar, 20).Value = maTK.Trim();
                            if (Convert.ToInt32(chk.ExecuteScalar()) == 0)
                                throw new UnauthorizedAccessException("Địa chỉ không tồn tại hoặc bạn không có quyền sửa.");
                        }

                        if (dc.LaMacDinh)
                        {
                            ResetDefault(conn, tran, maTK);
                        }

                        const string sql = @"
                            UPDATE dbo.DiaChi
                            SET TenNguoiNhan = @TenNguoiNhan,
                                SoDienThoai = @SoDienThoai,
                                DiaChiChiTiet = @DiaChiChiTiet,
                                LaMacDinh = @LaMacDinh
                            WHERE MaDiaChi = @MaDiaChi AND MaTK = @MaTK";

                        using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
                        {
                            cmd.Parameters.Add("@MaDiaChi", SqlDbType.BigInt).Value = dc.MaDiaChi;
                            cmd.Parameters.Add("@MaTK", SqlDbType.NVarChar, 20).Value = maTK.Trim();
                            cmd.Parameters.Add("@TenNguoiNhan", SqlDbType.NVarChar, 150).Value = dc.TenNguoiNhan;
                            cmd.Parameters.Add("@SoDienThoai", SqlDbType.NVarChar, 20).Value = dc.SoDienThoai;
                            cmd.Parameters.Add("@DiaChiChiTiet", SqlDbType.NVarChar, 500).Value = dc.DiaChiChiTiet;
                            cmd.Parameters.Add("@LaMacDinh", SqlDbType.Bit).Value = dc.LaMacDinh;
                            cmd.ExecuteNonQuery();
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

        public void Delete(long maDiaChi, string maTK)
        {
            const string sql = "DELETE FROM dbo.DiaChi WHERE MaDiaChi = @MaDiaChi AND MaTK = @MaTK";
            using (SqlConnection conn = SqlConnectionFactory.CreateConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@MaDiaChi", SqlDbType.BigInt).Value = maDiaChi;
                cmd.Parameters.Add("@MaTK", SqlDbType.NVarChar, 20).Value = maTK.Trim();
                conn.Open();
                if (cmd.ExecuteNonQuery() == 0)
                    throw new UnauthorizedAccessException("Địa chỉ không tồn tại hoặc bạn không có quyền xóa.");
            }
        }

        public void SetDefault(long maDiaChi, string maTK)
        {
            using (SqlConnection conn = SqlConnectionFactory.CreateConnection())
            {
                conn.Open();
                using (SqlTransaction tran = conn.BeginTransaction())
                {
                    try
                    {
                        using (SqlCommand chk = new SqlCommand(
                            "SELECT COUNT(*) FROM dbo.DiaChi WHERE MaDiaChi = @MaDiaChi AND MaTK = @MaTK", conn, tran))
                        {
                            chk.Parameters.Add("@MaDiaChi", SqlDbType.BigInt).Value = maDiaChi;
                            chk.Parameters.Add("@MaTK", SqlDbType.NVarChar, 20).Value = maTK.Trim();
                            if (Convert.ToInt32(chk.ExecuteScalar()) == 0)
                                throw new UnauthorizedAccessException("Địa chỉ không tồn tại hoặc bạn không có quyền thiết lập mặc định.");
                        }

                        ResetDefault(conn, tran, maTK);

                        using (SqlCommand cmd = new SqlCommand(
                            "UPDATE dbo.DiaChi SET LaMacDinh = 1 WHERE MaDiaChi = @MaDiaChi AND MaTK = @MaTK", conn, tran))
                        {
                            cmd.Parameters.Add("@MaDiaChi", SqlDbType.BigInt).Value = maDiaChi;
                            cmd.Parameters.Add("@MaTK", SqlDbType.NVarChar, 20).Value = maTK.Trim();
                            cmd.ExecuteNonQuery();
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

        private static void ResetDefault(SqlConnection conn, SqlTransaction tran, string maTK)
        {
            using (SqlCommand cmd = new SqlCommand("UPDATE dbo.DiaChi SET LaMacDinh = 0 WHERE MaTK = @MaTK", conn, tran))
            {
                cmd.Parameters.Add("@MaTK", SqlDbType.NVarChar, 20).Value = maTK.Trim();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
