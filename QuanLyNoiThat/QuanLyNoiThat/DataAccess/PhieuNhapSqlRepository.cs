using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using QuanLyNoiThat.Models;

namespace QuanLyNoiThat.DataAccess
{
    /// <summary>
    /// Repository truy xuất dữ liệu Phiếu nhập kho trực tiếp trên SQL Server.
    /// </summary>
    public class PhieuNhapSqlRepository
    {
        private const string SelectSql = @"
            SELECT pn.MaPN, pn.NgayNhap, pn.MaNCC, ISNULL(ncc.TenNCC, N'') AS TenNCC,
                   pn.MaTK, ISNULL(tk.HoTen, N'') AS TenNguoiLap,
                   pn.MaKho, ISNULL(k.TenKho, N'') AS TenKho,
                   pn.TrangThai, pn.TongTien
            FROM dbo.PhieuNhap pn
            LEFT JOIN dbo.NhaCungCap ncc ON ncc.MaNCC = pn.MaNCC
            LEFT JOIN dbo.TaiKhoan tk ON tk.MaTK = pn.MaTK
            LEFT JOIN dbo.Kho k ON k.MaKho = pn.MaKho";

        public List<PhieuNhap> GetAll(string keyword = "", string trangThai = "ALL")
        {
            List<PhieuNhap> list = new List<PhieuNhap>();

            const string whereSql = @"
                WHERE (@TrangThai = N'ALL' OR pn.TrangThai = @TrangThai)
                  AND (@Keyword = N'' OR pn.MaPN LIKE N'%' + @Keyword + N'%' OR ncc.TenNCC LIKE N'%' + @Keyword + N'%')
                ORDER BY pn.NgayNhap DESC, pn.MaPN DESC";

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
                        list.Add(MapPhieuNhap(reader));
                    }
                }
            }

            return list;
        }

        public PhieuNhap GetById(string maPN)
        {
            if (string.IsNullOrWhiteSpace(maPN))
                return null;

            using (SqlConnection conn = SqlConnectionFactory.CreateConnection())
            using (SqlCommand cmd = new SqlCommand(SelectSql + " WHERE pn.MaPN = @MaPN", conn))
            {
                cmd.Parameters.Add("@MaPN", SqlDbType.NVarChar, 20).Value = maPN.Trim();
                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (!reader.Read())
                        return null;

                    PhieuNhap pn = MapPhieuNhap(reader);
                    reader.Close();
                    pn.ChiTiet = GetDetails(conn, null, pn.MaPN);
                    return pn;
                }
            }
        }

        public List<ChiTietPhieuNhap> GetDetails(string maPN)
        {
            using (SqlConnection conn = SqlConnectionFactory.CreateConnection())
            {
                conn.Open();
                return GetDetails(conn, null, maPN);
            }
        }

        private List<ChiTietPhieuNhap> GetDetails(SqlConnection conn, SqlTransaction tran, string maPN)
        {
            List<ChiTietPhieuNhap> list = new List<ChiTietPhieuNhap>();

            const string sql = @"
                SELECT ct.MaSP, ISNULL(sp.TenSP, N'') AS TenSP, ct.SoLuong, ct.DonGiaNhap, ct.ThanhTien
                FROM dbo.ChiTietPhieuNhap ct
                LEFT JOIN dbo.SanPham sp ON sp.MaSP = ct.MaSP
                WHERE ct.MaPN = @MaPN
                ORDER BY ct.MaChiTietPN";

            using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
            {
                cmd.Parameters.Add("@MaPN", SqlDbType.NVarChar, 20).Value = maPN.Trim();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new ChiTietPhieuNhap
                        {
                            MaSP = reader["MaSP"].ToString(),
                            TenSP = reader["TenSP"].ToString(),
                            SoLuong = Convert.ToInt32(reader["SoLuong"]),
                            DonGiaNhap = Convert.ToDecimal(reader["DonGiaNhap"]),
                            ThanhTien = Convert.ToDecimal(reader["ThanhTien"])
                        });
                    }
                }
            }

            return list;
        }

        public string GenerateNewMaPN()
        {
            const string sql = @"
                SELECT ISNULL(MAX(TRY_CONVERT(INT, SUBSTRING(MaPN, 3, 18))), 0)
                FROM dbo.PhieuNhap
                WHERE MaPN LIKE N'PN[0-9]%'";

            using (SqlConnection conn = SqlConnectionFactory.CreateConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                conn.Open();
                int next = Convert.ToInt32(cmd.ExecuteScalar()) + 1;
                return "PN" + next.ToString("D3");
            }
        }

        /// <summary>
        /// Lập phiếu nhập nháp (trạng thái 'Nhap'), chưa cộng tồn kho.
        /// </summary>
        public void CreateDraft(PhieuNhap pn)
        {
            using (SqlConnection conn = SqlConnectionFactory.CreateConnection())
            {
                conn.Open();
                using (SqlTransaction tran = conn.BeginTransaction())
                {
                    try
                    {
                        const string insertHeader = @"
                            INSERT INTO dbo.PhieuNhap (MaPN, NgayNhap, MaNCC, MaTK, MaKho, TongTien, TrangThai)
                            VALUES (@MaPN, @NgayNhap, @MaNCC, @MaTK, @MaKho, @TongTien, N'Nhap')";

                        using (SqlCommand cmd = new SqlCommand(insertHeader, conn, tran))
                        {
                            cmd.Parameters.Add("@MaPN", SqlDbType.NVarChar, 20).Value = pn.MaPN;
                            cmd.Parameters.Add("@NgayNhap", SqlDbType.DateTime2).Value = pn.NgayNhap;
                            cmd.Parameters.Add("@MaNCC", SqlDbType.NVarChar, 20).Value = pn.MaNCC;
                            cmd.Parameters.Add("@MaTK", SqlDbType.NVarChar, 20).Value =
                                string.IsNullOrWhiteSpace(pn.MaTK) ? (object)DBNull.Value : pn.MaTK;
                            cmd.Parameters.Add("@MaKho", SqlDbType.NVarChar, 20).Value =
                                string.IsNullOrWhiteSpace(pn.MaKho) ? (object)DBNull.Value : pn.MaKho;

                            SqlParameter tongParam = cmd.Parameters.Add("@TongTien", SqlDbType.Decimal);
                            tongParam.Precision = 18;
                            tongParam.Scale = 2;
                            tongParam.Value = pn.TongTien;

                            cmd.ExecuteNonQuery();
                        }

                        InsertDetails(conn, tran, pn.MaPN, pn.ChiTiet);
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
        /// Cập nhật phiếu nhập đang ở trạng thái 'Nhap' (chưa cộng tồn kho).
        /// </summary>
        public void UpdateDraft(PhieuNhap pn)
        {
            using (SqlConnection conn = SqlConnectionFactory.CreateConnection())
            {
                conn.Open();
                using (SqlTransaction tran = conn.BeginTransaction())
                {
                    try
                    {
                        string currentStatus = LockAndGetStatus(conn, tran, pn.MaPN);
                        if (currentStatus != "Nhap")
                        {
                            throw new InvalidOperationException(
                                "Chỉ được sửa phiếu nhập đang ở trạng thái 'Nhap'. Trạng thái hiện tại: " + currentStatus);
                        }

                        const string updateHeader = @"
                            UPDATE dbo.PhieuNhap
                            SET MaNCC = @MaNCC, MaKho = @MaKho, MaTK = @MaTK, TongTien = @TongTien
                            WHERE MaPN = @MaPN AND TrangThai = N'Nhap'";

                        using (SqlCommand cmd = new SqlCommand(updateHeader, conn, tran))
                        {
                            cmd.Parameters.Add("@MaPN", SqlDbType.NVarChar, 20).Value = pn.MaPN;
                            cmd.Parameters.Add("@MaNCC", SqlDbType.NVarChar, 20).Value = pn.MaNCC;
                            cmd.Parameters.Add("@MaKho", SqlDbType.NVarChar, 20).Value =
                                string.IsNullOrWhiteSpace(pn.MaKho) ? (object)DBNull.Value : pn.MaKho;
                            cmd.Parameters.Add("@MaTK", SqlDbType.NVarChar, 20).Value =
                                string.IsNullOrWhiteSpace(pn.MaTK) ? (object)DBNull.Value : pn.MaTK;

                            SqlParameter tongParam = cmd.Parameters.Add("@TongTien", SqlDbType.Decimal);
                            tongParam.Precision = 18;
                            tongParam.Scale = 2;
                            tongParam.Value = pn.TongTien;

                            if (cmd.ExecuteNonQuery() == 0)
                                throw new InvalidOperationException("Không thể cập nhật phiếu nhập.");
                        }

                        using (SqlCommand delCmd = new SqlCommand("DELETE FROM dbo.ChiTietPhieuNhap WHERE MaPN = @MaPN", conn, tran))
                        {
                            delCmd.Parameters.Add("@MaPN", SqlDbType.NVarChar, 20).Value = pn.MaPN;
                            delCmd.ExecuteNonQuery();
                        }

                        InsertDetails(conn, tran, pn.MaPN, pn.ChiTiet);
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
        /// Xác nhận hoàn tất phiếu nhập ('Nhap' -> 'HoanThanh'):
        /// cộng tồn kho, ghi LichSuTonKho (LoaiGiaoDich = 'Nhap') trong cùng một SqlTransaction.
        /// </summary>
        public void CompleteReceipt(string maPN, string maTKThucHien)
        {
            using (SqlConnection conn = SqlConnectionFactory.CreateConnection())
            {
                conn.Open();
                using (SqlTransaction tran = conn.BeginTransaction())
                {
                    try
                    {
                        string currentStatus = LockAndGetStatus(conn, tran, maPN);
                        if (currentStatus != "Nhap")
                        {
                            throw new InvalidOperationException(
                                "Chỉ xác nhận hoàn tất được phiếu ở trạng thái 'Nhap'. Trạng thái hiện tại: " + currentStatus);
                        }

                        List<ChiTietPhieuNhap> details = GetDetails(conn, tran, maPN);
                        if (details.Count == 0)
                        {
                            throw new InvalidOperationException("Phiếu nhập chưa có chi tiết sản phẩm.");
                        }

                        foreach (ChiTietPhieuNhap ct in details)
                        {
                            const string updateStock = @"
                                UPDATE dbo.SanPham
                                SET SoLuongTon = SoLuongTon + @SoLuong,
                                    GiaNhap = @DonGiaNhap,
                                    NgayCapNhat = SYSDATETIME()
                                WHERE MaSP = @MaSP";

                            using (SqlCommand cmd = new SqlCommand(updateStock, conn, tran))
                            {
                                cmd.Parameters.Add("@MaSP", SqlDbType.NVarChar, 20).Value = ct.MaSP;
                                cmd.Parameters.Add("@SoLuong", SqlDbType.Int).Value = ct.SoLuong;

                                SqlParameter priceParam = cmd.Parameters.Add("@DonGiaNhap", SqlDbType.Decimal);
                                priceParam.Precision = 18;
                                priceParam.Scale = 2;
                                priceParam.Value = ct.DonGiaNhap;

                                if (cmd.ExecuteNonQuery() == 0)
                                    throw new KeyNotFoundException("Không tìm thấy sản phẩm " + ct.MaSP + " trong kho.");
                            }

                            const string insertHistory = @"
                                INSERT INTO dbo.LichSuTonKho
                                (MaSP, MaTK, LoaiGiaoDich, SoLuongThayDoi, MaThamChieu, GhiChu)
                                VALUES
                                (@MaSP, @MaTK, N'Nhap', @SoLuongThayDoi, @MaThamChieu, @GhiChu)";

                            using (SqlCommand cmd = new SqlCommand(insertHistory, conn, tran))
                            {
                                cmd.Parameters.Add("@MaSP", SqlDbType.NVarChar, 20).Value = ct.MaSP;
                                cmd.Parameters.Add("@MaTK", SqlDbType.NVarChar, 20).Value =
                                    string.IsNullOrWhiteSpace(maTKThucHien) ? (object)DBNull.Value : maTKThucHien.Trim();
                                cmd.Parameters.Add("@SoLuongThayDoi", SqlDbType.Int).Value = ct.SoLuong;
                                cmd.Parameters.Add("@MaThamChieu", SqlDbType.NVarChar, 20).Value = maPN.Trim();
                                cmd.Parameters.Add("@GhiChu", SqlDbType.NVarChar, 500).Value =
                                    "Nhập kho theo phiếu " + maPN.Trim();
                                cmd.ExecuteNonQuery();
                            }
                        }

                        const string updateHeader = @"
                            UPDATE dbo.PhieuNhap
                            SET TrangThai = N'HoanThanh',
                                MaTK = COALESCE(@MaTK, MaTK)
                            WHERE MaPN = @MaPN AND TrangThai = N'Nhap'";

                        using (SqlCommand cmd = new SqlCommand(updateHeader, conn, tran))
                        {
                            cmd.Parameters.Add("@MaPN", SqlDbType.NVarChar, 20).Value = maPN.Trim();
                            cmd.Parameters.Add("@MaTK", SqlDbType.NVarChar, 20).Value =
                                string.IsNullOrWhiteSpace(maTKThucHien) ? (object)DBNull.Value : maTKThucHien.Trim();

                            if (cmd.ExecuteNonQuery() == 0)
                                throw new InvalidOperationException("Không thể cập nhật trạng thái phiếu nhập.");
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
        /// Hủy phiếu nhập chưa hoàn tất ('Nhap' -> 'Huy'). Không thay đổi tồn kho.
        /// </summary>
        public void CancelReceipt(string maPN)
        {
            using (SqlConnection conn = SqlConnectionFactory.CreateConnection())
            {
                conn.Open();
                using (SqlTransaction tran = conn.BeginTransaction())
                {
                    try
                    {
                        string currentStatus = LockAndGetStatus(conn, tran, maPN);
                        if (currentStatus != "Nhap")
                        {
                            throw new InvalidOperationException(
                                "Chỉ được hủy phiếu nhập đang ở trạng thái 'Nhap'. Trạng thái hiện tại: " + currentStatus);
                        }

                        const string sql = "UPDATE dbo.PhieuNhap SET TrangThai = N'Huy' WHERE MaPN = @MaPN AND TrangThai = N'Nhap'";
                        using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
                        {
                            cmd.Parameters.Add("@MaPN", SqlDbType.NVarChar, 20).Value = maPN.Trim();
                            if (cmd.ExecuteNonQuery() == 0)
                                throw new InvalidOperationException("Không thể hủy phiếu nhập.");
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

        private static string LockAndGetStatus(SqlConnection conn, SqlTransaction tran, string maPN)
        {
            const string sql = "SELECT TrangThai FROM dbo.PhieuNhap WITH (UPDLOCK, HOLDLOCK) WHERE MaPN = @MaPN";
            using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
            {
                cmd.Parameters.Add("@MaPN", SqlDbType.NVarChar, 20).Value = maPN.Trim();
                object val = cmd.ExecuteScalar();
                if (val == null)
                    throw new KeyNotFoundException("Không tìm thấy phiếu nhập " + maPN);
                return val.ToString();
            }
        }

        private static void InsertDetails(SqlConnection conn, SqlTransaction tran, string maPN, List<ChiTietPhieuNhap> details)
        {
            const string insertDetail = @"
                INSERT INTO dbo.ChiTietPhieuNhap (MaPN, MaSP, SoLuong, DonGiaNhap)
                VALUES (@MaPN, @MaSP, @SoLuong, @DonGiaNhap)";

            foreach (ChiTietPhieuNhap ct in details)
            {
                using (SqlCommand cmd = new SqlCommand(insertDetail, conn, tran))
                {
                    cmd.Parameters.Add("@MaPN", SqlDbType.NVarChar, 20).Value = maPN;
                    cmd.Parameters.Add("@MaSP", SqlDbType.NVarChar, 20).Value = ct.MaSP;
                    cmd.Parameters.Add("@SoLuong", SqlDbType.Int).Value = ct.SoLuong;

                    SqlParameter price = cmd.Parameters.Add("@DonGiaNhap", SqlDbType.Decimal);
                    price.Precision = 18;
                    price.Scale = 2;
                    price.Value = ct.DonGiaNhap;

                    cmd.ExecuteNonQuery();
                }
            }
        }

        private static PhieuNhap MapPhieuNhap(SqlDataReader reader)
        {
            return new PhieuNhap
            {
                MaPN = reader["MaPN"].ToString(),
                NgayNhap = Convert.ToDateTime(reader["NgayNhap"]),
                MaNCC = reader["MaNCC"].ToString(),
                TenNCC = reader["TenNCC"].ToString(),
                MaTK = reader["MaTK"] == DBNull.Value ? "" : reader["MaTK"].ToString(),
                TenNguoiLap = reader["TenNguoiLap"].ToString(),
                MaKho = reader["MaKho"] == DBNull.Value ? "" : reader["MaKho"].ToString(),
                TenKho = reader["TenKho"].ToString(),
                TrangThai = reader["TrangThai"].ToString(),
                TongTien = Convert.ToDecimal(reader["TongTien"])
            };
        }
    }
}
