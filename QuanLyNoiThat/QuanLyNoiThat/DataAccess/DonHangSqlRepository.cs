
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using QuanLyNoiThat.Models;

namespace QuanLyNoiThat.DataAccess
{
    public class DonHangSqlRepository
    {
        private const string SelectSql = @"
            SELECT MaDH, NgayDat, TenKhachHang, SoDienThoai,
                   DiaChiGiao, MaTK, TrangThai, GhiChu, TongTien
            FROM dbo.DonHang";

        public List<DonHang> GetAll()
        {
            List<DonHang> result = new List<DonHang>();

            using (SqlConnection conn = SqlConnectionFactory.CreateConnection())
            using (SqlCommand cmd = new SqlCommand(
                SelectSql + " ORDER BY NgayDat DESC", conn))
            {
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                        result.Add(MapOrder(reader));
                }
            }

            return result;
        }

        public DonHang GetById(string maDH)
        {
            if (string.IsNullOrWhiteSpace(maDH))
                return null;

            using (SqlConnection conn = SqlConnectionFactory.CreateConnection())
            using (SqlCommand cmd = new SqlCommand(
                SelectSql + " WHERE MaDH = @MaDH", conn))
            {
                cmd.Parameters.Add("@MaDH", SqlDbType.NVarChar, 20)
                    .Value = maDH.Trim();

                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (!reader.Read())
                        return null;

                    DonHang order = MapOrder(reader);
                    reader.Close();
                    order.ChiTiet = GetDetails(conn, null, maDH);
                    return order;
                }
            }
        }

        public List<ChiTietDonHang> GetDetails(string maDH)
        {
            using (SqlConnection conn = SqlConnectionFactory.CreateConnection())
            {
                conn.Open();
                return GetDetails(conn, null, maDH);
            }
        }

        private List<ChiTietDonHang> GetDetails(
            SqlConnection conn, SqlTransaction tran, string maDH)
        {
            List<ChiTietDonHang> result = new List<ChiTietDonHang>();

            const string sql = @"
                SELECT ct.MaSP, sp.TenSP, ct.SoLuong,
                       ct.DonGiaBan, ct.ThanhTien
                FROM dbo.ChiTietDonHang ct
                INNER JOIN dbo.SanPham sp ON sp.MaSP = ct.MaSP
                WHERE ct.MaDH = @MaDH
                ORDER BY ct.MaChiTietDH";

            using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
            {
                cmd.Parameters.Add("@MaDH", SqlDbType.NVarChar, 20)
                    .Value = maDH;

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        result.Add(new ChiTietDonHang
                        {
                            MaSP = reader["MaSP"].ToString(),
                            TenSP = reader["TenSP"].ToString(),
                            SoLuong = Convert.ToInt32(reader["SoLuong"]),
                            DonGiaBan = Convert.ToDecimal(reader["DonGiaBan"]),
                            ThanhTien = Convert.ToDecimal(reader["ThanhTien"])
                        });
                    }
                }
            }

            return result;
        }

        public string GenerateNewMaDH()
        {
            const string sql = @"
                SELECT ISNULL(MAX(TRY_CONVERT(INT, SUBSTRING(MaDH, 3, 18))), 0)
                FROM dbo.DonHang
                WHERE MaDH LIKE N'DH%'";

            using (SqlConnection conn = SqlConnectionFactory.CreateConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                conn.Open();
                int next = Convert.ToInt32(cmd.ExecuteScalar()) + 1;
                return "DH" + next.ToString("D3");
            }
        }

        public void Add(DonHang donHang)
        {
            if (donHang == null)
                throw new ArgumentNullException("donHang");

            using (SqlConnection conn = SqlConnectionFactory.CreateConnection())
            {
                conn.Open();
                using (SqlTransaction tran = conn.BeginTransaction())
                {
                    try
                    {
                        const string insertOrder = @"
                            INSERT INTO dbo.DonHang
                            (MaDH, NgayDat, TenKhachHang, SoDienThoai,
                             DiaChiGiao, MaTK, TrangThai, TongTien, GhiChu)
                            VALUES
                            (@MaDH, @NgayDat, @TenKhachHang, @SoDienThoai,
                             @DiaChiGiao, @MaTK, @TrangThai, @TongTien, @GhiChu)";

                        using (SqlCommand cmd = new SqlCommand(insertOrder, conn, tran))
                        {
                            cmd.Parameters.Add("@MaDH", SqlDbType.NVarChar, 20).Value = donHang.MaDH;
                            cmd.Parameters.Add("@NgayDat", SqlDbType.DateTime2).Value = donHang.NgayDat;
                            cmd.Parameters.Add("@TenKhachHang", SqlDbType.NVarChar, 150).Value = donHang.TenKhachHang;
                            cmd.Parameters.Add("@SoDienThoai", SqlDbType.NVarChar, 20).Value = donHang.SoDienThoai;
                            cmd.Parameters.Add("@DiaChiGiao", SqlDbType.NVarChar, 500).Value = donHang.DiaChiGiao;
                            cmd.Parameters.Add("@MaTK", SqlDbType.NVarChar, 20).Value =
                                string.IsNullOrWhiteSpace(donHang.MaTK) ? (object)DBNull.Value : donHang.MaTK;
                            cmd.Parameters.Add("@TrangThai", SqlDbType.NVarChar, 30).Value = donHang.TrangThai;
                            cmd.Parameters.Add("@TongTien", SqlDbType.Decimal).Value = donHang.TongTien;
                            cmd.Parameters.Add("@GhiChu", SqlDbType.NVarChar, 500).Value =
                                string.IsNullOrWhiteSpace(donHang.GhiChu) ? (object)DBNull.Value : donHang.GhiChu;

                            cmd.ExecuteNonQuery();
                        }

                        const string insertDetail = @"
                            INSERT INTO dbo.ChiTietDonHang
                            (MaDH, MaSP, SoLuong, DonGiaBan)
                            VALUES (@MaDH, @MaSP, @SoLuong, @DonGiaBan)";

                        foreach (ChiTietDonHang ct in donHang.ChiTiet)
                        {
                            using (SqlCommand cmd = new SqlCommand(insertDetail, conn, tran))
                            {
                                cmd.Parameters.Add("@MaDH", SqlDbType.NVarChar, 20).Value = donHang.MaDH;
                                cmd.Parameters.Add("@MaSP", SqlDbType.NVarChar, 20).Value = ct.MaSP;
                                cmd.Parameters.Add("@SoLuong", SqlDbType.Int).Value = ct.SoLuong;

                                SqlParameter price = cmd.Parameters.Add("@DonGiaBan", SqlDbType.Decimal);
                                price.Precision = 18;
                                price.Scale = 2;
                                price.Value = ct.DonGiaBan;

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

        public void UpdateTrangThai(string maDH, string trangThai)
        {
            const string sql = @"
                UPDATE dbo.DonHang
                SET TrangThai = @TrangThai
                WHERE MaDH = @MaDH";

            using (SqlConnection conn = SqlConnectionFactory.CreateConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@MaDH", SqlDbType.NVarChar, 20).Value = maDH;
                cmd.Parameters.Add("@TrangThai", SqlDbType.NVarChar, 30).Value = trangThai;

                conn.Open();
                if (cmd.ExecuteNonQuery() == 0)
                    throw new KeyNotFoundException("Không tìm thấy đơn hàng " + maDH);
            }
        }

        public List<DonHang> SearchById(string maDH)
        {
            DonHang order = GetById(maDH);
            return order == null ? new List<DonHang>() : new List<DonHang> { order };
        }

        public List<DonHang> FilterByStatus(string status)
        {
            if (string.IsNullOrWhiteSpace(status) || status == "Tất cả")
                return GetAll();

            List<DonHang> result = new List<DonHang>();

            using (SqlConnection conn = SqlConnectionFactory.CreateConnection())
            using (SqlCommand cmd = new SqlCommand(
                SelectSql + " WHERE TrangThai = @TrangThai ORDER BY NgayDat DESC", conn))
            {
                cmd.Parameters.Add("@TrangThai", SqlDbType.NVarChar, 30).Value = status;
                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                        result.Add(MapOrder(reader));
                }
            }

            return result;
        }

        /// <summary>
        /// Lấy danh sách đơn hàng thuộc về một tài khoản khách hàng cụ thể.
        /// </summary>
        public List<DonHang> GetByMaTK(string maTK)
        {
            if (string.IsNullOrWhiteSpace(maTK))
                return new List<DonHang>();

            List<DonHang> result = new List<DonHang>();

            using (SqlConnection conn = SqlConnectionFactory.CreateConnection())
            using (SqlCommand cmd = new SqlCommand(
                SelectSql + " WHERE MaTK = @MaTK ORDER BY NgayDat DESC", conn))
            {
                cmd.Parameters.Add("@MaTK", SqlDbType.NVarChar, 20).Value = maTK.Trim();
                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                        result.Add(MapOrder(reader));
                }
            }

            return result;
        }

        /// <summary>
        /// Lấy chi tiết một đơn hàng và đảm bảo thuộc về đúng tài khoản khách hàng.
        /// </summary>
        public DonHang GetByIdAndMaTK(string maDH, string maTK)
        {
            if (string.IsNullOrWhiteSpace(maDH) || string.IsNullOrWhiteSpace(maTK))
                return null;

            using (SqlConnection conn = SqlConnectionFactory.CreateConnection())
            using (SqlCommand cmd = new SqlCommand(
                SelectSql + " WHERE MaDH = @MaDH AND MaTK = @MaTK", conn))
            {
                cmd.Parameters.Add("@MaDH", SqlDbType.NVarChar, 20).Value = maDH.Trim();
                cmd.Parameters.Add("@MaTK", SqlDbType.NVarChar, 20).Value = maTK.Trim();

                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (!reader.Read())
                        return null;

                    DonHang order = MapOrder(reader);
                    reader.Close();
                    order.ChiTiet = GetDetails(conn, null, maDH.Trim());
                    return order;
                }
            }
        }

        /// <summary>
        /// Khách hàng cập nhật trạng thái đơn hàng của chính mình khi thỏa trạng thái hiện tại.
        /// </summary>
        public bool UpdateTrangThaiByCustomer(string maDH, string maTK, string expectedStatus, string newStatus)
        {
            const string sql = @"
                UPDATE dbo.DonHang
                SET TrangThai = @NewStatus
                WHERE MaDH = @MaDH AND MaTK = @MaTK AND TrangThai = @ExpectedStatus";

            using (SqlConnection conn = SqlConnectionFactory.CreateConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@MaDH", SqlDbType.NVarChar, 20).Value = maDH.Trim();
                cmd.Parameters.Add("@MaTK", SqlDbType.NVarChar, 20).Value = maTK.Trim();
                cmd.Parameters.Add("@ExpectedStatus", SqlDbType.NVarChar, 30).Value = expectedStatus;
                cmd.Parameters.Add("@NewStatus", SqlDbType.NVarChar, 30).Value = newStatus;

                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public void ConfirmOrder(string maDH, string maTKThucHien)
        {
            using (SqlConnection conn = SqlConnectionFactory.CreateConnection())
            {
                conn.Open();
                using (SqlTransaction tran = conn.BeginTransaction())
                {
                    try
                    {
                        string currentStatus;

                        using (SqlCommand cmd = new SqlCommand(
                            "SELECT TrangThai FROM dbo.DonHang WITH (UPDLOCK, HOLDLOCK) WHERE MaDH=@MaDH",
                            conn, tran))
                        {
                            cmd.Parameters.Add("@MaDH", SqlDbType.NVarChar, 20).Value = maDH;
                            object value = cmd.ExecuteScalar();

                            if (value == null)
                                throw new KeyNotFoundException("Không tìm thấy đơn hàng " + maDH);

                            currentStatus = value.ToString();
                        }

                        if (currentStatus != "ChoXacNhan")
                            throw new InvalidOperationException(
                                "Chỉ xác nhận được đơn hàng đang ở trạng thái Chờ xác nhận.");

                        const string detailsSql = @"
                            SELECT MaSP, SoLuong
                            FROM dbo.ChiTietDonHang
                            WHERE MaDH=@MaDH";

                        List<KeyValuePair<string, int>> details =
                            new List<KeyValuePair<string, int>>();

                        using (SqlCommand cmd = new SqlCommand(detailsSql, conn, tran))
                        {
                            cmd.Parameters.Add("@MaDH", SqlDbType.NVarChar, 20).Value = maDH;
                            using (SqlDataReader reader = cmd.ExecuteReader())
                            {
                                while (reader.Read())
                                {
                                    details.Add(new KeyValuePair<string, int>(
                                        reader["MaSP"].ToString(),
                                        Convert.ToInt32(reader["SoLuong"])));
                                }
                            }
                        }

                        if (details.Count == 0)
                            throw new InvalidOperationException("Đơn hàng chưa có sản phẩm.");

                        foreach (var item in details)
                        {
                            const string updateStock = @"
                                UPDATE dbo.SanPham
                                SET SoLuongTon = SoLuongTon - @SoLuong
                                WHERE MaSP = @MaSP AND SoLuongTon >= @SoLuong";

                            using (SqlCommand cmd = new SqlCommand(updateStock, conn, tran))
                            {
                                cmd.Parameters.Add("@MaSP", SqlDbType.NVarChar, 20).Value = item.Key;
                                cmd.Parameters.Add("@SoLuong", SqlDbType.Int).Value = item.Value;

                                if (cmd.ExecuteNonQuery() == 0)
                                    throw new InvalidOperationException(
                                        "Sản phẩm " + item.Key + " không tồn tại hoặc không đủ tồn kho.");
                            }
                        }

                        using (SqlCommand cmd = new SqlCommand(@"
                            UPDATE dbo.DonHang
                            SET TrangThai=N'DaXacNhan'
                            WHERE MaDH=@MaDH AND TrangThai=N'ChoXacNhan'", conn, tran))
                        {
                            cmd.Parameters.Add("@MaDH", SqlDbType.NVarChar, 20).Value = maDH;
                            if (cmd.ExecuteNonQuery() == 0)
                                throw new InvalidOperationException("Không thể cập nhật trạng thái đơn hàng.");
                        }

                        using (SqlCommand cmd = new SqlCommand(@"
                            INSERT INTO dbo.LichSuTrangThaiDonHang
                            (MaDH, TrangThaiCu, TrangThaiMoi, MaTKThucHien, GhiChu)
                            VALUES (@MaDH, N'ChoXacNhan', N'DaXacNhan', @MaTK, N'Xác nhận đơn hàng')",
                            conn, tran))
                        {
                            cmd.Parameters.Add("@MaDH", SqlDbType.NVarChar, 20).Value = maDH;
                            cmd.Parameters.Add("@MaTK", SqlDbType.NVarChar, 20).Value =
                                string.IsNullOrWhiteSpace(maTKThucHien)
                                ? (object)DBNull.Value : maTKThucHien;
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

        private DonHang MapOrder(SqlDataReader reader)
        {
            return new DonHang
            {
                MaDH = reader["MaDH"].ToString(),
                NgayDat = Convert.ToDateTime(reader["NgayDat"]),
                TenKhachHang = reader["TenKhachHang"].ToString(),
                SoDienThoai = reader["SoDienThoai"].ToString(),
                DiaChiGiao = reader["DiaChiGiao"].ToString(),
                MaTK = reader["MaTK"] == DBNull.Value ? "" : reader["MaTK"].ToString(),
                TrangThai = reader["TrangThai"].ToString(),
                GhiChu = reader["GhiChu"] == DBNull.Value ? "" : reader["GhiChu"].ToString(),
                TongTien = Convert.ToDecimal(reader["TongTien"])
            };
        }
    }
}
