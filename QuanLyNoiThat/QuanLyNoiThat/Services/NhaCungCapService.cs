using System;
using System.Collections.Generic;
using System.Linq;
using QuanLyNoiThat.DataAccess;
using QuanLyNoiThat.Models;

namespace QuanLyNoiThat.Services
{
    /// <summary>
    /// Xử lý nghiệp vụ quản lý nhà cung cấp.
    /// </summary>
    public class NhaCungCapService
    {
        private readonly NhaCungCapRepository _repo = new NhaCungCapRepository();
        private readonly SanPhamRepository _sanPhamRepo = new SanPhamRepository();

        public List<NhaCungCap> GetAll()
        {
            return _repo.GetAll();
        }

        public List<NhaCungCap> Search(string keyword)
        {
            return _repo.Search(keyword);
        }

        public void Add(NhaCungCap ncc)
        {
            _repo.Add(ncc);
        }

        public void Update(NhaCungCap ncc)
        {
            _repo.Update(ncc);
        }

        /// <summary>
        /// Xóa nhà cung cấp sau khi kiểm tra không còn sản phẩm nào đang liên kết.
        /// </summary>
        public void Delete(string maNCC)
        {
            if (string.IsNullOrWhiteSpace(maNCC))
            {
                throw new ArgumentException("Vui lòng chọn nhà cung cấp cần xóa.");
            }

            bool dangSuDung = _sanPhamRepo.GetAll().Any(sp =>
                string.Equals(sp.MaNCC, maNCC.Trim(), StringComparison.OrdinalIgnoreCase));

            if (dangSuDung)
            {
                throw new InvalidOperationException(
                    "Không thể xóa nhà cung cấp này vì đang có sản phẩm thuộc nhà cung cấp.");
            }

            _repo.Delete(maNCC);
        }
    }
}
