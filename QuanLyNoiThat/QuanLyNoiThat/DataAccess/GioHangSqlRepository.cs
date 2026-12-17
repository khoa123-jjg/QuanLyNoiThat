using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using QuanLyNoiThat.Models;

namespace QuanLyNoiThat.DataAccess
{
    /// <summary>
    /// Truy xuất và lưu trữ giỏ hàng của khách hàng trực tiếp trong SQL Server (dbo.GioHang, dbo.ChiTietGioHang).
    /// </summary>
    public class GioHangSqlRepository
    {
        private static long GetOrCreateCartId(SqlConnection conn, SqlTransaction tran, string maTK)
        {
            const string selectSql = "SELECT TOP 1 MaGioHang FROM dbo.GioHang WITH (UPDLOCK, HOLDLOCK) WHERE MaTK = @MaTK ORDER BY MaGioHang";
            using (SqlCommand cmd = new SqlCommand(selectSql, conn, tran))
            {
                cmd.Parameters.Add("@MaTK", SqlDbType.NVarChar, 20).Value = maTK.Trim();
                object val = cmd.ExecuteScalar();
                if (val != null)
                {
                    return Convert.ToInt64(val);
                }
            }

            const string insertSql = "INSERT INTO dbo.GioHang (MaTK) VALUES (@MaTK); SELECT CAST(SCOPE_IDENTITY() AS BIGINT);";
            using (SqlCommand cmd = new SqlCommand(insertSql, conn, tran))
            {
                cmd.Parameters.Add("@MaTK", SqlDbType.NVarChar, 20).Value = maTK.Trim();
                return Convert.ToInt64(cmd.ExecuteScalar());
            }
        }

        public List<ChiTietGioHang> GetCartItems(string maTK)
        {
            List<ChiTietGioHang> items = new List<ChiTietGioHang>();
            if (string.IsNullOrWhiteSpace(maTK))
                return items;

            const string sql = @"
                SELECT ct.MaChiTietGioHang, ct.MaGioHang, ct.MaSP,
                       sp.TenSP, sp.GiaBan, ct.SoLuong, sp.SoLuongTon
                FROM dbo.ChiTietGioHang ct
                INNER JOIN dbo.GioHang gh ON gh.MaGioHang = ct.MaGioHang
                INNER JOIN dbo.SanPham sp ON sp.MaSP = ct.MaSP
                WHERE gh.MaTK = @MaTK
                ORDER BY ct.MaChiTietGioHang";

            using (SqlConnection conn = SqlConnectionFactory.CreateConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@MaTK", SqlDbType.NVarChar, 20).Value = maTK.Trim();
                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        items.Add(new ChiTietGioHang
                        {
                            MaChiTietGioHang = Convert.ToInt64(reader["MaChiTietGioHang"]),
                            MaGioHang = Convert.ToInt64(reader["MaGioHang"]),
                            MaSP = reader["MaSP"].ToString(),
                            TenSP = reader["TenSP"].ToString(),
                            DonGia = Convert.ToDecimal(reader["GiaBan"]),
                            SoLuong = Convert.ToInt32(reader["SoLuong"]),
                            TonKhoHienTai = Convert.ToInt32(reader["SoLuongTon"])
                        });
                    }
                }
            }

            return items;
        }

        public void AddOrIncrementItem(string maTK, string maSP, int soLuong)
        {
            using (SqlConnection conn = SqlConnectionFactory.CreateConnection())
            {
                conn.Open();
                using (SqlTransaction tran = conn.BeginTransaction())
                {
                    try
                    {
                        int tonKho = 0;
                        bool trangThaiSP = false;
                        using (SqlCommand cmd = new SqlCommand(
                            "SELECT SoLuongTon, TrangThai FROM dbo.SanPham WHERE MaSP = @MaSP", conn, tran))
                        {
                            cmd.Parameters.Add("@MaSP", SqlDbType.NVarChar, 20).Value = maSP.Trim();
                            using (SqlDataReader r = cmd.ExecuteReader())
                            {
                                if (!r.Read())
                                    throw new KeyNotFoundException("Sản phẩm không tồn tại.");
                                tonKho = Convert.ToInt32(r["SoLuongTon"]);
                                trangThaiSP = Convert.ToBoolean(r["TrangThai"]);
                            }
                        }

                        if (!trangThaiSP)
                            throw new InvalidOperationException("Sản phẩm đã ngừng kinh doanh.");
                        if (tonKho <= 0)
                            throw new InvalidOperationException("Sản phẩm hiện đã hết hàng.");

                        long maGioHang = GetOrCreateCartId(conn, tran, maTK);

                        int existingQty = 0;
                        using (SqlCommand cmd = new SqlCommand(
                            "SELECT ISNULL(SoLuong, 0) FROM dbo.ChiTietGioHang WHERE MaGioHang = @MaGH AND MaSP = @MaSP",
                            conn, tran))
                        {
                            cmd.Parameters.Add("@MaGH", SqlDbType.BigInt).Value = maGioHang;
                            cmd.Parameters.Add("@MaSP", SqlDbType.NVarChar, 20).Value = maSP.Trim();
                            object val = cmd.ExecuteScalar();
                            if (val != null) existingQty = Convert.ToInt32(val);
                        }

                        int newTotal = existingQty + soLuong;
                        if (newTotal > tonKho)
                            throw new InvalidOperationException(
                                string.Format("Số lượng vượt quá tồn kho hiện có ({0}).", tonKho));

                        if (existingQty > 0)
                        {
                            using (SqlCommand cmd = new SqlCommand(
                                "UPDATE dbo.ChiTietGioHang SET SoLuong = @SoLuong WHERE MaGioHang = @MaGH AND MaSP = @MaSP",
                                conn, tran))
                            {
                                cmd.Parameters.Add("@SoLuong", SqlDbType.Int).Value = newTotal;
                                cmd.Parameters.Add("@MaGH", SqlDbType.BigInt).Value = maGioHang;
                                cmd.Parameters.Add("@MaSP", SqlDbType.NVarChar, 20).Value = maSP.Trim();
                                cmd.ExecuteNonQuery();
                            }
                        }
                        else
                        {
                            using (SqlCommand cmd = new SqlCommand(
                                "INSERT INTO dbo.ChiTietGioHang (MaGioHang, MaSP, SoLuong) VALUES (@MaGH, @MaSP, @SoLuong)",
                                conn, tran))
                            {
                                cmd.Parameters.Add("@MaGH", SqlDbType.BigInt).Value = maGioHang;
                                cmd.Parameters.Add("@MaSP", SqlDbType.NVarChar, 20).Value = maSP.Trim();
                                cmd.Parameters.Add("@SoLuong", SqlDbType.Int).Value = soLuong;
                                cmd.ExecuteNonQuery();
                            }
                        }

                        using (SqlCommand cmd = new SqlCommand(
                            "UPDATE dbo.GioHang SET NgayCapNhat = SYSDATETIME() WHERE MaGioHang = @MaGH", conn, tran))
                        {
                            cmd.Parameters.Add("@MaGH", SqlDbType.BigInt).Value = maGioHang;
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

        public void UpdateItemQuantity(string maTK, string maSP, int soLuongMoi)
        {
            using (SqlConnection conn = SqlConnectionFactory.CreateConnection())
            {
                conn.Open();
                using (SqlTransaction tran = conn.BeginTransaction())
                {
                    try
                    {
                        int tonKho = 0;
                        using (SqlCommand cmd = new SqlCommand(
                            "SELECT SoLuongTon FROM dbo.SanPham WHERE MaSP = @MaSP AND TrangThai = 1", conn, tran))
                        {
                            cmd.Parameters.Add("@MaSP", SqlDbType.NVarChar, 20).Value = maSP.Trim();
                            object val = cmd.ExecuteScalar();
                            if (val == null)
                                throw new InvalidOperationException("Sản phẩm không tồn tại hoặc đã ngừng kinh doanh.");
                            tonKho = Convert.ToInt32(val);
                        }

                        if (soLuongMoi > tonKho)
                            throw new InvalidOperationException(
                                string.Format("Số lượng vượt quá tồn kho hiện có ({0}).", tonKho));

                        const string sql = @"
                            UPDATE ct
                            SET ct.SoLuong = @SoLuong
                            FROM dbo.ChiTietGioHang ct
                            INNER JOIN dbo.GioHang gh ON gh.MaGioHang = ct.MaGioHang
                            WHERE gh.MaTK = @MaTK AND ct.MaSP = @MaSP";

                        using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
                        {
                            cmd.Parameters.Add("@SoLuong", SqlDbType.Int).Value = soLuongMoi;
                            cmd.Parameters.Add("@MaTK", SqlDbType.NVarChar, 20).Value = maTK.Trim();
                            cmd.Parameters.Add("@MaSP", SqlDbType.NVarChar, 20).Value = maSP.Trim();
                            if (cmd.ExecuteNonQuery() == 0)
                                throw new KeyNotFoundException("Sản phẩm không có trong giỏ hàng.");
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

        public void RemoveItem(string maTK, string maSP)
        {
            const string sql = @"
                DELETE ct
                FROM dbo.ChiTietGioHang ct
                INNER JOIN dbo.GioHang gh ON gh.MaGioHang = ct.MaGioHang
                WHERE gh.MaTK = @MaTK AND ct.MaSP = @MaSP";

            using (SqlConnection conn = SqlConnectionFactory.CreateConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@MaTK", SqlDbType.NVarChar, 20).Value = maTK.Trim();
                cmd.Parameters.Add("@MaSP", SqlDbType.NVarChar, 20).Value = maSP.Trim();
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void ClearCart(string maTK)
        {
            const string sql = @"
                DELETE ct
                FROM dbo.ChiTietGioHang ct
                INNER JOIN dbo.GioHang gh ON gh.MaGioHang = ct.MaGioHang
                WHERE gh.MaTK = @MaTK";

            using (SqlConnection conn = SqlConnectionFactory.CreateConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@MaTK", SqlDbType.NVarChar, 20).Value = maTK.Trim();
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
