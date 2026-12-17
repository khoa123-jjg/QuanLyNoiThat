using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using QuanLyNoiThat.Models;
using QuanLyNoiThat.Services;

namespace QuanLyNoiThat.Forms
{
    public partial class FrmLapSuaPhieuNhap : Form
    {
        private readonly PhieuNhapService _service = new PhieuNhapService();
        private readonly string _maTKNhanVien;
        private readonly PhieuNhap _phieuEdit;
        private readonly List<ChiTietPhieuNhap> _chiTietTam = new List<ChiTietPhieuNhap>();

        public FrmLapSuaPhieuNhap(string maTKNhanVien, PhieuNhap phieuEdit = null)
        {
            InitializeComponent();
            _maTKNhanVien = maTKNhanVien;
            _phieuEdit = phieuEdit;
        }

        private void FrmLapSuaPhieuNhap_Load(object sender, EventArgs e)
        {
            cboNCC.DataSource = _service.GetNhaCungCaps();
            cboNCC.DisplayMember = "TenNCC";
            cboNCC.ValueMember = "MaNCC";

            cboKho.DataSource = _service.GetKhos();
            cboKho.DisplayMember = "TenKho";
            cboKho.ValueMember = "MaKho";

            cboSanPham.DataSource = _service.GetSanPhams();
            cboSanPham.DisplayMember = "TenSP";
            cboSanPham.ValueMember = "MaSP";

            if (_phieuEdit != null)
            {
                this.Text = "Sửa phiếu nhập nháp - " + _phieuEdit.MaPN;
                txtMaPN.Text = _phieuEdit.MaPN;
                if (!string.IsNullOrWhiteSpace(_phieuEdit.MaNCC)) cboNCC.SelectedValue = _phieuEdit.MaNCC;
                if (!string.IsNullOrWhiteSpace(_phieuEdit.MaKho)) cboKho.SelectedValue = _phieuEdit.MaKho;

                if (_phieuEdit.ChiTiet != null)
                {
                    foreach (ChiTietPhieuNhap ct in _phieuEdit.ChiTiet)
                    {
                        _chiTietTam.Add(new ChiTietPhieuNhap
                        {
                            MaSP = ct.MaSP,
                            TenSP = ct.TenSP,
                            SoLuong = ct.SoLuong,
                            DonGiaNhap = ct.DonGiaNhap,
                            ThanhTien = ct.SoLuong * ct.DonGiaNhap
                        });
                    }
                }
            }
            else
            {
                this.Text = "Lập phiếu nhập kho mới";
                txtMaPN.Text = _service.GenerateNewMaPN();
            }

            CapNhatGiaMacDinh();
            RefreshGrid();
        }

        private void CapNhatGiaMacDinh()
        {
            SanPham sp = cboSanPham.SelectedItem as SanPham;
            if (sp != null)
            {
                txtDonGiaNhap.Text = sp.GiaNhap.ToString("0");
            }
            CapNhatThanhTienDong();
        }

        private void cboSanPham_SelectedIndexChanged(object sender, EventArgs e)
        {
            CapNhatGiaMacDinh();
        }

        private void DetailInputChanged(object sender, EventArgs e)
        {
            CapNhatThanhTienDong();
        }

        private void CapNhatThanhTienDong()
        {
            decimal gia;
            if (!decimal.TryParse(txtDonGiaNhap.Text.Trim(), out gia) || gia < 0) gia = 0;
            decimal thanhTien = (int)nudSoLuong.Value * gia;
            lblThanhTien.Text = "Thành tiền dòng: " + thanhTien.ToString("N0") + " VNĐ";
        }

        private void btnThemDong_Click(object sender, EventArgs e)
        {
            SanPham sp = cboSanPham.SelectedItem as SanPham;
            if (sp == null)
            {
                MessageBox.Show("Vui lòng chọn sản phẩm.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int soLuong = (int)nudSoLuong.Value;
            if (soLuong <= 0)
            {
                MessageBox.Show("Số lượng nhập phải lớn hơn 0.", "Dữ liệu không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal giaNhap;
            if (!decimal.TryParse(txtDonGiaNhap.Text.Trim(), out giaNhap) || giaNhap < 0)
            {
                MessageBox.Show("Đơn giá nhập phải là số >= 0.", "Dữ liệu không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ChiTietPhieuNhap existing = _chiTietTam.FirstOrDefault(x =>
                string.Equals(x.MaSP, sp.MaSP, StringComparison.OrdinalIgnoreCase));

            if (existing != null)
            {
                existing.SoLuong += soLuong;
                existing.DonGiaNhap = giaNhap;
                existing.ThanhTien = existing.SoLuong * existing.DonGiaNhap;
            }
            else
            {
                _chiTietTam.Add(new ChiTietPhieuNhap
                {
                    MaSP = sp.MaSP,
                    TenSP = sp.TenSP,
                    SoLuong = soLuong,
                    DonGiaNhap = giaNhap,
                    ThanhTien = soLuong * giaNhap
                });
            }

            RefreshGrid();
        }

        private void btnXoaDong_Click(object sender, EventArgs e)
        {
            if (dgvChiTiet.CurrentRow == null) return;
            string maSP = Convert.ToString(dgvChiTiet.CurrentRow.Cells["MaSP"].Value);
            ChiTietPhieuNhap target = _chiTietTam.FirstOrDefault(x =>
                string.Equals(x.MaSP, maSP, StringComparison.OrdinalIgnoreCase));
            if (target != null)
            {
                _chiTietTam.Remove(target);
                RefreshGrid();
            }
        }

        private void RefreshGrid()
        {
            dgvChiTiet.DataSource = null;
            dgvChiTiet.DataSource = _chiTietTam.ToList();

            if (dgvChiTiet.Columns.Count > 0)
            {
                dgvChiTiet.Columns["MaSP"].HeaderText = "Mã SP";
                dgvChiTiet.Columns["TenSP"].HeaderText = "Tên sản phẩm";
                dgvChiTiet.Columns["SoLuong"].HeaderText = "Số lượng";
                dgvChiTiet.Columns["DonGiaNhap"].HeaderText = "Đơn giá nhập (VNĐ)";
                dgvChiTiet.Columns["DonGiaNhap"].DefaultCellStyle.Format = "N0";
                dgvChiTiet.Columns["ThanhTien"].HeaderText = "Thành tiền (VNĐ)";
                dgvChiTiet.Columns["ThanhTien"].DefaultCellStyle.Format = "N0";
            }

            lblTongTien.Text = "Tổng tiền phiếu nhập: " + _chiTietTam.Sum(x => x.ThanhTien).ToString("N0") + " VNĐ";
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                PhieuNhap pn = new PhieuNhap
                {
                    MaPN = txtMaPN.Text.Trim(),
                    NgayNhap = _phieuEdit != null ? _phieuEdit.NgayNhap : DateTime.Now,
                    MaNCC = cboNCC.SelectedValue != null ? cboNCC.SelectedValue.ToString() : "",
                    MaKho = cboKho.SelectedValue != null ? cboKho.SelectedValue.ToString() : "",
                    ChiTiet = _chiTietTam.ToList()
                };

                if (_phieuEdit != null)
                {
                    _service.UpdateDraft(_maTKNhanVien, pn);
                    MessageBox.Show("Cập nhật phiếu nhập nháp thành công.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    _service.CreateDraft(_maTKNhanVien, pn);
                    MessageBox.Show("Lập phiếu nhập nháp thành công (Trạng thái: Nhap, chưa cộng tồn kho).",
                        "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Không thể lưu phiếu nhập", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
