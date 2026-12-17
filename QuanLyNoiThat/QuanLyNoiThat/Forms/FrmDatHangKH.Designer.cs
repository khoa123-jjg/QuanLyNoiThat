namespace QuanLyNoiThat.Forms
{
    partial class FrmDatHangKH
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlInfo;
        private System.Windows.Forms.Label lblChonDiaChi;
        private System.Windows.Forms.ComboBox cboDiaChi;
        private System.Windows.Forms.Label lblTenNguoiNhan;
        private System.Windows.Forms.TextBox txtTenNguoiNhan;
        private System.Windows.Forms.Label lblSDT;
        private System.Windows.Forms.TextBox txtSDT;
        private System.Windows.Forms.Label lblDiaChi;
        private System.Windows.Forms.TextBox txtDiaChi;
        private System.Windows.Forms.Label lblPhuongThuc;
        private System.Windows.Forms.ComboBox cboPhuongThuc;
        private System.Windows.Forms.Label lblGhiChu;
        private System.Windows.Forms.TextBox txtGhiChu;
        private System.Windows.Forms.DataGridView dgvGioHang;
        private System.Windows.Forms.Panel pnlBottom;
        private System.Windows.Forms.Label lblTongTien;
        private System.Windows.Forms.Button btnXacNhan;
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
            this.pnlInfo = new System.Windows.Forms.Panel();
            this.cboDiaChi = new System.Windows.Forms.ComboBox();
            this.lblChonDiaChi = new System.Windows.Forms.Label();
            this.txtGhiChu = new System.Windows.Forms.TextBox();
            this.lblGhiChu = new System.Windows.Forms.Label();
            this.cboPhuongThuc = new System.Windows.Forms.ComboBox();
            this.lblPhuongThuc = new System.Windows.Forms.Label();
            this.txtDiaChi = new System.Windows.Forms.TextBox();
            this.lblDiaChi = new System.Windows.Forms.Label();
            this.txtSDT = new System.Windows.Forms.TextBox();
            this.lblSDT = new System.Windows.Forms.Label();
            this.txtTenNguoiNhan = new System.Windows.Forms.TextBox();
            this.lblTenNguoiNhan = new System.Windows.Forms.Label();
            this.dgvGioHang = new System.Windows.Forms.DataGridView();
            this.pnlBottom = new System.Windows.Forms.Panel();
            this.btnHuy = new System.Windows.Forms.Button();
            this.btnXacNhan = new System.Windows.Forms.Button();
            this.lblTongTien = new System.Windows.Forms.Label();
            this.pnlInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGioHang)).BeginInit();
            this.pnlBottom.SuspendLayout();
            this.SuspendLayout();

            this.pnlInfo.BackColor = System.Drawing.Color.White;
            this.pnlInfo.Controls.Add(this.cboDiaChi);
            this.pnlInfo.Controls.Add(this.lblChonDiaChi);
            this.pnlInfo.Controls.Add(this.txtGhiChu);
            this.pnlInfo.Controls.Add(this.lblGhiChu);
            this.pnlInfo.Controls.Add(this.cboPhuongThuc);
            this.pnlInfo.Controls.Add(this.lblPhuongThuc);
            this.pnlInfo.Controls.Add(this.txtDiaChi);
            this.pnlInfo.Controls.Add(this.lblDiaChi);
            this.pnlInfo.Controls.Add(this.txtSDT);
            this.pnlInfo.Controls.Add(this.lblSDT);
            this.pnlInfo.Controls.Add(this.txtTenNguoiNhan);
            this.pnlInfo.Controls.Add(this.lblTenNguoiNhan);
            this.pnlInfo.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlInfo.Size = new System.Drawing.Size(780, 236);

            this.lblChonDiaChi.AutoSize = true;
            this.lblChonDiaChi.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblChonDiaChi.Location = new System.Drawing.Point(16, 10);
            this.lblChonDiaChi.Text = "Chọn địa chỉ đã lưu:";

            this.cboDiaChi.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDiaChi.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cboDiaChi.Location = new System.Drawing.Point(155, 8);
            this.cboDiaChi.Size = new System.Drawing.Size(605, 24);
            this.cboDiaChi.SelectedIndexChanged += new System.EventHandler(this.cboDiaChi_SelectedIndexChanged);

            this.lblTenNguoiNhan.AutoSize = true;
            this.lblTenNguoiNhan.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblTenNguoiNhan.Location = new System.Drawing.Point(16, 44);
            this.lblTenNguoiNhan.Text = "Tên người nhận (*):";

            this.txtTenNguoiNhan.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtTenNguoiNhan.Location = new System.Drawing.Point(16, 66);
            this.txtTenNguoiNhan.Size = new System.Drawing.Size(360, 25);

            this.lblSDT.AutoSize = true;
            this.lblSDT.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblSDT.Location = new System.Drawing.Point(396, 44);
            this.lblSDT.Text = "Số điện thoại (*):";

            this.txtSDT.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtSDT.Location = new System.Drawing.Point(396, 66);
            this.txtSDT.Size = new System.Drawing.Size(364, 25);

            this.lblDiaChi.AutoSize = true;
            this.lblDiaChi.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblDiaChi.Location = new System.Drawing.Point(16, 100);
            this.lblDiaChi.Text = "Địa chỉ giao hàng (*):";

            this.txtDiaChi.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtDiaChi.Location = new System.Drawing.Point(16, 122);
            this.txtDiaChi.Size = new System.Drawing.Size(744, 25);

            this.lblPhuongThuc.AutoSize = true;
            this.lblPhuongThuc.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblPhuongThuc.Location = new System.Drawing.Point(16, 158);
            this.lblPhuongThuc.Text = "Phương thức thanh toán:";

            this.cboPhuongThuc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPhuongThuc.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboPhuongThuc.Location = new System.Drawing.Point(16, 180);
            this.cboPhuongThuc.Size = new System.Drawing.Size(320, 25);

            this.lblGhiChu.AutoSize = true;
            this.lblGhiChu.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblGhiChu.Location = new System.Drawing.Point(356, 158);
            this.lblGhiChu.Text = "Ghi chú:";

            this.txtGhiChu.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtGhiChu.Location = new System.Drawing.Point(356, 180);
            this.txtGhiChu.Size = new System.Drawing.Size(404, 25);

            this.dgvGioHang.AllowUserToAddRows = false;
            this.dgvGioHang.AllowUserToDeleteRows = false;
            this.dgvGioHang.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvGioHang.BackgroundColor = System.Drawing.Color.White;
            this.dgvGioHang.ColumnHeadersHeight = 34;
            this.dgvGioHang.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvGioHang.ReadOnly = true;
            this.dgvGioHang.RowHeadersVisible = false;
            this.dgvGioHang.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;

            this.pnlBottom.BackColor = System.Drawing.Color.White;
            this.pnlBottom.Controls.Add(this.btnHuy);
            this.pnlBottom.Controls.Add(this.btnXacNhan);
            this.pnlBottom.Controls.Add(this.lblTongTien);
            this.pnlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBottom.Size = new System.Drawing.Size(780, 62);

            this.lblTongTien.AutoSize = true;
            this.lblTongTien.Font = new System.Drawing.Font("Segoe UI", 12.5F, System.Drawing.FontStyle.Bold);
            this.lblTongTien.ForeColor = System.Drawing.Color.FromArgb(234, 88, 12);
            this.lblTongTien.Location = new System.Drawing.Point(16, 18);
            this.lblTongTien.Text = "Tổng thanh toán: 0 VNĐ";

            this.btnXacNhan.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnXacNhan.FlatAppearance.BorderSize = 0;
            this.btnXacNhan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXacNhan.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnXacNhan.ForeColor = System.Drawing.Color.White;
            this.btnXacNhan.Location = new System.Drawing.Point(488, 12);
            this.btnXacNhan.Size = new System.Drawing.Size(160, 38);
            this.btnXacNhan.Text = "Xác nhận đặt hàng";
            this.btnXacNhan.UseVisualStyleBackColor = false;
            this.btnXacNhan.Click += new System.EventHandler(this.btnXacNhan_Click);

            this.btnHuy.BackColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.btnHuy.FlatAppearance.BorderSize = 0;
            this.btnHuy.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHuy.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnHuy.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.btnHuy.Location = new System.Drawing.Point(660, 12);
            this.btnHuy.Size = new System.Drawing.Size(100, 38);
            this.btnHuy.Text = "Hủy";
            this.btnHuy.UseVisualStyleBackColor = false;
            this.btnHuy.Click += new System.EventHandler(this.btnHuy_Click);

            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(780, 520);
            this.Controls.Add(this.dgvGioHang);
            this.Controls.Add(this.pnlBottom);
            this.Controls.Add(this.pnlInfo);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "FrmDatHangKH";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Đặt hàng";
            this.Load += new System.EventHandler(this.FrmDatHangKH_Load);
            this.pnlInfo.ResumeLayout(false);
            this.pnlInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGioHang)).EndInit();
            this.pnlBottom.ResumeLayout(false);
            this.pnlBottom.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
