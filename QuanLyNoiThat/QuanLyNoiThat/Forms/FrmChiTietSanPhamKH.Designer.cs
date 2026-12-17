namespace QuanLyNoiThat.Forms
{
    partial class FrmChiTietSanPhamKH
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.PictureBox picAnh;
        private System.Windows.Forms.Label lblTenSP;
        private System.Windows.Forms.Label lblMaSP;
        private System.Windows.Forms.Label lblGiaBan;
        private System.Windows.Forms.Label lblTonKho;
        private System.Windows.Forms.Label lblThongSo;
        private System.Windows.Forms.Label lblSoLuong;
        private System.Windows.Forms.NumericUpDown nudSoLuong;
        private System.Windows.Forms.Button btnThemVaoGio;
        private System.Windows.Forms.Button btnDong;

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
            this.picAnh = new System.Windows.Forms.PictureBox();
            this.lblTenSP = new System.Windows.Forms.Label();
            this.lblMaSP = new System.Windows.Forms.Label();
            this.lblGiaBan = new System.Windows.Forms.Label();
            this.lblTonKho = new System.Windows.Forms.Label();
            this.lblThongSo = new System.Windows.Forms.Label();
            this.lblSoLuong = new System.Windows.Forms.Label();
            this.nudSoLuong = new System.Windows.Forms.NumericUpDown();
            this.btnThemVaoGio = new System.Windows.Forms.Button();
            this.btnDong = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.picAnh)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudSoLuong)).BeginInit();
            this.SuspendLayout();

            this.picAnh.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.picAnh.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picAnh.Location = new System.Drawing.Point(20, 20);
            this.picAnh.Size = new System.Drawing.Size(260, 260);
            this.picAnh.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;

            this.lblTenSP.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTenSP.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblTenSP.Location = new System.Drawing.Point(300, 20);
            this.lblTenSP.Size = new System.Drawing.Size(400, 50);

            this.lblMaSP.AutoSize = true;
            this.lblMaSP.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblMaSP.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblMaSP.Location = new System.Drawing.Point(300, 74);

            this.lblGiaBan.AutoSize = true;
            this.lblGiaBan.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblGiaBan.ForeColor = System.Drawing.Color.FromArgb(234, 88, 12);
            this.lblGiaBan.Location = new System.Drawing.Point(300, 102);

            this.lblTonKho.AutoSize = true;
            this.lblTonKho.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblTonKho.ForeColor = System.Drawing.Color.FromArgb(22, 163, 74);
            this.lblTonKho.Location = new System.Drawing.Point(300, 138);

            this.lblThongSo.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblThongSo.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblThongSo.Location = new System.Drawing.Point(300, 168);
            this.lblThongSo.Size = new System.Drawing.Size(400, 112);

            this.lblSoLuong.AutoSize = true;
            this.lblSoLuong.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSoLuong.Location = new System.Drawing.Point(300, 296);
            this.lblSoLuong.Text = "Số lượng mua:";

            this.nudSoLuong.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.nudSoLuong.Location = new System.Drawing.Point(405, 294);
            this.nudSoLuong.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            this.nudSoLuong.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.nudSoLuong.Size = new System.Drawing.Size(80, 25);
            this.nudSoLuong.Value = new decimal(new int[] { 1, 0, 0, 0 });

            this.btnThemVaoGio.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnThemVaoGio.FlatAppearance.BorderSize = 0;
            this.btnThemVaoGio.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThemVaoGio.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnThemVaoGio.ForeColor = System.Drawing.Color.White;
            this.btnThemVaoGio.Location = new System.Drawing.Point(300, 338);
            this.btnThemVaoGio.Size = new System.Drawing.Size(190, 40);
            this.btnThemVaoGio.Text = "Thêm vào giỏ hàng";
            this.btnThemVaoGio.UseVisualStyleBackColor = false;
            this.btnThemVaoGio.Click += new System.EventHandler(this.btnThemVaoGio_Click);

            this.btnDong.BackColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.btnDong.FlatAppearance.BorderSize = 0;
            this.btnDong.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDong.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnDong.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.btnDong.Location = new System.Drawing.Point(504, 338);
            this.btnDong.Size = new System.Drawing.Size(110, 40);
            this.btnDong.Text = "Đóng";
            this.btnDong.UseVisualStyleBackColor = false;
            this.btnDong.Click += new System.EventHandler(this.btnDong_Click);

            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(720, 400);
            this.Controls.Add(this.btnDong);
            this.Controls.Add(this.btnThemVaoGio);
            this.Controls.Add(this.nudSoLuong);
            this.Controls.Add(this.lblSoLuong);
            this.Controls.Add(this.lblThongSo);
            this.Controls.Add(this.lblTonKho);
            this.Controls.Add(this.lblGiaBan);
            this.Controls.Add(this.lblMaSP);
            this.Controls.Add(this.lblTenSP);
            this.Controls.Add(this.picAnh);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "FrmChiTietSanPhamKH";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Chi tiết sản phẩm";
            ((System.ComponentModel.ISupportInitialize)(this.picAnh)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudSoLuong)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
