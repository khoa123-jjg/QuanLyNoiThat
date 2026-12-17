namespace QuanLyNoiThat.Forms
{
    partial class UC_PhieuXuat
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TabControl tabPhieuXuat;
        private System.Windows.Forms.TabPage tabDonCanXuat;
        private System.Windows.Forms.TabPage tabDanhSachPhieu;

        // Tab Don can xuat
        private System.Windows.Forms.Panel pnlOrderTop;
        private System.Windows.Forms.Label lblKho;
        private System.Windows.Forms.ComboBox cboKho;
        private System.Windows.Forms.Button btnTiepNhanDon;
        private System.Windows.Forms.Button btnLapPhieuXuat;
        private System.Windows.Forms.Button btnLamMoiDon;
        private System.Windows.Forms.DataGridView dgvDonCanXuat;

        // Tab Danh sach phieu xuat
        private System.Windows.Forms.Panel pnlExportTop;
        private System.Windows.Forms.TextBox txtTimMaPX;
        private System.Windows.Forms.Button btnTimPX;
        private System.Windows.Forms.ComboBox cboTrangThaiPX;
        private System.Windows.Forms.Button btnXemChiTietPX;
        private System.Windows.Forms.Button btnXacNhanXuat;
        private System.Windows.Forms.Button btnLamMoiPX;
        private System.Windows.Forms.DataGridView dgvPhieuXuat;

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
            this.tabPhieuXuat = new System.Windows.Forms.TabControl();
            this.tabDonCanXuat = new System.Windows.Forms.TabPage();
            this.dgvDonCanXuat = new System.Windows.Forms.DataGridView();
            this.pnlOrderTop = new System.Windows.Forms.Panel();
            this.btnLamMoiDon = new System.Windows.Forms.Button();
            this.btnLapPhieuXuat = new System.Windows.Forms.Button();
            this.btnTiepNhanDon = new System.Windows.Forms.Button();
            this.cboKho = new System.Windows.Forms.ComboBox();
            this.lblKho = new System.Windows.Forms.Label();
            this.tabDanhSachPhieu = new System.Windows.Forms.TabPage();
            this.dgvPhieuXuat = new System.Windows.Forms.DataGridView();
            this.pnlExportTop = new System.Windows.Forms.Panel();
            this.btnLamMoiPX = new System.Windows.Forms.Button();
            this.btnXacNhanXuat = new System.Windows.Forms.Button();
            this.btnXemChiTietPX = new System.Windows.Forms.Button();
            this.cboTrangThaiPX = new System.Windows.Forms.ComboBox();
            this.btnTimPX = new System.Windows.Forms.Button();
            this.txtTimMaPX = new System.Windows.Forms.TextBox();
            this.tabPhieuXuat.SuspendLayout();
            this.tabDonCanXuat.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDonCanXuat)).BeginInit();
            this.pnlOrderTop.SuspendLayout();
            this.tabDanhSachPhieu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPhieuXuat)).BeginInit();
            this.pnlExportTop.SuspendLayout();
            this.SuspendLayout();

            this.tabPhieuXuat.Controls.Add(this.tabDonCanXuat);
            this.tabPhieuXuat.Controls.Add(this.tabDanhSachPhieu);
            this.tabPhieuXuat.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabPhieuXuat.Font = new System.Drawing.Font("Segoe UI", 10F);

            // tabDonCanXuat
            this.tabDonCanXuat.BackColor = System.Drawing.Color.White;
            this.tabDonCanXuat.Controls.Add(this.dgvDonCanXuat);
            this.tabDonCanXuat.Controls.Add(this.pnlOrderTop);
            this.tabDonCanXuat.Text = "Đơn hàng cần chuẩn bị / xuất kho";

            this.pnlOrderTop.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.pnlOrderTop.Controls.Add(this.btnLamMoiDon);
            this.pnlOrderTop.Controls.Add(this.btnLapPhieuXuat);
            this.pnlOrderTop.Controls.Add(this.btnTiepNhanDon);
            this.pnlOrderTop.Controls.Add(this.cboKho);
            this.pnlOrderTop.Controls.Add(this.lblKho);
            this.pnlOrderTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlOrderTop.Size = new System.Drawing.Size(1010, 62);

            this.lblKho.AutoSize = true;
            this.lblKho.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblKho.Location = new System.Drawing.Point(16, 20);
            this.lblKho.Text = "Kho xuất:";

            this.cboKho.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboKho.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cboKho.Location = new System.Drawing.Point(85, 16);
            this.cboKho.Size = new System.Drawing.Size(220, 24);

            this.btnTiepNhanDon.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnTiepNhanDon.FlatAppearance.BorderSize = 0;
            this.btnTiepNhanDon.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTiepNhanDon.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnTiepNhanDon.ForeColor = System.Drawing.Color.White;
            this.btnTiepNhanDon.Location = new System.Drawing.Point(325, 13);
            this.btnTiepNhanDon.Size = new System.Drawing.Size(195, 36);
            this.btnTiepNhanDon.Text = "Tiếp nhận đơn (Chuẩn bị)";
            this.btnTiepNhanDon.UseVisualStyleBackColor = false;
            this.btnTiepNhanDon.Click += new System.EventHandler(this.btnTiepNhanDon_Click);

            this.btnLapPhieuXuat.BackColor = System.Drawing.Color.FromArgb(249, 115, 22);
            this.btnLapPhieuXuat.FlatAppearance.BorderSize = 0;
            this.btnLapPhieuXuat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLapPhieuXuat.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnLapPhieuXuat.ForeColor = System.Drawing.Color.White;
            this.btnLapPhieuXuat.Location = new System.Drawing.Point(532, 13);
            this.btnLapPhieuXuat.Size = new System.Drawing.Size(160, 36);
            this.btnLapPhieuXuat.Text = "Lập phiếu xuất";
            this.btnLapPhieuXuat.UseVisualStyleBackColor = false;
            this.btnLapPhieuXuat.Click += new System.EventHandler(this.btnLapPhieuXuat_Click);

            this.btnLamMoiDon.BackColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.btnLamMoiDon.FlatAppearance.BorderSize = 0;
            this.btnLamMoiDon.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLamMoiDon.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnLamMoiDon.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.btnLamMoiDon.Location = new System.Drawing.Point(704, 13);
            this.btnLamMoiDon.Size = new System.Drawing.Size(105, 36);
            this.btnLamMoiDon.Text = "Làm mới";
            this.btnLamMoiDon.UseVisualStyleBackColor = false;
            this.btnLamMoiDon.Click += new System.EventHandler(this.btnLamMoiDon_Click);

            this.dgvDonCanXuat.AllowUserToAddRows = false;
            this.dgvDonCanXuat.AllowUserToDeleteRows = false;
            this.dgvDonCanXuat.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDonCanXuat.BackgroundColor = System.Drawing.Color.White;
            this.dgvDonCanXuat.ColumnHeadersHeight = 36;
            this.dgvDonCanXuat.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvDonCanXuat.ReadOnly = true;
            this.dgvDonCanXuat.RowHeadersVisible = false;
            this.dgvDonCanXuat.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;

            // tabDanhSachPhieu
            this.tabDanhSachPhieu.BackColor = System.Drawing.Color.White;
            this.tabDanhSachPhieu.Controls.Add(this.dgvPhieuXuat);
            this.tabDanhSachPhieu.Controls.Add(this.pnlExportTop);
            this.tabDanhSachPhieu.Text = "Danh sách phiếu xuất kho";

            this.pnlExportTop.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.pnlExportTop.Controls.Add(this.btnLamMoiPX);
            this.pnlExportTop.Controls.Add(this.btnXacNhanXuat);
            this.pnlExportTop.Controls.Add(this.btnXemChiTietPX);
            this.pnlExportTop.Controls.Add(this.cboTrangThaiPX);
            this.pnlExportTop.Controls.Add(this.btnTimPX);
            this.pnlExportTop.Controls.Add(this.txtTimMaPX);
            this.pnlExportTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlExportTop.Size = new System.Drawing.Size(1010, 62);

            this.txtTimMaPX.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtTimMaPX.Location = new System.Drawing.Point(16, 17);
            this.txtTimMaPX.Size = new System.Drawing.Size(180, 25);

            this.btnTimPX.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnTimPX.FlatAppearance.BorderSize = 0;
            this.btnTimPX.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTimPX.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnTimPX.ForeColor = System.Drawing.Color.White;
            this.btnTimPX.Location = new System.Drawing.Point(206, 15);
            this.btnTimPX.Size = new System.Drawing.Size(95, 32);
            this.btnTimPX.Text = "Tìm kiếm";
            this.btnTimPX.UseVisualStyleBackColor = false;
            this.btnTimPX.Click += new System.EventHandler(this.btnTimPX_Click);

            this.cboTrangThaiPX.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTrangThaiPX.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cboTrangThaiPX.Location = new System.Drawing.Point(314, 17);
            this.cboTrangThaiPX.Size = new System.Drawing.Size(145, 24);
            this.cboTrangThaiPX.SelectedIndexChanged += new System.EventHandler(this.cboTrangThaiPX_SelectedIndexChanged);

            this.btnXemChiTietPX.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.btnXemChiTietPX.FlatAppearance.BorderSize = 0;
            this.btnXemChiTietPX.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXemChiTietPX.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnXemChiTietPX.ForeColor = System.Drawing.Color.White;
            this.btnXemChiTietPX.Location = new System.Drawing.Point(476, 13);
            this.btnXemChiTietPX.Size = new System.Drawing.Size(125, 36);
            this.btnXemChiTietPX.Text = "Xem chi tiết";
            this.btnXemChiTietPX.UseVisualStyleBackColor = false;
            this.btnXemChiTietPX.Click += new System.EventHandler(this.btnXemChiTietPX_Click);

            this.btnXacNhanXuat.BackColor = System.Drawing.Color.FromArgb(22, 163, 74);
            this.btnXacNhanXuat.FlatAppearance.BorderSize = 0;
            this.btnXacNhanXuat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXacNhanXuat.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnXacNhanXuat.ForeColor = System.Drawing.Color.White;
            this.btnXacNhanXuat.Location = new System.Drawing.Point(612, 13);
            this.btnXacNhanXuat.Size = new System.Drawing.Size(175, 36);
            this.btnXacNhanXuat.Text = "Xác nhận xuất kho";
            this.btnXacNhanXuat.UseVisualStyleBackColor = false;
            this.btnXacNhanXuat.Click += new System.EventHandler(this.btnXacNhanXuat_Click);

            this.btnLamMoiPX.BackColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.btnLamMoiPX.FlatAppearance.BorderSize = 0;
            this.btnLamMoiPX.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLamMoiPX.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnLamMoiPX.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.btnLamMoiPX.Location = new System.Drawing.Point(798, 13);
            this.btnLamMoiPX.Size = new System.Drawing.Size(100, 36);
            this.btnLamMoiPX.Text = "Làm mới";
            this.btnLamMoiPX.UseVisualStyleBackColor = false;
            this.btnLamMoiPX.Click += new System.EventHandler(this.btnLamMoiPX_Click);

            this.dgvPhieuXuat.AllowUserToAddRows = false;
            this.dgvPhieuXuat.AllowUserToDeleteRows = false;
            this.dgvPhieuXuat.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPhieuXuat.BackgroundColor = System.Drawing.Color.White;
            this.dgvPhieuXuat.ColumnHeadersHeight = 36;
            this.dgvPhieuXuat.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvPhieuXuat.ReadOnly = true;
            this.dgvPhieuXuat.RowHeadersVisible = false;
            this.dgvPhieuXuat.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPhieuXuat.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvPhieuXuat_CellDoubleClick);

            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.tabPhieuXuat);
            this.Name = "UC_PhieuXuat";
            this.Size = new System.Drawing.Size(1018, 624);
            this.Load += new System.EventHandler(this.UC_PhieuXuat_Load);
            this.tabPhieuXuat.ResumeLayout(false);
            this.tabDonCanXuat.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDonCanXuat)).EndInit();
            this.pnlOrderTop.ResumeLayout(false);
            this.pnlOrderTop.PerformLayout();
            this.tabDanhSachPhieu.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPhieuXuat)).EndInit();
            this.pnlExportTop.ResumeLayout(false);
            this.pnlExportTop.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
