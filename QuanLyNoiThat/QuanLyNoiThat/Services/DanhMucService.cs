using System;
using System.Collections.Generic;
using System.Linq;
using QuanLyNoiThat.DataAccess;
using QuanLyNoiThat.Models;

namespace QuanLyNoiThat.Services
{
    /// <summary>
    /// Xử lý nghiệp vụ quản lý danh mục sản phẩm.
    /// </summary>
    public class DanhMucService
    {
        private readonly DanhMucRepository _repo = new DanhMucRepository();
        private readonly SanPhamRepository _sanPhamRepo = new SanPhamRepository();

        public List<DanhMuc> GetAll()
        {
            return _repo.GetAll();
        }

        public List<DanhMuc> Search(string keyword)
        {
            return _repo.Search(keyword);
        }

        public void Add(DanhMuc dm)
        {
            _repo.Add(dm);
        }

        public void Update(DanhMuc dm)
        {
            _repo.Update(dm);
        }

        /// <summary>
        /// Xóa danh mục sau khi kiểm tra không còn sản phẩm nào thuộc danh mục này.
        /// </summary>
        public void Delete(string maDM)
        {
            if (string.IsNullOrWhiteSpace(maDM))
            {
                throw new ArgumentException("Vui lòng chọn danh mục cần xóa.");
            }

            bool dangSuDung = _sanPhamRepo.GetAll().Any(sp =>
                string.Equals(sp.MaDM, maDM.Trim(), StringComparison.OrdinalIgnoreCase));

            if (dangSuDung)
            {
                throw new InvalidOperationException(
                    "Không thể xóa danh mục này vì đang có sản phẩm thuộc danh mục.");
            }

            _repo.Delete(maDM);
        }
    }
}
