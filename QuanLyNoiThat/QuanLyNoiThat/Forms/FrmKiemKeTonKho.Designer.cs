namespace QuanLyNoiThat.Forms
{
    partial class FrmKiemKeTonKho
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblKho;
        private System.Windows.Forms.ComboBox cboKho;
        private System.Windows.Forms.Label lblSanPham;
        private System.Windows.Forms.ComboBox cboSanPham;
        private System.Windows.Forms.Label lblHeThong;
        private System.Windows.Forms.TextBox txtHeThong;
        private System.Windows.Forms.Label lblThucTe;
        private System.Windows.Forms.NumericUpDown nudThucTe;
        private System.Windows.Forms.Label lblChenhLech;
        private System.Windows.Forms.Label lblLyDo;
        private System.Windows.Forms.TextBox txtLyDo;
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
            this.lblKho = new System.Windows.Forms.Label();
            this.cboKho = new System.Windows.Forms.ComboBox();
            this.lblSanPham = new System.Windows.Forms.Label();
            this.cboSanPham = new System.Windows.Forms.ComboBox();
            this.lblHeThong = new System.Windows.Forms.Label();
            this.txtHeThong = new System.Windows.Forms.TextBox();
            this.lblThucTe = new System.Windows.Forms.Label();
            this.nudThucTe = new System.Windows.Forms.NumericUpDown();
            this.lblChenhLech = new System.Windows.Forms.Label();
            this.lblLyDo = new System.Windows.Forms.Label();
            this.txtLyDo = new System.Windows.Forms.TextBox();
            this.btnXacNhan = new System.Windows.Forms.Button();
            this.btnHuy = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.nudThucTe)).BeginInit();
            this.SuspendLayout();

            this.lblKho.AutoSize = true;
            this.lblKho.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblKho.Location = new System.Drawing.Point(20, 18);
            this.lblKho.Text = "Kho kiểm kê:";

            this.cboKho.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboKho.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboKho.Location = new System.Drawing.Point(20, 40);
            this.cboKho.Size = new System.Drawing.Size(420, 25);

            this.lblSanPham.AutoSize = true;
            this.lblSanPham.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblSanPham.Location = new System.Drawing.Point(20, 76);
            this.lblSanPham.Text = "Sản phẩm:";

            this.cboSanPham.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSanPham.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboSanPham.Location = new System.Drawing.Point(20, 98);
            this.cboSanPham.Size = new System.Drawing.Size(420, 25);
            this.cboSanPham.SelectedIndexChanged += new System.EventHandler(this.cboSanPham_SelectedIndexChanged);

            this.lblHeThong.AutoSize = true;
            this.lblHeThong.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblHeThong.Location = new System.Drawing.Point(20, 136);
            this.lblHeThong.Text = "Số lượng hệ thống:";

            this.txtHeThong.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.txtHeThong.Location = new System.Drawing.Point(20, 158);
            this.txtHeThong.ReadOnly = true;
            this.txtHeThong.Size = new System.Drawing.Size(180, 25);

            this.lblThucTe.AutoSize = true;
            this.lblThucTe.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblThucTe.Location = new System.Drawing.Point(240, 136);
            this.lblThucTe.Text = "Số lượng thực tế:";

            this.nudThucTe.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.nudThucTe.Location = new System.Drawing.Point(240, 158);
            this.nudThucTe.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            this.nudThucTe.Minimum = new decimal(new int[] { 0, 0, 0, 0 });
            this.nudThucTe.Size = new System.Drawing.Size(200, 25);
            this.nudThucTe.ValueChanged += new System.EventHandler(this.nudThucTe_ValueChanged);

            this.lblChenhLech.AutoSize = true;
            this.lblChenhLech.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblChenhLech.ForeColor = System.Drawing.Color.FromArgb(234, 88, 12);
            this.lblChenhLech.Location = new System.Drawing.Point(20, 198);
            this.lblChenhLech.Text = "Chênh lệch: 0";

            this.lblLyDo.AutoSize = true;
            this.lblLyDo.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblLyDo.Location = new System.Drawing.Point(20, 232);
            this.lblLyDo.Text = "Lý do điều chỉnh (*):";

            this.txtLyDo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtLyDo.Location = new System.Drawing.Point(20, 254);
            this.txtLyDo.Size = new System.Drawing.Size(420, 25);

            this.btnXacNhan.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnXacNhan.FlatAppearance.BorderSize = 0;
            this.btnXacNhan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXacNhan.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnXacNhan.ForeColor = System.Drawing.Color.White;
            this.btnXacNhan.Location = new System.Drawing.Point(150, 304);
            this.btnXacNhan.Size = new System.Drawing.Size(175, 38);
            this.btnXacNhan.Text = "Xác nhận điều chỉnh";
            this.btnXacNhan.UseVisualStyleBackColor = false;
            this.btnXacNhan.Click += new System.EventHandler(this.btnXacNhan_Click);

            this.btnHuy.BackColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.btnHuy.FlatAppearance.BorderSize = 0;
            this.btnHuy.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHuy.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnHuy.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.btnHuy.Location = new System.Drawing.Point(338, 304);
            this.btnHuy.Size = new System.Drawing.Size(102, 38);
            this.btnHuy.Text = "Hủy";
            this.btnHuy.UseVisualStyleBackColor = false;
            this.btnHuy.Click += new System.EventHandler(this.btnHuy_Click);

            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(465, 365);
            this.Controls.Add(this.btnHuy);
            this.Controls.Add(this.btnXacNhan);
            this.Controls.Add(this.txtLyDo);
            this.Controls.Add(this.lblLyDo);
            this.Controls.Add(this.lblChenhLech);
            this.Controls.Add(this.nudThucTe);
            this.Controls.Add(this.lblThucTe);
            this.Controls.Add(this.txtHeThong);
            this.Controls.Add(this.lblHeThong);
            this.Controls.Add(this.cboSanPham);
            this.Controls.Add(this.lblSanPham);
            this.Controls.Add(this.cboKho);
            this.Controls.Add(this.lblKho);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "FrmKiemKeTonKho";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Kiểm kê và điều chỉnh tồn kho";
            this.Load += new System.EventHandler(this.FrmKiemKeTonKho_Load);
            ((System.ComponentModel.ISupportInitialize)(this.nudThucTe)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
