using System;
using System.Collections.Generic;
using System.Windows.Forms;
using QuanLyNoiThat.Models;
using QuanLyNoiThat.Services;

namespace QuanLyNoiThat.Forms
{
    /// <summary>
    /// UserControl quản lý nhà cung cấp trực tiếp trên NhaCungCap.xml.
    /// </summary>
    public partial class UC_NhaCungCap : UserControl
    {
        private readonly NhaCungCapService _service = new NhaCungCapService();

        public UC_NhaCungCap()
        {
            InitializeComponent();
        }

        private void UC_NhaCungCap_Load(object sender, EventArgs e)
        {
            LoadDanhSach();
        }

        private void LoadDanhSach(string keyword = null)
        {
            try
            {
                List<NhaCungCap> list = string.IsNullOrWhiteSpace(keyword)
                    ? _service.GetAll()
                    : _service.Search(keyword);

                dgvNhaCungCap.DataSource = null;
                dgvNhaCungCap.DataSource = list;

                if (dgvNhaCungCap.Columns.Count > 0)
                {
                    dgvNhaCungCap.Columns["MaNCC"].HeaderText = "Mã NCC";
                    dgvNhaCungCap.Columns["TenNCC"].HeaderText = "Tên nhà cung cấp";
                    dgvNhaCungCap.Columns["SoDienThoai"].HeaderText = "Số điện thoại";
                    dgvNhaCungCap.Columns["DiaChi"].HeaderText = "Địa chỉ";
                    dgvNhaCungCap.Columns["Email"].HeaderText = "Email";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải nhà cung cấp: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private NhaCungCap GetFromInputs()
        {
            return new NhaCungCap
            {
                MaNCC = txtMaNCC.Text.Trim(),
                TenNCC = txtTenNCC.Text.Trim(),
                SoDienThoai = txtSoDienThoai.Text.Trim(),
                DiaChi = txtDiaChi.Text.Trim(),
                Email = txtEmail.Text.Trim()
            };
        }

        private void ClearInputs()
        {
            txtMaNCC.Text = string.Empty;
            txtTenNCC.Text = string.Empty;
            txtSoDienThoai.Text = string.Empty;
            txtDiaChi.Text = string.Empty;
            txtEmail.Text = string.Empty;
            txtMaNCC.ReadOnly = false;
            txtMaNCC.Focus();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                _service.Add(GetFromInputs());
                MessageBox.Show("Thêm nhà cung cấp thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                MessageBox.Show("Cập nhật nhà cung cấp thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            string maNCC = txtMaNCC.Text.Trim();
            if (string.IsNullOrEmpty(maNCC))
            {
                MessageBox.Show("Vui lòng chọn nhà cung cấp cần xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                string.Format("Bạn có chắc muốn xóa nhà cung cấp '{0}'?", maNCC),
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            try
            {
                _service.Delete(maNCC);
                MessageBox.Show("Xóa nhà cung cấp thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

        private void dgvNhaCungCap_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvNhaCungCap.Rows.Count) return;

            DataGridViewRow row = dgvNhaCungCap.Rows[e.RowIndex];
            txtMaNCC.Text = Convert.ToString(row.Cells["MaNCC"].Value);
            txtTenNCC.Text = Convert.ToString(row.Cells["TenNCC"].Value);
            txtSoDienThoai.Text = Convert.ToString(row.Cells["SoDienThoai"].Value);
            txtDiaChi.Text = Convert.ToString(row.Cells["DiaChi"].Value);
            txtEmail.Text = Convert.ToString(row.Cells["Email"].Value);
            txtMaNCC.ReadOnly = true;
        }
    }
}
