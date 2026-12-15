using System;
using System.Collections.Generic;
using System.Windows.Forms;
using QuanLyNoiThat.Models;
using QuanLyNoiThat.Services;

namespace QuanLyNoiThat.Forms
{
    /// <summary>
    /// UserControl quản lý danh mục sản phẩm trực tiếp trên DanhMuc.xml.
    /// </summary>
    public partial class UC_DanhMuc : UserControl
    {
        private readonly DanhMucService _service = new DanhMucService();

        public UC_DanhMuc()
        {
            InitializeComponent();
        }

        private void UC_DanhMuc_Load(object sender, EventArgs e)
        {
            LoadDanhSach();
        }

        private void LoadDanhSach(string keyword = null)
        {
            try
            {
                List<DanhMuc> list = string.IsNullOrWhiteSpace(keyword)
                    ? _service.GetAll()
                    : _service.Search(keyword);

                dgvDanhMuc.DataSource = null;
                dgvDanhMuc.DataSource = list;

                if (dgvDanhMuc.Columns.Count > 0)
                {
                    dgvDanhMuc.Columns["MaDM"].HeaderText = "Mã danh mục";
                    dgvDanhMuc.Columns["TenDM"].HeaderText = "Tên danh mục";
                    dgvDanhMuc.Columns["MoTa"].HeaderText = "Mô tả";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh mục: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private DanhMuc GetFromInputs()
        {
            return new DanhMuc
            {
                MaDM = txtMaDM.Text.Trim(),
                TenDM = txtTenDM.Text.Trim(),
                MoTa = txtMoTa.Text.Trim()
            };
        }

        private void ClearInputs()
        {
            txtMaDM.Text = string.Empty;
            txtTenDM.Text = string.Empty;
            txtMoTa.Text = string.Empty;
            txtMaDM.ReadOnly = false;
            txtMaDM.Focus();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                _service.Add(GetFromInputs());
                MessageBox.Show("Thêm danh mục thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDanhSach();
                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Không thể thêm", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            try
            {
                _service.Update(GetFromInputs());
                MessageBox.Show("Cập nhật danh mục thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDanhSach();
                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Không thể cập nhật", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            string maDM = txtMaDM.Text.Trim();
            if (string.IsNullOrEmpty(maDM))
            {
                MessageBox.Show("Vui lòng chọn danh mục cần xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                string.Format("Bạn có chắc muốn xóa danh mục '{0}'?", maDM),
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            try
            {
                _service.Delete(maDM);
                MessageBox.Show("Xóa danh mục thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDanhSach();
                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Không thể xóa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtTimKiem.Text = string.Empty;
            ClearInputs();
            LoadDanhSach();
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            LoadDanhSach(txtTimKiem.Text);
        }

        private void dgvDanhMuc_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvDanhMuc.Rows.Count) return;

            DataGridViewRow row = dgvDanhMuc.Rows[e.RowIndex];
            txtMaDM.Text = Convert.ToString(row.Cells["MaDM"].Value);
            txtTenDM.Text = Convert.ToString(row.Cells["TenDM"].Value);
            txtMoTa.Text = Convert.ToString(row.Cells["MoTa"].Value);
            txtMaDM.ReadOnly = true;
        }
    }
}
