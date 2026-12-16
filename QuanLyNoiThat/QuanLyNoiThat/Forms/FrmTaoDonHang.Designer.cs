namespace QuanLyNoiThat.Forms
{
    partial class FrmTaoDonHang
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlOrderInfo;
        private System.Windows.Forms.Label lblMaDH;
        private System.Windows.Forms.TextBox txtMaDH;
        private System.Windows.Forms.Label lblNgayDat;
        private System.Windows.Forms.TextBox txtNgayDat;
        private System.Windows.Forms.Label lblTenKH;
        private System.Windows.Forms.TextBox txtTenKH;
        private System.Windows.Forms.Label lblSDT;
        private System.Windows.Forms.TextBox txtSDT;
        private System.Windows.Forms.Label lblDiaChi;
        private System.Windows.Forms.TextBox txtDiaChi;
        private System.Windows.Forms.Label lblGhiChu;
        private System.Windows.Forms.TextBox txtGhiChu;

        private System.Windows.Forms.Panel pnlProductPick;
        private System.Windows.Forms.Label lblChonSP;
        private System.Windows.Forms.ComboBox cboSanPham;
        private System.Windows.Forms.Label lblMaSPVal;
        private System.Windows.Forms.Label lblDonGiaVal;
        private System.Windows.Forms.Label lblTonKhoVal;
        private System.Windows.Forms.Label lblSoLuong;
        private System.Windows.Forms.NumericUpDown nudSoLuong;
        private System.Windows.Forms.Label lblThanhTienVal;
        private System.Windows.Forms.Button btnThemSP;
        private System.Windows.Forms.Button btnXoaSP;

        private System.Windows.Forms.DataGridView dgvChiTiet;
        private System.Windows.Forms.Panel pnlBottom;
        private System.Windows.Forms.Label lblTongTien;
        private System.Windows.Forms.Button btnLuu;
        private System.Windows.Forms.Button btnHuy;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlOrderInfo = new System.Windows.Forms.Panel();
            this.txtGhiChu = new System.Windows.Forms.TextBox();
            this.lblGhiChu = new System.Windows.Forms.Label();
            this.txtDiaChi = new System.Windows.Forms.TextBox();
            this.lblDiaChi = new System.Windows.Forms.Label();
            this.txtSDT = new System.Windows.Forms.TextBox();
            this.lblSDT = new System.Windows.Forms.Label();
            this.txtTenKH = new System.Windows.Forms.TextBox();
            this.lblTenKH = new System.Windows.Forms.Label();
            this.txtNgayDat = new System.Windows.Forms.TextBox();
            this.lblNgayDat = new System.Windows.Forms.Label();
            this.txtMaDH = new System.Windows.Forms.TextBox();
            this.lblMaDH = new System.Windows.Forms.Label();
            this.pnlProductPick = new System.Windows.Forms.Panel();
            this.btnXoaSP = new System.Windows.Forms.Button();
            this.btnThemSP = new System.Windows.Forms.Button();
            this.lblThanhTienVal = new System.Windows.Forms.Label();
            this.nudSoLuong = new System.Windows.Forms.NumericUpDown();
            this.lblSoLuong = new System.Windows.Forms.Label();
            this.lblTonKhoVal = new System.Windows.Forms.Label();
            this.lblDonGiaVal = new System.Windows.Forms.Label();
            this.lblMaSPVal = new System.Windows.Forms.Label();
            this.cboSanPham = new System.Windows.Forms.ComboBox();
            this.lblChonSP = new System.Windows.Forms.Label();
            this.dgvChiTiet = new System.Windows.Forms.DataGridView();
            this.pnlBottom = new System.Windows.Forms.Panel();
            this.btnHuy = new System.Windows.Forms.Button();
            this.btnLuu = new System.Windows.Forms.Button();
            this.lblTongTien = new System.Windows.Forms.Label();
            this.pnlOrderInfo.SuspendLayout();
            this.pnlProductPick.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudSoLuong)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvChiTiet)).BeginInit();
            this.pnlBottom.SuspendLayout();
            this.SuspendLayout();

            // pnlOrderInfo
            this.pnlOrderInfo.BackColor = System.Drawing.Color.White;
            this.pnlOrderInfo.Controls.Add(this.txtGhiChu);
            this.pnlOrderInfo.Controls.Add(this.lblGhiChu);
            this.pnlOrderInfo.Controls.Add(this.txtDiaChi);
            this.pnlOrderInfo.Controls.Add(this.lblDiaChi);
            this.pnlOrderInfo.Controls.Add(this.txtSDT);
            this.pnlOrderInfo.Controls.Add(this.lblSDT);
            this.pnlOrderInfo.Controls.Add(this.txtTenKH);
            this.pnlOrderInfo.Controls.Add(this.lblTenKH);
            this.pnlOrderInfo.Controls.Add(this.txtNgayDat);
            this.pnlOrderInfo.Controls.Add(this.lblNgayDat);
            this.pnlOrderInfo.Controls.Add(this.txtMaDH);
            this.pnlOrderInfo.Controls.Add(this.lblMaDH);
            this.pnlOrderInfo.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlOrderInfo.Size = new System.Drawing.Size(920, 140);

            this.lblMaDH.AutoSize = true;
            this.lblMaDH.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblMaDH.Location = new System.Drawing.Point(16, 12);
            this.lblMaDH.Text = "Mã đơn hàng:";

            this.txtMaDH.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.txtMaDH.Location = new System.Drawing.Point(16, 32);
            this.txtMaDH.ReadOnly = true;
            this.txtMaDH.Size = new System.Drawing.Size(140, 24);

            this.lblNgayDat.AutoSize = true;
            this.lblNgayDat.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblNgayDat.Location = new System.Drawing.Point(172, 12);
            this.lblNgayDat.Text = "Ngày lập đơn:";

            this.txtNgayDat.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtNgayDat.Location = new System.Drawing.Point(172, 32);
            this.txtNgayDat.ReadOnly = true;
            this.txtNgayDat.Size = new System.Drawing.Size(160, 24);

            this.lblTenKH.AutoSize = true;
            this.lblTenKH.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblTenKH.Location = new System.Drawing.Point(348, 12);
            this.lblTenKH.Text = "Tên người nhận (*):";

            this.txtTenKH.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtTenKH.Location = new System.Drawing.Point(348, 32);
            this.txtTenKH.Size = new System.Drawing.Size(300, 24);

            this.lblSDT.AutoSize = true;
            this.lblSDT.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblSDT.Location = new System.Drawing.Point(664, 12);
            this.lblSDT.Text = "Số điện thoại (*):";

            this.txtSDT.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtSDT.Location = new System.Drawing.Point(664, 32);
            this.txtSDT.Size = new System.Drawing.Size(236, 24);

            this.lblDiaChi.AutoSize = true;
            this.lblDiaChi.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblDiaChi.Location = new System.Drawing.Point(16, 70);
            this.lblDiaChi.Text = "Địa chỉ giao hàng (*):";

            this.txtDiaChi.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtDiaChi.Location = new System.Drawing.Point(16, 90);
            this.txtDiaChi.Size = new System.Drawing.Size(520, 24);

            this.lblGhiChu.AutoSize = true;
            this.lblGhiChu.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblGhiChu.Location = new System.Drawing.Point(552, 70);
            this.lblGhiChu.Text = "Ghi chú:";

            this.txtGhiChu.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtGhiChu.Location = new System.Drawing.Point(552, 90);
            this.txtGhiChu.Size = new System.Drawing.Size(348, 24);

            // pnlProductPick
            this.pnlProductPick.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.pnlProductPick.Controls.Add(this.btnXoaSP);
            this.pnlProductPick.Controls.Add(this.btnThemSP);
            this.pnlProductPick.Controls.Add(this.lblThanhTienVal);
            this.pnlProductPick.Controls.Add(this.nudSoLuong);
            this.pnlProductPick.Controls.Add(this.lblSoLuong);
            this.pnlProductPick.Controls.Add(this.lblTonKhoVal);
            this.pnlProductPick.Controls.Add(this.lblDonGiaVal);
            this.pnlProductPick.Controls.Add(this.lblMaSPVal);
            this.pnlProductPick.Controls.Add(this.cboSanPham);
            this.pnlProductPick.Controls.Add(this.lblChonSP);
            this.pnlProductPick.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlProductPick.Size = new System.Drawing.Size(920, 110);

            this.lblChonSP.AutoSize = true;
            this.lblChonSP.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblChonSP.Location = new System.Drawing.Point(16, 12);
            this.lblChonSP.Text = "Chọn sản phẩm:";

            this.cboSanPham.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSanPham.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cboSanPham.Location = new System.Drawing.Point(16, 34);
            this.cboSanPham.Size = new System.Drawing.Size(320, 24);
            this.cboSanPham.SelectedIndexChanged += new System.EventHandler(this.cboSanPham_SelectedIndexChanged);

            this.lblMaSPVal.AutoSize = true;
            this.lblMaSPVal.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblMaSPVal.Location = new System.Drawing.Point(16, 70);
            this.lblMaSPVal.Text = "Mã SP: -";

            this.lblDonGiaVal.AutoSize = true;
            this.lblDonGiaVal.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDonGiaVal.Location = new System.Drawing.Point(140, 70);
            this.lblDonGiaVal.Text = "Đơn giá: 0";

            this.lblTonKhoVal.AutoSize = true;
            this.lblTonKhoVal.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTonKhoVal.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblTonKhoVal.Location = new System.Drawing.Point(310, 70);
            this.lblTonKhoVal.Text = "Tồn kho: 0";

            this.lblSoLuong.AutoSize = true;
            this.lblSoLuong.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblSoLuong.Location = new System.Drawing.Point(355, 12);
            this.lblSoLuong.Text = "Số lượng:";

            this.nudSoLuong.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.nudSoLuong.Location = new System.Drawing.Point(355, 34);
            this.nudSoLuong.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            this.nudSoLuong.Minimum = new decimal(new int[] { 0, 0, 0, 0 });
            this.nudSoLuong.Size = new System.Drawing.Size(90, 24);
            this.nudSoLuong.Value = new decimal(new int[] { 1, 0, 0, 0 });
            this.nudSoLuong.ValueChanged += new System.EventHandler(this.nudSoLuong_ValueChanged);

            this.lblThanhTienVal.AutoSize = true;
            this.lblThanhTienVal.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblThanhTienVal.ForeColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.lblThanhTienVal.Location = new System.Drawing.Point(460, 36);
            this.lblThanhTienVal.Text = "Thành tiền: 0 VNĐ";

            this.btnThemSP.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnThemSP.FlatAppearance.BorderSize = 0;
            this.btnThemSP.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThemSP.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnThemSP.ForeColor = System.Drawing.Color.White;
            this.btnThemSP.Location = new System.Drawing.Point(650, 28);
            this.btnThemSP.Size = new System.Drawing.Size(125, 34);
            this.btnThemSP.Text = "Thêm sản phẩm";
            this.btnThemSP.UseVisualStyleBackColor = false;
            this.btnThemSP.Click += new System.EventHandler(this.btnThemSP_Click);

            this.btnXoaSP.BackColor = System.Drawing.Color.FromArgb(249, 115, 22);
            this.btnXoaSP.FlatAppearance.BorderSize = 0;
            this.btnXoaSP.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXoaSP.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnXoaSP.ForeColor = System.Drawing.Color.White;
            this.btnXoaSP.Location = new System.Drawing.Point(785, 28);
            this.btnXoaSP.Size = new System.Drawing.Size(115, 34);
            this.btnXoaSP.Text = "Xóa sản phẩm";
            this.btnXoaSP.UseVisualStyleBackColor = false;
            this.btnXoaSP.Click += new System.EventHandler(this.btnXoaSP_Click);

            // dgvChiTiet
            this.dgvChiTiet.AllowUserToAddRows = false;
            this.dgvChiTiet.AllowUserToDeleteRows = false;
            this.dgvChiTiet.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvChiTiet.BackgroundColor = System.Drawing.Color.White;
            this.dgvChiTiet.ColumnHeadersHeight = 34;
            this.dgvChiTiet.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvChiTiet.ReadOnly = true;
            this.dgvChiTiet.RowHeadersVisible = false;
            this.dgvChiTiet.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;

            // pnlBottom
            this.pnlBottom.BackColor = System.Drawing.Color.White;
            this.pnlBottom.Controls.Add(this.btnHuy);
            this.pnlBottom.Controls.Add(this.btnLuu);
            this.pnlBottom.Controls.Add(this.lblTongTien);
            this.pnlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBottom.Size = new System.Drawing.Size(920, 62);

            this.lblTongTien.AutoSize = true;
            this.lblTongTien.Font = new System.Drawing.Font("Segoe UI", 12.5F, System.Drawing.FontStyle.Bold);
            this.lblTongTien.ForeColor = System.Drawing.Color.FromArgb(234, 88, 12);
            this.lblTongTien.Location = new System.Drawing.Point(16, 18);
            this.lblTongTien.Text = "Tổng tiền đơn hàng: 0 VNĐ";

            this.btnLuu.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnLuu.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnLuu.FlatAppearance.BorderSize = 0;
            this.btnLuu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLuu.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnLuu.ForeColor = System.Drawing.Color.White;
            this.btnLuu.Location = new System.Drawing.Point(640, 12);
            this.btnLuu.Size = new System.Drawing.Size(140, 38);
            this.btnLuu.Text = "Lưu đơn hàng";
            this.btnLuu.UseVisualStyleBackColor = false;
            this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);

            this.btnHuy.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnHuy.BackColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.btnHuy.FlatAppearance.BorderSize = 0;
            this.btnHuy.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHuy.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnHuy.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.btnHuy.Location = new System.Drawing.Point(792, 12);
            this.btnHuy.Size = new System.Drawing.Size(108, 38);
            this.btnHuy.Text = "Hủy";
            this.btnHuy.UseVisualStyleBackColor = false;
            this.btnHuy.Click += new System.EventHandler(this.btnHuy_Click);

            // FrmTaoDonHang
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.ClientSize = new System.Drawing.Size(920, 620);
            this.Controls.Add(this.dgvChiTiet);
            this.Controls.Add(this.pnlBottom);
            this.Controls.Add(this.pnlProductPick);
            this.Controls.Add(this.pnlOrderInfo);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "FrmTaoDonHang";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Tạo đơn hàng mới";
            this.Load += new System.EventHandler(this.FrmTaoDonHang_Load);
            this.pnlOrderInfo.ResumeLayout(false);
            this.pnlOrderInfo.PerformLayout();
            this.pnlProductPick.ResumeLayout(false);
            this.pnlProductPick.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudSoLuong)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvChiTiet)).EndInit();
            this.pnlBottom.ResumeLayout(false);
            this.pnlBottom.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
