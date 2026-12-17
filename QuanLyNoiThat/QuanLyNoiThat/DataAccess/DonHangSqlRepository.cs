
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
                   DiaChiGiao, MaTK, TrangThai, PhuongThucThanhToan, GhiChu, TongTien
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
                             DiaChiGiao, MaTK, TrangThai, TongTien, PhuongThucThanhToan, GhiChu)
                            VALUES
                            (@MaDH, @NgayDat, @TenKhachHang, @SoDienThoai,
                             @DiaChiGiao, @MaTK, @TrangThai, @TongTien, @PhuongThucThanhToan, @GhiChu)";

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
                            cmd.Parameters.Add("@PhuongThucThanhToan", SqlDbType.NVarChar, 30).Value =
                                string.IsNullOrWhiteSpace(donHang.PhuongThucThanhToan) ? (object)DBNull.Value : donHang.PhuongThucThanhToan.Trim();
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

                        InsertStatusHistory(conn, tran, donHang.MaDH, null, donHang.TrangThai, donHang.MaTK, "Khách hàng đặt đơn hàng");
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
        /// Khách hàng cập nhật trạng thái đơn hàng của chính mình và ghi lịch sử trong cùng SqlTransaction.
        /// </summary>
        public bool UpdateTrangThaiByCustomer(
            string maDH, string maTK, string expectedStatus, string newStatus, string ghiChu = "")
        {
            using (SqlConnection conn = SqlConnectionFactory.CreateConnection())
            {
                conn.Open();
                using (SqlTransaction tran = conn.BeginTransaction())
                {
                    try
                    {
                        const string updateSql = @"
                            UPDATE dbo.DonHang WITH (UPDLOCK, HOLDLOCK)
                            SET TrangThai = @NewStatus
                            WHERE MaDH = @MaDH AND MaTK = @MaTK AND TrangThai = @ExpectedStatus";

                        int rows;
                        using (SqlCommand cmd = new SqlCommand(updateSql, conn, tran))
                        {
                            cmd.Parameters.Add("@MaDH", SqlDbType.NVarChar, 20).Value = maDH.Trim();
                            cmd.Parameters.Add("@MaTK", SqlDbType.NVarChar, 20).Value = maTK.Trim();
                            cmd.Parameters.Add("@ExpectedStatus", SqlDbType.NVarChar, 30).Value = expectedStatus;
                            cmd.Parameters.Add("@NewStatus", SqlDbType.NVarChar, 30).Value = newStatus;
                            rows = cmd.ExecuteNonQuery();
                        }

                        if (rows == 0)
                        {
                            tran.Rollback();
                            return false;
                        }

                        InsertStatusHistory(conn, tran, maDH.Trim(), expectedStatus, newStatus, maTK.Trim(), ghiChu);
                        tran.Commit();
                        return true;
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
        /// Lấy danh sách đơn hàng mà nhân viên kho được phép tiếp nhận (DaXacNhan, DangChuanBi).
        /// </summary>
        public List<DonHang> GetOrdersForWarehouse()
        {
            List<DonHang> result = new List<DonHang>();

            using (SqlConnection conn = SqlConnectionFactory.CreateConnection())
            using (SqlCommand cmd = new SqlCommand(
                SelectSql + " WHERE TrangThai IN (N'DaXacNhan', N'DangChuanBi') ORDER BY NgayDat DESC", conn))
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

        /// <summary>
        /// Lấy lịch sử thay đổi trạng thái của một đơn hàng (JOIN với TaiKhoan để lấy tên người thực hiện).
        /// </summary>
        public List<LichSuTrangThaiDonHang> GetStatusHistory(string maDH)
        {
            List<LichSuTrangThaiDonHang> result = new List<LichSuTrangThaiDonHang>();
            if (string.IsNullOrWhiteSpace(maDH))
                return result;

            const string sql = @"
                SELECT ls.MaLichSu, ls.MaDH, ls.TrangThaiCu, ls.TrangThaiMoi,
                       ls.MaTKThucHien, ISNULL(tk.HoTen, N'Hệ thống') AS TenNguoiThucHien,
                       ls.ThoiGian, ls.GhiChu
                FROM dbo.LichSuTrangThaiDonHang ls
                LEFT JOIN dbo.TaiKhoan tk ON tk.MaTK = ls.MaTKThucHien
                WHERE ls.MaDH = @MaDH
                ORDER BY ls.ThoiGian ASC, ls.MaLichSu ASC";

            using (SqlConnection conn = SqlConnectionFactory.CreateConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@MaDH", SqlDbType.NVarChar, 20).Value = maDH.Trim();
                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        result.Add(new LichSuTrangThaiDonHang
                        {
                            MaLichSu = Convert.ToInt64(reader["MaLichSu"]),
                            MaDH = reader["MaDH"].ToString(),
                            TrangThaiCu = reader["TrangThaiCu"] == DBNull.Value ? "-" : reader["TrangThaiCu"].ToString(),
                            TrangThaiMoi = reader["TrangThaiMoi"].ToString(),
                            MaTKThucHien = reader["MaTKThucHien"] == DBNull.Value ? "" : reader["MaTKThucHien"].ToString(),
                            TenNguoiThucHien = reader["TenNguoiThucHien"].ToString(),
                            ThoiGian = Convert.ToDateTime(reader["ThoiGian"]),
                            GhiChu = reader["GhiChu"] == DBNull.Value ? "" : reader["GhiChu"].ToString()
                        });
                    }
                }
            }

            return result;
        }

        /// <summary>
        /// Admin xác nhận đơn hàng (ChoXacNhan -> DaXacNhan).
        /// Tuyệt đối KHÔNG trừ tồn kho tại bước này; chỉ cập nhật trạng thái và ghi lịch sử trong SqlTransaction.
        /// </summary>
        public void ConfirmOrder(string maDH, string maTKThucHien)
        {
            TransitionOrderStatusWithHistory(
                maDH,
                new[] { "ChoXacNhan" },
                "DaXacNhan",
                maTKThucHien,
                "Admin xác nhận đơn hàng",
                "Chỉ xác nhận được đơn hàng đang ở trạng thái ChoXacNhan.");
        }

        /// <summary>
        /// Admin từ chối đơn hàng (ChoXacNhan -> TuChoi) và ghi lịch sử.
        /// </summary>
        public void RejectOrder(string maDH, string maTKThucHien, string lyDo)
        {
            string ghiChu = string.IsNullOrWhiteSpace(lyDo)
                ? "Admin từ chối đơn hàng"
                : "Từ chối: " + lyDo.Trim();

            TransitionOrderStatusWithHistory(
                maDH,
                new[] { "ChoXacNhan" },
                "TuChoi",
                maTKThucHien,
                ghiChu,
                "Chỉ từ chối được đơn hàng đang ở trạng thái ChoXacNhan.");
        }

        /// <summary>
        /// Admin hủy đơn hàng (chỉ cho phép khi đang ChoXacNhan hoặc DaXacNhan) và ghi lịch sử.
        /// </summary>
        public void CancelOrderByAdmin(string maDH, string maTKThucHien, string lyDo)
        {
            string ghiChu = string.IsNullOrWhiteSpace(lyDo)
                ? "Admin hủy đơn hàng"
                : "Hủy đơn: " + lyDo.Trim();

            TransitionOrderStatusWithHistory(
                maDH,
                new[] { "ChoXacNhan", "DaXacNhan" },
                "DaHuy",
                maTKThucHien,
                ghiChu,
                "Không thể hủy đơn hàng đã bắt đầu chuẩn bị, đã xuất kho, đã hoàn thành hoặc đã kết thúc.");
        }

        private void TransitionOrderStatusWithHistory(
            string maDH,
            string[] allowedCurrentStatuses,
            string newStatus,
            string maTKThucHien,
            string ghiChu,
            string invalidStatusMessage)
        {
            if (string.IsNullOrWhiteSpace(maDH))
                throw new ArgumentException("Mã đơn hàng không được để trống.");

            using (SqlConnection conn = SqlConnectionFactory.CreateConnection())
            {
                conn.Open();
                using (SqlTransaction tran = conn.BeginTransaction())
                {
                    try
                    {
                        string currentStatus;

                        // Khóa bản ghi để tránh 2 người thao tác đồng thời
                        using (SqlCommand cmd = new SqlCommand(
                            "SELECT TrangThai FROM dbo.DonHang WITH (UPDLOCK, HOLDLOCK) WHERE MaDH = @MaDH",
                            conn, tran))
                        {
                            cmd.Parameters.Add("@MaDH", SqlDbType.NVarChar, 20).Value = maDH.Trim();
                            object value = cmd.ExecuteScalar();

                            if (value == null)
                                throw new KeyNotFoundException("Không tìm thấy đơn hàng " + maDH);

                            currentStatus = value.ToString();
                        }

                        if (!allowedCurrentStatuses.Contains(currentStatus))
                            throw new InvalidOperationException(
                                invalidStatusMessage + " (Trạng thái hiện tại: " + currentStatus + ")");

                        using (SqlCommand cmd = new SqlCommand(@"
                            UPDATE dbo.DonHang
                            SET TrangThai = @NewStatus
                            WHERE MaDH = @MaDH AND TrangThai = @CurrentStatus", conn, tran))
                        {
                            cmd.Parameters.Add("@NewStatus", SqlDbType.NVarChar, 30).Value = newStatus;
                            cmd.Parameters.Add("@MaDH", SqlDbType.NVarChar, 20).Value = maDH.Trim();
                            cmd.Parameters.Add("@CurrentStatus", SqlDbType.NVarChar, 30).Value = currentStatus;

                            if (cmd.ExecuteNonQuery() == 0)
                                throw new InvalidOperationException("Không thể cập nhật trạng thái đơn hàng.");
                        }

                        InsertStatusHistory(conn, tran, maDH.Trim(), currentStatus, newStatus, maTKThucHien, ghiChu);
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

        private static void InsertStatusHistory(
            SqlConnection conn,
            SqlTransaction tran,
            string maDH,
            string trangThaiCu,
            string trangThaiMoi,
            string maTKThucHien,
            string ghiChu)
        {
            const string sql = @"
                INSERT INTO dbo.LichSuTrangThaiDonHang
                (MaDH, TrangThaiCu, TrangThaiMoi, MaTKThucHien, GhiChu)
                VALUES (@MaDH, @TrangThaiCu, @TrangThaiMoi, @MaTK, @GhiChu)";

            using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
            {
                cmd.Parameters.Add("@MaDH", SqlDbType.NVarChar, 20).Value = maDH;
                cmd.Parameters.Add("@TrangThaiCu", SqlDbType.NVarChar, 30).Value =
                    string.IsNullOrWhiteSpace(trangThaiCu) ? (object)DBNull.Value : trangThaiCu;
                cmd.Parameters.Add("@TrangThaiMoi", SqlDbType.NVarChar, 30).Value = trangThaiMoi;
                cmd.Parameters.Add("@MaTK", SqlDbType.NVarChar, 20).Value =
                    string.IsNullOrWhiteSpace(maTKThucHien) ? (object)DBNull.Value : maTKThucHien.Trim();
                cmd.Parameters.Add("@GhiChu", SqlDbType.NVarChar, 500).Value =
                    string.IsNullOrWhiteSpace(ghiChu) ? (object)DBNull.Value : ghiChu.Trim();

                cmd.ExecuteNonQuery();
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
                PhuongThucThanhToan = reader["PhuongThucThanhToan"] == DBNull.Value ? "" : reader["PhuongThucThanhToan"].ToString(),
                GhiChu = reader["GhiChu"] == DBNull.Value ? "" : reader["GhiChu"].ToString(),
                TongTien = Convert.ToDecimal(reader["TongTien"])
            };
        }
    }
}
