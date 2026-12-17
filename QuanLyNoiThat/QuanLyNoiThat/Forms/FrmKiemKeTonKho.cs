using System;
using System.Collections.Generic;
using System.Windows.Forms;
using QuanLyNoiThat.Models;
using QuanLyNoiThat.Services;

namespace QuanLyNoiThat.Forms
{
    public partial class FrmKiemKeTonKho : Form
    {
        private readonly TonKhoService _service = new TonKhoService();
        private readonly string _maTKNhanVien;
        private readonly string _defaultMaSP;
        private int _soLuongHeThong = 0;

        public FrmKiemKeTonKho(string maTKNhanVien, string defaultMaSP = "")
        {
            InitializeComponent();
            _maTKNhanVien = maTKNhanVien;
            _defaultMaSP = defaultMaSP;
        }

        private void FrmKiemKeTonKho_Load(object sender, EventArgs e)
        {
            cboKho.DataSource = _service.GetKhos();
            cboKho.DisplayMember = "TenKho";
            cboKho.ValueMember = "MaKho";

            List<TonKhoItem> items = _service.GetAllInventory();
            cboSanPham.DataSource = items;
            cboSanPham.DisplayMember = "TenSP";
            cboSanPham.ValueMember = "MaSP";

            if (!string.IsNullOrWhiteSpace(_defaultMaSP))
            {
                cboSanPham.SelectedValue = _defaultMaSP;
            }

            CapNhatSoLuongHeThong();
        }

        private void CapNhatSoLuongHeThong()
        {
            TonKhoItem item = cboSanPham.SelectedItem as TonKhoItem;
            if (item == null)
            {
                _soLuongHeThong = 0;
                txtHeThong.Text = "0";
                nudThucTe.Value = 0;
                CapNhatChenhLech();
                return;
            }

            _soLuongHeThong = item.SoLuongTon;
            txtHeThong.Text = _soLuongHeThong.ToString();
            nudThucTe.Value = Math.Min(nudThucTe.Maximum, Math.Max(0, _soLuongHeThong));
            CapNhatChenhLech();
        }

        private void CapNhatChenhLech()
        {
            int thucTe = (int)nudThucTe.Value;
            int chenhLech = thucTe - _soLuongHeThong;
            lblChenhLech.Text = "Chênh lệch (Thực tế - Hệ thống): " + (chenhLech > 0 ? "+" + chenhLech : chenhLech.ToString());
        }

        private void cboSanPham_SelectedIndexChanged(object sender, EventArgs e)
        {
            CapNhatSoLuongHeThong();
        }

        private void nudThucTe_ValueChanged(object sender, EventArgs e)
        {
            CapNhatChenhLech();
        }

        private void btnXacNhan_Click(object sender, EventArgs e)
        {
            TonKhoItem item = cboSanPham.SelectedItem as TonKhoItem;
            if (item == null) return;

            string maKho = cboKho.SelectedValue != null ? cboKho.SelectedValue.ToString() : "";

            try
            {
                _service.AdjustInventory(item.MaSP, (int)nudThucTe.Value, _maTKNhanVien, maKho, txtLyDo.Text);
                MessageBox.Show("Đã cập nhật tồn kho và ghi lịch sử kiểm kê thành công.",
                    "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Không thể điều chỉnh tồn kho", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
