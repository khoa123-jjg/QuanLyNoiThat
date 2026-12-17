using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using QuanLyNoiThat.Models;

namespace QuanLyNoiThat.DataAccess
{
    /// <summary>
    /// Repository truy xuất tồn kho, lịch sử biến động tồn kho và kiểm kê điều chỉnh trên SQL Server.
    /// </summary>
    public class TonKhoSqlRepository
    {
        private const string SelectInventorySql = @"
            SELECT sp.MaSP, sp.TenSP,
                   ISNULL(dm.TenDM, N'') AS TenDM,
                   ISNULL(ncc.TenNCC, N'') AS TenNCC,
                   sp.SoLuongTon, sp.DonViTinh, sp.GiaNhap, sp.GiaBan
            FROM dbo.SanPham sp
            LEFT JOIN dbo.DanhMuc dm ON dm.MaDM = sp.MaDM
            LEFT JOIN dbo.NhaCungCap ncc ON ncc.MaNCC = sp.MaNCC";

        private const string SelectHistorySql = @"
            SELECT ls.MaLichSu, ls.MaSP, ISNULL(sp.TenSP, N'') AS TenSP,
                   ls.MaTK, ISNULL(tk.HoTen, N'Hệ thống') AS TenNguoiThucHien,
                   ls.LoaiGiaoDich, ls.SoLuongThayDoi,
                   ISNULL(ls.MaThamChieu, N'') AS MaThamChieu,
                   ls.ThoiGian, ISNULL(ls.GhiChu, N'') AS GhiChu
            FROM dbo.LichSuTonKho ls
            LEFT JOIN dbo.SanPham sp ON sp.MaSP = ls.MaSP
            LEFT JOIN dbo.TaiKhoan tk ON tk.MaTK = ls.MaTK";

        public List<TonKhoItem> GetAllInventory(string keyword = "")
        {
            List<TonKhoItem> list = new List<TonKhoItem>();

            const string sql = SelectInventorySql + @"
                WHERE sp.TrangThai = 1
                  AND (@Keyword = N'' OR sp.MaSP LIKE N'%' + @Keyword + N'%' OR sp.TenSP LIKE N'%' + @Keyword + N'%')
                ORDER BY sp.MaSP";

            using (SqlConnection conn = SqlConnectionFactory.CreateConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@Keyword", SqlDbType.NVarChar, 150).Value =
                    string.IsNullOrWhiteSpace(keyword) ? "" : keyword.Trim();

                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(MapTonKho(reader));
                    }
                }
            }

            return list;
        }

        public List<TonKhoItem> GetInventoryByWarehouse(string maKho, string keyword = "")
        {
            if (string.IsNullOrWhiteSpace(maKho) || string.Equals(maKho.Trim(), "ALL", StringComparison.OrdinalIgnoreCase))
            {
                return GetAllInventory(keyword);
            }

            List<TonKhoItem> list = new List<TonKhoItem>();

            // Lọc sản phẩm từng có giao dịch nhập/xuất tại kho được chọn
            const string sql = SelectInventorySql + @"
                WHERE sp.TrangThai = 1
                  AND (@Keyword = N'' OR sp.MaSP LIKE N'%' + @Keyword + N'%' OR sp.TenSP LIKE N'%' + @Keyword + N'%')
                  AND (
                      EXISTS (
                          SELECT 1 FROM dbo.ChiTietPhieuNhap ctpn
                          INNER JOIN dbo.PhieuNhap pn ON pn.MaPN = ctpn.MaPN
                          WHERE ctpn.MaSP = sp.MaSP AND pn.MaKho = @MaKho
                      )
                      OR EXISTS (
                          SELECT 1 FROM dbo.ChiTietPhieuXuat ctpx
                          INNER JOIN dbo.PhieuXuat px ON px.MaPX = ctpx.MaPX
                          WHERE ctpx.MaSP = sp.MaSP AND px.MaKho = @MaKho
                      )
                  )
                ORDER BY sp.MaSP";

            using (SqlConnection conn = SqlConnectionFactory.CreateConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@MaKho", SqlDbType.NVarChar, 20).Value = maKho.Trim();
                cmd.Parameters.Add("@Keyword", SqlDbType.NVarChar, 150).Value =
                    string.IsNullOrWhiteSpace(keyword) ? "" : keyword.Trim();

                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(MapTonKho(reader));
                    }
                }
            }

            return list;
        }

        public List<TonKhoItem> GetLowStockProducts(int threshold = 10)
        {
            List<TonKhoItem> list = new List<TonKhoItem>();

            const string sql = SelectInventorySql + @"
                WHERE sp.TrangThai = 1 AND sp.SoLuongTon <= @Threshold
                ORDER BY sp.SoLuongTon ASC, sp.MaSP";

            using (SqlConnection conn = SqlConnectionFactory.CreateConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@Threshold", SqlDbType.Int).Value = threshold;

                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(MapTonKho(reader));
                    }
                }
            }

            return list;
        }

        public List<LichSuTonKho> GetInventoryHistory(string loaiGiaoDich = "ALL", string keyword = "")
        {
            List<LichSuTonKho> list = new List<LichSuTonKho>();

            const string sql = SelectHistorySql + @"
                WHERE (@Loai = N'ALL' OR ls.LoaiGiaoDich = @Loai)
                  AND (@Keyword = N''
                       OR ls.MaSP LIKE N'%' + @Keyword + N'%'
                       OR sp.TenSP LIKE N'%' + @Keyword + N'%'
                       OR ls.MaThamChieu LIKE N'%' + @Keyword + N'%')
                ORDER BY ls.ThoiGian DESC, ls.MaLichSu DESC";

            using (SqlConnection conn = SqlConnectionFactory.CreateConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@Loai", SqlDbType.NVarChar, 20).Value =
                    string.IsNullOrWhiteSpace(loaiGiaoDich) ? "ALL" : loaiGiaoDich.Trim();
                cmd.Parameters.Add("@Keyword", SqlDbType.NVarChar, 150).Value =
                    string.IsNullOrWhiteSpace(keyword) ? "" : keyword.Trim();

                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(MapHistory(reader));
                    }
                }
            }

            return list;
        }

        public List<LichSuTonKho> GetInventoryHistoryByProduct(string maSP)
        {
            if (string.IsNullOrWhiteSpace(maSP))
                return new List<LichSuTonKho>();

            List<LichSuTonKho> list = new List<LichSuTonKho>();

            const string sql = SelectHistorySql + @"
                WHERE ls.MaSP = @MaSP
                ORDER BY ls.ThoiGian DESC, ls.MaLichSu DESC";

            using (SqlConnection conn = SqlConnectionFactory.CreateConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@MaSP", SqlDbType.NVarChar, 20).Value = maSP.Trim();

                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(MapHistory(reader));
                    }
                }
            }

            return list;
        }

        /// <summary>
        /// Kiểm kê và điều chỉnh tồn kho thực tế trong một SqlTransaction:
        /// cập nhật SoLuongTon và ghi LichSuTonKho (LoaiGiaoDich = 'DieuChinh').
        /// </summary>
        public void AdjustInventory(string maSP, int soLuongThucTe, string maTKThucHien, string maKho, string lyDo)
        {
            if (soLuongThucTe < 0)
                throw new ArgumentException("Số lượng thực tế sau kiểm kê không được âm.");

            using (SqlConnection conn = SqlConnectionFactory.CreateConnection())
            {
                conn.Open();
                using (SqlTransaction tran = conn.BeginTransaction())
                {
                    try
                    {
                        int soLuongHeThong;
                        using (SqlCommand cmd = new SqlCommand(
                            "SELECT SoLuongTon FROM dbo.SanPham WITH (UPDLOCK, HOLDLOCK) WHERE MaSP = @MaSP",
                            conn, tran))
                        {
                            cmd.Parameters.Add("@MaSP", SqlDbType.NVarChar, 20).Value = maSP.Trim();
                            object val = cmd.ExecuteScalar();
                            if (val == null)
                                throw new KeyNotFoundException("Không tìm thấy sản phẩm " + maSP);
                            soLuongHeThong = Convert.ToInt32(val);
                        }

                        int chenhLech = soLuongThucTe - soLuongHeThong;
                        if (chenhLech == 0)
                            throw new InvalidOperationException(
                                "Số lượng thực tế bằng số lượng hệ thống (chênh lệch = 0), không cần điều chỉnh.");

                        using (SqlCommand cmd = new SqlCommand(@"
                            UPDATE dbo.SanPham
                            SET SoLuongTon = @SoLuongThucTe,
                                NgayCapNhat = SYSDATETIME()
                            WHERE MaSP = @MaSP", conn, tran))
                        {
                            cmd.Parameters.Add("@MaSP", SqlDbType.NVarChar, 20).Value = maSP.Trim();
                            cmd.Parameters.Add("@SoLuongThucTe", SqlDbType.Int).Value = soLuongThucTe;
                            cmd.ExecuteNonQuery();
                        }

                        string ghiChu = string.IsNullOrWhiteSpace(maKho)
                            ? lyDo.Trim()
                            : string.Format("[Kiểm kê {0}] {1}", maKho.Trim(), lyDo.Trim());

                        const string insertHistory = @"
                            INSERT INTO dbo.LichSuTonKho
                            (MaSP, MaTK, LoaiGiaoDich, SoLuongThayDoi, MaThamChieu, GhiChu)
                            VALUES
                            (@MaSP, @MaTK, N'DieuChinh', @SoLuongThayDoi, @MaThamChieu, @GhiChu)";

                        using (SqlCommand cmd = new SqlCommand(insertHistory, conn, tran))
                        {
                            cmd.Parameters.Add("@MaSP", SqlDbType.NVarChar, 20).Value = maSP.Trim();
                            cmd.Parameters.Add("@MaTK", SqlDbType.NVarChar, 20).Value =
                                string.IsNullOrWhiteSpace(maTKThucHien) ? (object)DBNull.Value : maTKThucHien.Trim();
                            cmd.Parameters.Add("@SoLuongThayDoi", SqlDbType.Int).Value = chenhLech;
                            cmd.Parameters.Add("@MaThamChieu", SqlDbType.NVarChar, 20).Value =
                                string.IsNullOrWhiteSpace(maKho) ? (object)DBNull.Value : maKho.Trim();
                            cmd.Parameters.Add("@GhiChu", SqlDbType.NVarChar, 500).Value = ghiChu;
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

        private static TonKhoItem MapTonKho(SqlDataReader reader)
        {
            return new TonKhoItem
            {
                MaSP = reader["MaSP"].ToString(),
                TenSP = reader["TenSP"].ToString(),
                TenDM = reader["TenDM"].ToString(),
                TenNCC = reader["TenNCC"].ToString(),
                SoLuongTon = Convert.ToInt32(reader["SoLuongTon"]),
                DonViTinh = reader["DonViTinh"].ToString(),
                GiaNhap = Convert.ToDecimal(reader["GiaNhap"]),
                GiaBan = Convert.ToDecimal(reader["GiaBan"])
            };
        }

        private static LichSuTonKho MapHistory(SqlDataReader reader)
        {
            return new LichSuTonKho
            {
                MaLichSu = Convert.ToInt64(reader["MaLichSu"]),
                MaSP = reader["MaSP"].ToString(),
                TenSP = reader["TenSP"].ToString(),
                MaTK = reader["MaTK"] == DBNull.Value ? "" : reader["MaTK"].ToString(),
                TenNguoiThucHien = reader["TenNguoiThucHien"].ToString(),
                LoaiGiaoDich = reader["LoaiGiaoDich"].ToString(),
                SoLuongThayDoi = Convert.ToInt32(reader["SoLuongThayDoi"]),
                MaThamChieu = reader["MaThamChieu"].ToString(),
                ThoiGian = Convert.ToDateTime(reader["ThoiGian"]),
                GhiChu = reader["GhiChu"].ToString()
            };
        }
    }
}
