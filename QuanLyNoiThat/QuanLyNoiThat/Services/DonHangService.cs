using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using QuanLyNoiThat.DataAccess;
using QuanLyNoiThat.Models;

namespace QuanLyNoiThat.Services
{
    /// <summary>
    /// Xử lý nghiệp vụ đơn hàng và cập nhật tồn kho an toàn trên XML.
    /// </summary>
    public class DonHangService
    {
        public const string TrangThaiChoXacNhan = "CHO_XAC_NHAN";
        public const string TrangThaiDaXacNhan = "DA_XAC_NHAN";
        public const string TrangThaiDaHuy = "DA_HUY";

        private readonly DonHangRepository _donHangRepo = new DonHangRepository();
        private readonly SanPhamRepository _sanPhamRepo = new SanPhamRepository();
        private readonly XmlXPathHelper _xpathHelper = new XmlXPathHelper();

        public List<DonHang> GetAll()
        {
            return _donHangRepo.GetAll();
        }

        public DonHang GetById(string maDH)
        {
            return _donHangRepo.GetById(maDH);
        }

        /// <summary>
        /// Tìm đơn hàng theo mã bằng XPath.
        /// </summary>
        public DonHang TimTheoMaBangXPath(string maDH)
        {
            return _xpathHelper.TimDonHangTheoMa(maDH);
        }

        /// <summary>
        /// Lọc đơn hàng theo trạng thái bằng XPath.
        /// </summary>
        public List<DonHang> LocTheoTrangThaiBangXPath(string trangThai)
        {
            return _xpathHelper.LocDonHangTheoTrangThai(trangThai);
        }

        /// <summary>
        /// Lấy danh sách chi tiết đơn hàng bằng XPath.
        /// </summary>
        public List<ChiTietDonHang> LayChiTietBangXPath(string maDH)
        {
            return _xpathHelper.LayChiTietDonHang(maDH);
        }

        public string GenerateNewMaDH()
        {
            return _donHangRepo.GenerateNewMaDH();
        }

        /// <summary>
        /// Tạo đơn hàng mới ở trạng thái CHO_XAC_NHAN.
        /// Kiểm tra thông tin bắt buộc, tính lại thành tiền/tổng tiền và kiểm tra tồn kho thực tế.
        /// </summary>
        public void TaoDonHang(DonHang donHang)
        {
            if (donHang == null)
            {
                throw new ArgumentNullException("donHang", "Thông tin đơn hàng không được rỗng.");
            }
            if (string.IsNullOrWhiteSpace(donHang.TenKhachHang))
            {
                throw new ArgumentException("Vui lòng nhập tên khách hàng / người nhận.");
            }
            if (string.IsNullOrWhiteSpace(donHang.SoDienThoai))
            {
                throw new ArgumentException("Vui lòng nhập số điện thoại người nhận.");
            }
            if (string.IsNullOrWhiteSpace(donHang.DiaChiGiao))
            {
                throw new ArgumentException("Vui lòng nhập địa chỉ giao hàng.");
            }
            if (donHang.ChiTiet == null || donHang.ChiTiet.Count == 0)
            {
                throw new ArgumentException("Đơn hàng phải có ít nhất một sản phẩm.");
            }

            if (string.IsNullOrWhiteSpace(donHang.MaDH))
            {
                donHang.MaDH = _donHangRepo.GenerateNewMaDH();
            }

            List<SanPham> sanPhams = _sanPhamRepo.GetAll();
            HashSet<string> maDaCo = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            decimal tongTien = 0m;

            foreach (ChiTietDonHang ct in donHang.ChiTiet)
            {
                if (string.IsNullOrWhiteSpace(ct.MaSP))
                {
                    throw new ArgumentException("Chi tiết đơn hàng thiếu mã sản phẩm.");
                }
                if (!maDaCo.Add(ct.MaSP.Trim()))
                {
                    throw new InvalidOperationException(
                        string.Format("Sản phẩm '{0}' bị trùng dòng trong đơn hàng.", ct.MaSP));
                }
                if (ct.SoLuong <= 0)
                {
                    throw new ArgumentException(
                        string.Format("Số lượng mua của sản phẩm '{0}' phải lớn hơn 0.", ct.MaSP));
                }

                SanPham sp = sanPhams.FirstOrDefault(x =>
                    string.Equals(x.MaSP, ct.MaSP.Trim(), StringComparison.OrdinalIgnoreCase));
                if (sp == null)
                {
                    throw new KeyNotFoundException(
                        string.Format("Sản phẩm '{0}' không tồn tại trong kho.", ct.MaSP));
                }
                if (ct.SoLuong > sp.SoLuongTon)
                {
                    throw new InvalidOperationException(
                        string.Format("Sản phẩm '{0}' ({1}) không đủ tồn kho. Hiện có: {2}.",
                            sp.TenSP, sp.MaSP, sp.SoLuongTon));
                }

                ct.TenSP = sp.TenSP;
                ct.DonGiaBan = sp.GiaBan;
                ct.ThanhTien = ct.SoLuong * ct.DonGiaBan;
                tongTien += ct.ThanhTien;
            }

            donHang.TongTien = tongTien;
            donHang.TrangThai = TrangThaiChoXacNhan;
            if (donHang.NgayDat == default(DateTime))
            {
                donHang.NgayDat = DateTime.Now;
            }

            _donHangRepo.Add(donHang);
        }

        /// <summary>
        /// Xác nhận đơn hàng: kiểm tra trạng thái chống trừ kho nhiều lần, kiểm tra tồn kho mới nhất,
        /// trừ tồn kho và cập nhật trạng thái thành DA_XAC_NHAN với cơ chế sao lưu/khôi phục khi lỗi.
        /// </summary>
        public void XacNhanDonHang(string maDH)
        {
            if (string.IsNullOrWhiteSpace(maDH))
            {
                throw new ArgumentException("Vui lòng chọn đơn hàng cần xác nhận.");
            }

            // 1. Đọc dữ liệu đơn hàng và sản phẩm mới nhất từ XML
            DonHang donHang = _donHangRepo.GetById(maDH.Trim());
            if (donHang == null)
            {
                throw new KeyNotFoundException(string.Format("Không tìm thấy đơn hàng '{0}'.", maDH));
            }

            // 2. Chống trừ kho nhiều lần
            if (string.Equals(donHang.TrangThai, TrangThaiDaXacNhan, StringComparison.OrdinalIgnoreCase) ||
                string.Equals(donHang.TrangThai, "HoanThanh", StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException("Đơn hàng đã được xác nhận trước đó, không thể trừ tồn kho thêm lần nữa.");
            }
            if (!string.Equals(donHang.TrangThai, TrangThaiChoXacNhan, StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException(
                    string.Format("Chỉ có thể xác nhận đơn hàng ở trạng thái '{0}'. Trạng thái hiện tại: '{1}'.",
                        TrangThaiChoXacNhan, donHang.TrangThai));
            }
            if (donHang.ChiTiet == null || donHang.ChiTiet.Count == 0)
            {
                throw new InvalidOperationException("Đơn hàng không có chi tiết sản phẩm.");
            }

            // 3. Kiểm tra tồn kho của TẤT CẢ sản phẩm trước khi trừ
            List<SanPham> sanPhams = _sanPhamRepo.GetAll();
            List<SanPham> canCapNhat = new List<SanPham>();

            foreach (ChiTietDonHang ct in donHang.ChiTiet)
            {
                SanPham sp = sanPhams.FirstOrDefault(x =>
                    string.Equals(x.MaSP, ct.MaSP, StringComparison.OrdinalIgnoreCase));

                if (sp == null)
                {
                    throw new KeyNotFoundException(
                        string.Format("Sản phẩm '{0}' không còn tồn tại trong SanPham.xml.", ct.MaSP));
                }
                if (ct.SoLuong <= 0)
                {
                    throw new InvalidOperationException(
                        string.Format("Số lượng sản phẩm '{0}' không hợp lệ.", ct.MaSP));
                }
                if (sp.SoLuongTon < ct.SoLuong)
                {
                    throw new InvalidOperationException(
                        string.Format("Không đủ tồn kho cho sản phẩm '{0}' ({1}). Hiện có: {2}, cần: {3}.",
                            sp.TenSP, sp.MaSP, sp.SoLuongTon, ct.SoLuong));
                }

                sp.SoLuongTon -= ct.SoLuong;
                canCapNhat.Add(sp);
            }

            // 4. Sao lưu 2 file XML trước khi ghi để rollback nếu gặp lỗi giữa chừng
            string spPath = XmlHelper.GetFilePath("SanPham.xml");
            string dhPath = XmlHelper.GetFilePath("DonHang.xml");
            string spBackup = spPath + ".bak";
            string dhBackup = dhPath + ".bak";

            File.Copy(spPath, spBackup, true);
            File.Copy(dhPath, dhBackup, true);

            try
            {
                // 5. Cập nhật tồn kho từng sản phẩm và trạng thái đơn hàng
                foreach (SanPham sp in canCapNhat)
                {
                    _sanPhamRepo.Update(sp);
                }

                _donHangRepo.UpdateTrangThai(donHang.MaDH, TrangThaiDaXacNhan);

                // Xóa file sao lưu sau khi cả 2 file đã ghi thành công
                DeleteBackupIfExists(spBackup);
                DeleteBackupIfExists(dhBackup);
            }
            catch (Exception ex)
            {
                // Khôi phục lại dữ liệu gốc của cả 2 file nếu xảy ra lỗi
                RestoreFromBackup(spBackup, spPath);
                RestoreFromBackup(dhBackup, dhPath);
                throw new InvalidOperationException(
                    "Lỗi khi xác nhận đơn hàng, hệ thống đã khôi phục lại dữ liệu ban đầu: " + ex.Message, ex);
            }
        }

        private static void DeleteBackupIfExists(string backupPath)
        {
            if (File.Exists(backupPath))
            {
                File.Delete(backupPath);
            }
        }

        private static void RestoreFromBackup(string backupPath, string originalPath)
        {
            if (File.Exists(backupPath))
            {
                File.Copy(backupPath, originalPath, true);
                File.Delete(backupPath);
            }
        }
    }
}
