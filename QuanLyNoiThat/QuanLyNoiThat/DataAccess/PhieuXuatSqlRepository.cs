using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using QuanLyNoiThat.Models;

namespace QuanLyNoiThat.DataAccess
{
    /// <summary>
    /// Repository truy xuất dữ liệu Phiếu xuất kho trên SQL Server.
    /// </summary>
    public class PhieuXuatSqlRepository
    {
        private const string SelectSql = @"
            SELECT px.MaPX, px.NgayXuat, px.MaDH,
                   px.MaKho, ISNULL(k.TenKho, N'') AS TenKho,
                   px.MaTK, ISNULL(tk.HoTen, N'') AS TenNguoiLap,
                   px.TrangThai
            FROM dbo.PhieuXuat px
            LEFT JOIN dbo.Kho k ON k.MaKho = px.MaKho
            LEFT JOIN dbo.TaiKhoan tk ON tk.MaTK = px.MaTK";

        public List<PhieuXuat> GetAll(string keyword = "", string trangThai = "ALL")
        {
            List<PhieuXuat> list = new List<PhieuXuat>();

            const string whereSql = @"
                WHERE (@TrangThai = N'ALL' OR px.TrangThai = @TrangThai)
                  AND (@Keyword = N'' OR px.MaPX LIKE N'%' + @Keyword + N'%' OR px.MaDH LIKE N'%' + @Keyword + N'%')
                ORDER BY px.NgayXuat DESC, px.MaPX DESC";

            using (SqlConnection conn = SqlConnectionFactory.CreateConnection())
            using (SqlCommand cmd = new SqlCommand(SelectSql + whereSql, conn))
            {
                cmd.Parameters.Add("@TrangThai", SqlDbType.NVarChar, 20).Value =
                    string.IsNullOrWhiteSpace(trangThai) ? "ALL" : trangThai.Trim();
                cmd.Parameters.Add("@Keyword", SqlDbType.NVarChar, 100).Value =
                    string.IsNullOrWhiteSpace(keyword) ? "" : keyword.Trim();

                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(MapPhieuXuat(reader));
                    }
                }
            }

            return list;
        }

        public PhieuXuat GetById(string maPX)
        {
            if (string.IsNullOrWhiteSpace(maPX))
                return null;

            using (SqlConnection conn = SqlConnectionFactory.CreateConnection())
            using (SqlCommand cmd = new SqlCommand(SelectSql + " WHERE px.MaPX = @MaPX", conn))
            {
                cmd.Parameters.Add("@MaPX", SqlDbType.NVarChar, 20).Value = maPX.Trim();
                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (!reader.Read())
                        return null;

                    PhieuXuat px = MapPhieuXuat(reader);
                    reader.Close();
                    px.ChiTiet = GetDetails(conn, null, px.MaPX);
                    return px;
                }
            }
        }

        public List<ChiTietPhieuXuat> GetDetails(string maPX)
        {
            using (SqlConnection conn = SqlConnectionFactory.CreateConnection())
            {
                conn.Open();
                return GetDetails(conn, null, maPX);
            }
        }

        private List<ChiTietPhieuXuat> GetDetails(SqlConnection conn, SqlTransaction tran, string maPX)
        {
            List<ChiTietPhieuXuat> list = new List<ChiTietPhieuXuat>();

            const string sql = @"
                SELECT ct.MaSP, ISNULL(sp.TenSP, N'') AS TenSP, ct.SoLuong
                FROM dbo.ChiTietPhieuXuat ct
                LEFT JOIN dbo.SanPham sp ON sp.MaSP = ct.MaSP
                WHERE ct.MaPX = @MaPX
                ORDER BY ct.MaChiTietPX";

            using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
            {
                cmd.Parameters.Add("@MaPX", SqlDbType.NVarChar, 20).Value = maPX.Trim();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new ChiTietPhieuXuat
                        {
                            MaSP = reader["MaSP"].ToString(),
                            TenSP = reader["TenSP"].ToString(),
                            SoLuong = Convert.ToInt32(reader["SoLuong"])
                        });
                    }
                }
            }

            return list;
        }

        public string GenerateNewMaPX()
        {
            const string sql = @"
                SELECT ISNULL(MAX(TRY_CONVERT(INT, SUBSTRING(MaPX, 3, 18))), 0)
                FROM dbo.PhieuXuat
                WHERE MaPX LIKE N'PX[0-9]%'";

            using (SqlConnection conn = SqlConnectionFactory.CreateConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                conn.Open();
                int next = Convert.ToInt32(cmd.ExecuteScalar()) + 1;
                return "PX" + next.ToString("D3");
            }
        }

        /// <summary>
        /// Bước 2: Nhân viên kho tiếp nhận đơn hàng (DaXacNhan -> DangChuanBi), chưa trừ tồn kho.
        /// </summary>
        public void ReceiveOrderForPrep(string maDH, string maTKThucHien)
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
                            "SELECT TrangThai FROM dbo.DonHang WITH (UPDLOCK, HOLDLOCK) WHERE MaDH = @MaDH",
                            conn, tran))
                        {
                            cmd.Parameters.Add("@MaDH", SqlDbType.NVarChar, 20).Value = maDH.Trim();
                            object val = cmd.ExecuteScalar();
                            if (val == null)
                                throw new KeyNotFoundException("Không tìm thấy đơn hàng " + maDH);
                            currentStatus = val.ToString();
                        }

                        if (currentStatus != "DaXacNhan")
                            throw new InvalidOperationException(
                                "Chỉ tiếp nhận được đơn hàng đang ở trạng thái DaXacNhan. Hiện tại: " + currentStatus);

                        using (SqlCommand cmd = new SqlCommand(@"
                            UPDATE dbo.DonHang
                            SET TrangThai = N'DangChuanBi'
                            WHERE MaDH = @MaDH AND TrangThai = N'DaXacNhan'", conn, tran))
                        {
                            cmd.Parameters.Add("@MaDH", SqlDbType.NVarChar, 20).Value = maDH.Trim();
                            if (cmd.ExecuteNonQuery() == 0)
                                throw new InvalidOperationException("Không thể tiếp nhận đơn hàng.");
                        }

                        InsertOrderHistory(conn, tran, maDH.Trim(), "DaXacNhan", "DangChuanBi",
                            maTKThucHien, "Nhân viên kho tiếp nhận chuẩn bị hàng");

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
        /// Bước 3: Lập phiếu xuất gắn với đơn hàng (trạng thái 'Lap'), lấy chi tiết từ ChiTietDonHang, chưa trừ tồn kho.
        /// </summary>
        public string CreateExportDraft(string maDH, string maKho, string maTKThucHien)
        {
            using (SqlConnection conn = SqlConnectionFactory.CreateConnection())
            {
                conn.Open();
                using (SqlTransaction tran = conn.BeginTransaction())
                {
                    try
                    {
                        string orderStatus;
                        using (SqlCommand cmd = new SqlCommand(
                            "SELECT TrangThai FROM dbo.DonHang WITH (UPDLOCK, HOLDLOCK) WHERE MaDH = @MaDH",
                            conn, tran))
                        {
                            cmd.Parameters.Add("@MaDH", SqlDbType.NVarChar, 20).Value = maDH.Trim();
                            object val = cmd.ExecuteScalar();
                            if (val == null)
                                throw new KeyNotFoundException("Không tìm thấy đơn hàng " + maDH);
                            orderStatus = val.ToString();
                        }

                        if (orderStatus != "DaXacNhan" && orderStatus != "DangChuanBi")
                            throw new InvalidOperationException(
                                "Chỉ được lập phiếu xuất cho đơn ở trạng thái DaXacNhan hoặc DangChuanBi. Hiện tại: " + orderStatus);

                        // Chặn lập trùng phiếu xuất đang mở hoặc đã hoàn thành cho cùng một đơn hàng
                        using (SqlCommand cmd = new SqlCommand(@"
                            SELECT COUNT(*)
                            FROM dbo.PhieuXuat WITH (UPDLOCK, HOLDLOCK)
                            WHERE MaDH = @MaDH AND TrangThai IN (N'Lap', N'HoanThanh')", conn, tran))
                        {
                            cmd.Parameters.Add("@MaDH", SqlDbType.NVarChar, 20).Value = maDH.Trim();
                            if (Convert.ToInt32(cmd.ExecuteScalar()) > 0)
                                throw new InvalidOperationException(
                                    "Đơn hàng " + maDH + " đã có phiếu xuất đang lập hoặc đã hoàn thành.");
                        }

                        List<ChiTietPhieuXuat> orderDetails = new List<ChiTietPhieuXuat>();
                        using (SqlCommand cmd = new SqlCommand(
                            "SELECT MaSP, SoLuong FROM dbo.ChiTietDonHang WHERE MaDH = @MaDH", conn, tran))
                        {
                            cmd.Parameters.Add("@MaDH", SqlDbType.NVarChar, 20).Value = maDH.Trim();
                            using (SqlDataReader reader = cmd.ExecuteReader())
                            {
                                while (reader.Read())
                                {
                                    orderDetails.Add(new ChiTietPhieuXuat
                                    {
                                        MaSP = reader["MaSP"].ToString(),
                                        SoLuong = Convert.ToInt32(reader["SoLuong"])
                                    });
                                }
                            }
                        }

                        if (orderDetails.Count == 0)
                            throw new InvalidOperationException("Đơn hàng " + maDH + " không có chi tiết sản phẩm.");

                        string newMaPX;
                        using (SqlCommand cmd = new SqlCommand(
                            "SELECT ISNULL(MAX(TRY_CONVERT(INT, SUBSTRING(MaPX, 3, 18))), 0) FROM dbo.PhieuXuat WITH (UPDLOCK, HOLDLOCK) WHERE MaPX LIKE N'PX[0-9]%'",
                            conn, tran))
                        {
                            int next = Convert.ToInt32(cmd.ExecuteScalar()) + 1;
                            newMaPX = "PX" + next.ToString("D3");
                        }

                        using (SqlCommand cmd = new SqlCommand(@"
                            INSERT INTO dbo.PhieuXuat (MaPX, NgayXuat, MaDH, MaKho, MaTK, TrangThai)
                            VALUES (@MaPX, @NgayXuat, @MaDH, @MaKho, @MaTK, N'Lap')", conn, tran))
                        {
                            cmd.Parameters.Add("@MaPX", SqlDbType.NVarChar, 20).Value = newMaPX;
                            cmd.Parameters.Add("@NgayXuat", SqlDbType.DateTime2).Value = DateTime.Now;
                            cmd.Parameters.Add("@MaDH", SqlDbType.NVarChar, 20).Value = maDH.Trim();
                            cmd.Parameters.Add("@MaKho", SqlDbType.NVarChar, 20).Value =
                                string.IsNullOrWhiteSpace(maKho) ? (object)DBNull.Value : maKho.Trim();
                            cmd.Parameters.Add("@MaTK", SqlDbType.NVarChar, 20).Value =
                                string.IsNullOrWhiteSpace(maTKThucHien) ? (object)DBNull.Value : maTKThucHien.Trim();
                            cmd.ExecuteNonQuery();
                        }

                        const string insertDetail = @"
                            INSERT INTO dbo.ChiTietPhieuXuat (MaPX, MaSP, SoLuong)
                            VALUES (@MaPX, @MaSP, @SoLuong)";

                        foreach (ChiTietPhieuXuat ct in orderDetails)
                        {
                            using (SqlCommand cmd = new SqlCommand(insertDetail, conn, tran))
                            {
                                cmd.Parameters.Add("@MaPX", SqlDbType.NVarChar, 20).Value = newMaPX;
                                cmd.Parameters.Add("@MaSP", SqlDbType.NVarChar, 20).Value = ct.MaSP;
                                cmd.Parameters.Add("@SoLuong", SqlDbType.Int).Value = ct.SoLuong;
                                cmd.ExecuteNonQuery();
                            }
                        }

                        tran.Commit();
                        return newMaPX;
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
        /// Bước 4: Xác nhận hoàn tất phiếu xuất ('Lap' -> 'HoanThanh'):
        /// khóa phiếu xuất chống xác nhận đồng thời, kiểm tra tồn kho, trừ tồn kho,
        /// ghi LichSuTonKho ('Xuat'), chuyển đơn hàng -> 'DaXuatKho' và ghi LichSuTrangThaiDonHang trong cùng Transaction.
        /// </summary>
        public void CompleteExport(string maPX, string maTKThucHien)
        {
            using (SqlConnection conn = SqlConnectionFactory.CreateConnection())
            {
                conn.Open();
                using (SqlTransaction tran = conn.BeginTransaction())
                {
                    try
                    {
                        string currentExportStatus;
                        string maDH = "";

                        using (SqlCommand cmd = new SqlCommand(
                            "SELECT TrangThai, MaDH FROM dbo.PhieuXuat WITH (UPDLOCK, HOLDLOCK) WHERE MaPX = @MaPX",
                            conn, tran))
                        {
                            cmd.Parameters.Add("@MaPX", SqlDbType.NVarChar, 20).Value = maPX.Trim();
                            using (SqlDataReader reader = cmd.ExecuteReader())
                            {
                                if (!reader.Read())
                                    throw new KeyNotFoundException("Không tìm thấy phiếu xuất " + maPX);

                                currentExportStatus = reader["TrangThai"].ToString();
                                maDH = reader["MaDH"] == DBNull.Value ? "" : reader["MaDH"].ToString();
                            }
                        }

                        if (currentExportStatus != "Lap")
                            throw new InvalidOperationException(
                                "Chỉ xác nhận được phiếu xuất đang ở trạng thái 'Lap'. Hiện tại: " + currentExportStatus);

                        if (string.IsNullOrWhiteSpace(maDH))
                            throw new InvalidOperationException("Phiếu xuất chưa liên kết với đơn hàng.");

                        string currentOrderStatus;
                        using (SqlCommand cmd = new SqlCommand(
                            "SELECT TrangThai FROM dbo.DonHang WITH (UPDLOCK, HOLDLOCK) WHERE MaDH = @MaDH",
                            conn, tran))
                        {
                            cmd.Parameters.Add("@MaDH", SqlDbType.NVarChar, 20).Value = maDH;
                            object val = cmd.ExecuteScalar();
                            if (val == null)
                                throw new KeyNotFoundException("Không tìm thấy đơn hàng liên kết " + maDH);
                            currentOrderStatus = val.ToString();
                        }

                        if (currentOrderStatus != "DaXacNhan" && currentOrderStatus != "DangChuanBi")
                            throw new InvalidOperationException(
                                "Đơn hàng " + maDH + " không ở trạng thái hợp lệ để xuất kho (Hiện tại: " + currentOrderStatus + ").");

                        using (SqlCommand cmd = new SqlCommand(@"
                            SELECT COUNT(*)
                            FROM dbo.PhieuXuat WITH (UPDLOCK, HOLDLOCK)
                            WHERE MaDH = @MaDH AND TrangThai = N'HoanThanh' AND MaPX <> @MaPX", conn, tran))
                        {
                            cmd.Parameters.Add("@MaDH", SqlDbType.NVarChar, 20).Value = maDH;
                            cmd.Parameters.Add("@MaPX", SqlDbType.NVarChar, 20).Value = maPX.Trim();
                            if (Convert.ToInt32(cmd.ExecuteScalar()) > 0)
                                throw new InvalidOperationException(
                                    "Đơn hàng " + maDH + " đã có phiếu xuất hoàn thành trước đó.");
                        }

                        List<ChiTietPhieuXuat> details = GetDetails(conn, tran, maPX);
                        if (details.Count == 0)
                            throw new InvalidOperationException("Phiếu xuất chưa có chi tiết sản phẩm.");

                        foreach (ChiTietPhieuXuat ct in details)
                        {
                            const string updateStock = @"
                                UPDATE dbo.SanPham
                                SET SoLuongTon = SoLuongTon - @SoLuong,
                                    NgayCapNhat = SYSDATETIME()
                                WHERE MaSP = @MaSP AND SoLuongTon >= @SoLuong";

                            using (SqlCommand cmd = new SqlCommand(updateStock, conn, tran))
                            {
                                cmd.Parameters.Add("@MaSP", SqlDbType.NVarChar, 20).Value = ct.MaSP;
                                cmd.Parameters.Add("@SoLuong", SqlDbType.Int).Value = ct.SoLuong;

                                if (cmd.ExecuteNonQuery() == 0)
                                    throw new InvalidOperationException(
                                        "Sản phẩm '" + ct.TenSP + "' (" + ct.MaSP + ") không tồn tại hoặc không đủ tồn kho để xuất " + ct.SoLuong + ".");
                            }

                            const string insertStockHistory = @"
                                INSERT INTO dbo.LichSuTonKho
                                (MaSP, MaTK, LoaiGiaoDich, SoLuongThayDoi, MaThamChieu, GhiChu)
                                VALUES
                                (@MaSP, @MaTK, N'Xuat', @SoLuongThayDoi, @MaThamChieu, @GhiChu)";

                            using (SqlCommand cmd = new SqlCommand(insertStockHistory, conn, tran))
                            {
                                cmd.Parameters.Add("@MaSP", SqlDbType.NVarChar, 20).Value = ct.MaSP;
                                cmd.Parameters.Add("@MaTK", SqlDbType.NVarChar, 20).Value =
                                    string.IsNullOrWhiteSpace(maTKThucHien) ? (object)DBNull.Value : maTKThucHien.Trim();
                                cmd.Parameters.Add("@SoLuongThayDoi", SqlDbType.Int).Value = -ct.SoLuong;
                                cmd.Parameters.Add("@MaThamChieu", SqlDbType.NVarChar, 20).Value = maPX.Trim();
                                cmd.Parameters.Add("@GhiChu", SqlDbType.NVarChar, 500).Value =
                                    "Xuất kho theo phiếu " + maPX.Trim() + " (Đơn " + maDH + ")";
                                cmd.ExecuteNonQuery();
                            }
                        }

                        using (SqlCommand cmd = new SqlCommand(@"
                            UPDATE dbo.PhieuXuat
                            SET TrangThai = N'HoanThanh',
                                MaTK = COALESCE(@MaTK, MaTK)
                            WHERE MaPX = @MaPX AND TrangThai = N'Lap'", conn, tran))
                        {
                            cmd.Parameters.Add("@MaPX", SqlDbType.NVarChar, 20).Value = maPX.Trim();
                            cmd.Parameters.Add("@MaTK", SqlDbType.NVarChar, 20).Value =
                                string.IsNullOrWhiteSpace(maTKThucHien) ? (object)DBNull.Value : maTKThucHien.Trim();

                            if (cmd.ExecuteNonQuery() == 0)
                                throw new InvalidOperationException("Không thể cập nhật trạng thái phiếu xuất.");
                        }

                        using (SqlCommand cmd = new SqlCommand(@"
                            UPDATE dbo.DonHang
                            SET TrangThai = N'DaXuatKho'
                            WHERE MaDH = @MaDH AND TrangThai IN (N'DaXacNhan', N'DangChuanBi')", conn, tran))
                        {
                            cmd.Parameters.Add("@MaDH", SqlDbType.NVarChar, 20).Value = maDH;
                            if (cmd.ExecuteNonQuery() == 0)
                                throw new InvalidOperationException("Không thể cập nhật trạng thái đơn hàng sang DaXuatKho.");
                        }

                        InsertOrderHistory(conn, tran, maDH, currentOrderStatus, "DaXuatKho",
                            maTKThucHien, "Hoàn tất xuất kho theo phiếu " + maPX.Trim());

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

        private static void InsertOrderHistory(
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
                cmd.Parameters.Add("@TrangThaiCu", SqlDbType.NVarChar, 30).Value = trangThaiCu;
                cmd.Parameters.Add("@TrangThaiMoi", SqlDbType.NVarChar, 30).Value = trangThaiMoi;
                cmd.Parameters.Add("@MaTK", SqlDbType.NVarChar, 20).Value =
                    string.IsNullOrWhiteSpace(maTKThucHien) ? (object)DBNull.Value : maTKThucHien.Trim();
                cmd.Parameters.Add("@GhiChu", SqlDbType.NVarChar, 500).Value = ghiChu;
                cmd.ExecuteNonQuery();
            }
        }

        private static PhieuXuat MapPhieuXuat(SqlDataReader reader)
        {
            return new PhieuXuat
            {
                MaPX = reader["MaPX"].ToString(),
                NgayXuat = Convert.ToDateTime(reader["NgayXuat"]),
                MaDH = reader["MaDH"] == DBNull.Value ? "" : reader["MaDH"].ToString(),
                MaKho = reader["MaKho"] == DBNull.Value ? "" : reader["MaKho"].ToString(),
                TenKho = reader["TenKho"].ToString(),
                MaTK = reader["MaTK"] == DBNull.Value ? "" : reader["MaTK"].ToString(),
                TenNguoiLap = reader["TenNguoiLap"].ToString(),
                TrangThai = reader["TrangThai"].ToString()
            };
        }
    }
}
