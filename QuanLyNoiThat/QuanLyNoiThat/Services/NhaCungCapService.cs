using System;
using System.Collections.Generic;
using QuanLyNoiThat.DataAccess;
using QuanLyNoiThat.Models;

namespace QuanLyNoiThat.Services
{
    /// <summary>
    /// Xử lý nghiệp vụ quản lý nhà cung cấp bằng SQL Server.
    /// </summary>
    public class NhaCungCapService
    {
        private readonly NhaCungCapSqlRepository _repo =
            new NhaCungCapSqlRepository();

        public List<NhaCungCap> GetAll()
        {
            return _repo.GetAll();
        }

        public NhaCungCap GetById(string maNCC)
        {
            return _repo.GetById(maNCC);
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
        /// Chỉ xóa nhà cung cấp khi không có sản phẩm sử dụng.
        /// </summary>
        public void Delete(string maNCC)
        {
            if (string.IsNullOrWhiteSpace(maNCC))
            {
                throw new ArgumentException(
                    "Vui lòng chọn nhà cung cấp cần xóa.");
            }

            string maCanXoa = maNCC.Trim();

            if (_repo.HasProducts(maCanXoa))
            {
                throw new InvalidOperationException(
                    "Không thể xóa nhà cung cấp này vì đang có " +
                    "sản phẩm thuộc nhà cung cấp.");
            }

            _repo.Delete(maCanXoa);
        }
    }
}
