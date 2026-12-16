using System;
using System.Collections.Generic;
using QuanLyNoiThat.DataAccess;
using QuanLyNoiThat.Models;

namespace QuanLyNoiThat.Services
{
    /// <summary>
    /// Xử lý nghiệp vụ quản lý danh mục sản phẩm.
    /// Dữ liệu được lưu trữ trực tiếp trong SQL Server.
    /// </summary>
    public class DanhMucService
    {
        private readonly DanhMucSqlRepository _repo =
            new DanhMucSqlRepository();

        /// <summary>
        /// Lấy toàn bộ danh mục từ SQL Server.
        /// </summary>
        public List<DanhMuc> GetAll()
        {
            return _repo.GetAll();
        }

        /// <summary>
        /// Tìm kiếm danh mục theo mã, tên hoặc mô tả.
        /// </summary>
        public List<DanhMuc> Search(string keyword)
        {
            return _repo.Search(keyword);
        }

        /// <summary>
        /// Thêm danh mục vào SQL Server.
        /// </summary>
        public void Add(DanhMuc dm)
        {
            _repo.Add(dm);
        }

        /// <summary>
        /// Cập nhật danh mục trong SQL Server.
        /// </summary>
        public void Update(DanhMuc dm)
        {
            _repo.Update(dm);
        }

        /// <summary>
        /// Xóa danh mục sau khi kiểm tra
        /// không còn sản phẩm sử dụng danh mục.
        /// </summary>
        public void Delete(string maDM)
        {
            if (string.IsNullOrWhiteSpace(maDM))
            {
                throw new ArgumentException(
                    "Vui lòng chọn danh mục cần xóa.");
            }

            string maCanXoa = maDM.Trim();

            bool dangSuDung = _repo.HasProducts(maCanXoa);

            if (dangSuDung)
            {
                throw new InvalidOperationException(
                    "Không thể xóa danh mục này vì đang có " +
                    "sản phẩm thuộc danh mục.");
            }

            _repo.Delete(maCanXoa);
        }
    }
}
