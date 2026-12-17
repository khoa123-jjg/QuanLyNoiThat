using System;
using System.Collections.Generic;
using System.Windows.Forms;
using QuanLyNoiThat.Models;
using QuanLyNoiThat.Services;

namespace QuanLyNoiThat.Forms
{
    public partial class UC_TonKhoKho : UserControl
    {
        private readonly TonKhoService _service = new TonKhoService();
        private readonly string _maTK;
        private readonly string _vaiTro;
        private bool _isLoadingFilter = false;

        public UC_TonKhoKho(string maTK = "", string vaiTro = "NhanVien")
        {
            InitializeComponent();
            _maTK = maTK;
            _vaiTro = string.IsNullOrWhiteSpace(vaiTro) ? "NhanVien" : vaiTro.Trim();

            bool laNVKho = string.Equals(_vaiTro, "NhanVien", StringComparison.OrdinalIgnoreCase);
            btnKiemKe.Visible = laNVKho;
            btnKiemKe.Enabled = laNVKho;
        }

        private void UC_TonKhoKho_Load(object sender, EventArgs e)
        {
            _isLoadingFilter = true;
            try
            {
                List<Kho> khos = new List<Kho>
                {
                    new Kho { MaKho = "ALL", TenKho = "-- Tất cả kho --" }
                };
                khos.AddRange(_service.GetKhos());
                cboKho.DataSource = khos;
                cboKho.DisplayMember = "TenKho";
                cboKho.ValueMember = "MaKho";

                cboLoaiGD.Items.Clear();
                cboLoaiGD.Items.Add("ALL");
                cboLoaiGD.Items.Add("Nhap");
                cboLoaiGD.Items.Add("Xuat");
                cboLoaiGD.Items.Add("DieuChinh");
                cboLoaiGD.Items.Add("TraHang");
                cboLoaiGD.SelectedIndex = 0;
            }
            catch
            {
                cboKho.DataSource = null;
            }
            finally
            {
                _isLoadingFilter = false;
            }

            LoadTonKho();
            LoadSapHet();
            LoadLichSu();
        }

        private void LoadTonKho()
        {
            try
            {
                string maKho = cboKho.SelectedValue != null ? cboKho.SelectedValue.ToString() : "ALL";
                List<TonKhoItem> list = _service.GetInventoryByWarehouse(maKho, txtTimSP.Text);
                dgvTonKho.DataSource = null;
                dgvTonKho.DataSource = list;
                FormatInventoryGrid(dgvTonKho);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải tồn kho: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadSapHet()
        {
            try
            {
                List<TonKhoItem> list = _service.GetLowStockProducts(10);
                dgvSapHet.DataSource = null;
                dgvSapHet.DataSource = list;
                FormatInventoryGrid(dgvSapHet);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải hàng sắp hết: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadLichSu(string maSPFilter = null)
        {
            try
            {
                List<LichSuTonKho> list;
                if (!string.IsNullOrWhiteSpace(maSPFilter))
                {
                    list = _service.GetInventoryHistoryByProduct(maSPFilter);
                }
                else
                {
                    string loai = cboLoaiGD.SelectedItem != null ? cboLoaiGD.SelectedItem.ToString() : "ALL";
                    list = _service.GetInventoryHistory(loai, txtTimLS.Text);
                }

                dgvLichSu.DataSource = null;
                dgvLichSu.DataSource = list;

                if (dgvLichSu.Columns.Count > 0)
                {
                    dgvLichSu.Columns["MaLichSu"].HeaderText = "ID";
                    dgvLichSu.Columns["MaSP"].HeaderText = "Mã SP";
                    dgvLichSu.Columns["TenSP"].HeaderText = "Tên sản phẩm";
                    dgvLichSu.Columns["LoaiGiaoDich"].HeaderText = "Loại giao dịch";
                    dgvLichSu.Columns["SoLuongThayDoi"].HeaderText = "Thay đổi";
                    dgvLichSu.Columns["MaThamChieu"].HeaderText = "Mã tham chiếu";
                    dgvLichSu.Columns["TenNguoiThucHien"].HeaderText = "Người thực hiện";
                    dgvLichSu.Columns["ThoiGian"].HeaderText = "Thời gian";
                    dgvLichSu.Columns["ThoiGian"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm:ss";
                    dgvLichSu.Columns["GhiChu"].HeaderText = "Ghi chú";

                    if (dgvLichSu.Columns["MaTK"] != null)
                        dgvLichSu.Columns["MaTK"].Visible = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải lịch sử tồn kho: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static void FormatInventoryGrid(DataGridView dgv)
        {
            if (dgv.Columns.Count == 0) return;

            dgv.Columns["MaSP"].HeaderText = "Mã SP";
            dgv.Columns["TenSP"].HeaderText = "Tên sản phẩm";
            dgv.Columns["TenDM"].HeaderText = "Danh mục";
            dgv.Columns["TenNCC"].HeaderText = "Nhà cung cấp";
            dgv.Columns["SoLuongTon"].HeaderText = "Số lượng tồn";
            dgv.Columns["DonViTinh"].HeaderText = "ĐVT";
            dgv.Columns["GiaNhap"].HeaderText = "Giá nhập";
            dgv.Columns["GiaNhap"].DefaultCellStyle.Format = "N0";
            dgv.Columns["GiaBan"].HeaderText = "Giá bán";
            dgv.Columns["GiaBan"].DefaultCellStyle.Format = "N0";
        }

        private void btnTimSP_Click(object sender, EventArgs e)
        {
            LoadTonKho();
        }

        private void cboKho_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!_isLoadingFilter) LoadTonKho();
        }

        private void btnKiemKe_Click(object sender, EventArgs e)
        {
            string selectedMaSP = dgvTonKho.CurrentRow != null
                ? Convert.ToString(dgvTonKho.CurrentRow.Cells["MaSP"].Value)
                : "";

            using (FrmKiemKeTonKho frm = new FrmKiemKeTonKho(_maTK, selectedMaSP))
            {
                if (frm.ShowDialog(this) == DialogResult.OK)
                {
                    LoadTonKho();
                    LoadSapHet();
                    LoadLichSu();
                }
            }
        }

        private void btnXemLichSuSP_Click(object sender, EventArgs e)
        {
            if (dgvTonKho.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn sản phẩm để xem lịch sử.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string maSP = Convert.ToString(dgvTonKho.CurrentRow.Cells["MaSP"].Value);
            txtTimLS.Text = maSP;
            LoadLichSu(maSP);
            tabTonKho.SelectedTab = tabLichSu;
        }

        private void btnLamMoiTon_Click(object sender, EventArgs e)
        {
            txtTimSP.Text = string.Empty;
            _isLoadingFilter = true;
            if (cboKho.Items.Count > 0) cboKho.SelectedIndex = 0;
            _isLoadingFilter = false;
            LoadTonKho();
        }

        private void btnLamMoiSapHet_Click(object sender, EventArgs e)
        {
            LoadSapHet();
        }

        private void btnTimLS_Click(object sender, EventArgs e)
        {
            LoadLichSu();
        }

        private void cboLoaiGD_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!_isLoadingFilter) LoadLichSu();
        }

        private void btnLamMoiLS_Click(object sender, EventArgs e)
        {
            txtTimLS.Text = string.Empty;
            _isLoadingFilter = true;
            cboLoaiGD.SelectedIndex = 0;
            _isLoadingFilter = false;
            LoadLichSu();
        }
    }
}
