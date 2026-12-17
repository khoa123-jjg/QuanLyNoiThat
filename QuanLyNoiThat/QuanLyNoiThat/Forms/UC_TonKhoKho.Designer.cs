namespace QuanLyNoiThat.Forms
{
    partial class UC_TonKhoKho
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TabControl tabTonKho;
        private System.Windows.Forms.TabPage tabTonHienTai;
        private System.Windows.Forms.TabPage tabSapHet;
        private System.Windows.Forms.TabPage tabLichSu;

        // Tab Ton hien tai
        private System.Windows.Forms.Panel pnlTonTop;
        private System.Windows.Forms.TextBox txtTimSP;
        private System.Windows.Forms.Button btnTimSP;
        private System.Windows.Forms.ComboBox cboKho;
        private System.Windows.Forms.Button btnKiemKe;
        private System.Windows.Forms.Button btnXemLichSuSP;
        private System.Windows.Forms.Button btnLamMoiTon;
        private System.Windows.Forms.DataGridView dgvTonKho;

        // Tab Sap het
        private System.Windows.Forms.Panel pnlSapHetTop;
        private System.Windows.Forms.Label lblSapHetInfo;
        private System.Windows.Forms.Button btnLamMoiSapHet;
        private System.Windows.Forms.DataGridView dgvSapHet;

        // Tab Lich su
        private System.Windows.Forms.Panel pnlLichSuTop;
        private System.Windows.Forms.TextBox txtTimLS;
        private System.Windows.Forms.Button btnTimLS;
        private System.Windows.Forms.ComboBox cboLoaiGD;
        private System.Windows.Forms.Button btnLamMoiLS;
        private System.Windows.Forms.DataGridView dgvLichSu;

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
            this.tabTonKho = new System.Windows.Forms.TabControl();
            this.tabTonHienTai = new System.Windows.Forms.TabPage();
            this.dgvTonKho = new System.Windows.Forms.DataGridView();
            this.pnlTonTop = new System.Windows.Forms.Panel();
            this.btnLamMoiTon = new System.Windows.Forms.Button();
            this.btnXemLichSuSP = new System.Windows.Forms.Button();
            this.btnKiemKe = new System.Windows.Forms.Button();
            this.cboKho = new System.Windows.Forms.ComboBox();
            this.btnTimSP = new System.Windows.Forms.Button();
            this.txtTimSP = new System.Windows.Forms.TextBox();
            this.tabSapHet = new System.Windows.Forms.TabPage();
            this.dgvSapHet = new System.Windows.Forms.DataGridView();
            this.pnlSapHetTop = new System.Windows.Forms.Panel();
            this.btnLamMoiSapHet = new System.Windows.Forms.Button();
            this.lblSapHetInfo = new System.Windows.Forms.Label();
            this.tabLichSu = new System.Windows.Forms.TabPage();
            this.dgvLichSu = new System.Windows.Forms.DataGridView();
            this.pnlLichSuTop = new System.Windows.Forms.Panel();
            this.btnLamMoiLS = new System.Windows.Forms.Button();
            this.cboLoaiGD = new System.Windows.Forms.ComboBox();
            this.btnTimLS = new System.Windows.Forms.Button();
            this.txtTimLS = new System.Windows.Forms.TextBox();
            this.tabTonKho.SuspendLayout();
            this.tabTonHienTai.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTonKho)).BeginInit();
            this.pnlTonTop.SuspendLayout();
            this.tabSapHet.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSapHet)).BeginInit();
            this.pnlSapHetTop.SuspendLayout();
            this.tabLichSu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLichSu)).BeginInit();
            this.pnlLichSuTop.SuspendLayout();
            this.SuspendLayout();

            this.tabTonKho.Controls.Add(this.tabTonHienTai);
            this.tabTonKho.Controls.Add(this.tabSapHet);
            this.tabTonKho.Controls.Add(this.tabLichSu);
            this.tabTonKho.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabTonKho.Font = new System.Drawing.Font("Segoe UI", 10F);

            // Tab 1: Ton hien tai
            this.tabTonHienTai.BackColor = System.Drawing.Color.White;
            this.tabTonHienTai.Controls.Add(this.dgvTonKho);
            this.tabTonHienTai.Controls.Add(this.pnlTonTop);
            this.tabTonHienTai.Text = "Tồn kho hiện tại";

            this.pnlTonTop.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.pnlTonTop.Controls.Add(this.btnLamMoiTon);
            this.pnlTonTop.Controls.Add(this.btnXemLichSuSP);
            this.pnlTonTop.Controls.Add(this.btnKiemKe);
            this.pnlTonTop.Controls.Add(this.cboKho);
            this.pnlTonTop.Controls.Add(this.btnTimSP);
            this.pnlTonTop.Controls.Add(this.txtTimSP);
            this.pnlTonTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTonTop.Size = new System.Drawing.Size(1010, 62);

            this.txtTimSP.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtTimSP.Location = new System.Drawing.Point(12, 17);
            this.txtTimSP.Size = new System.Drawing.Size(185, 25);

            this.btnTimSP.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnTimSP.FlatAppearance.BorderSize = 0;
            this.btnTimSP.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTimSP.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnTimSP.ForeColor = System.Drawing.Color.White;
            this.btnTimSP.Location = new System.Drawing.Point(206, 15);
            this.btnTimSP.Size = new System.Drawing.Size(90, 32);
            this.btnTimSP.Text = "Tìm kiếm";
            this.btnTimSP.UseVisualStyleBackColor = false;
            this.btnTimSP.Click += new System.EventHandler(this.btnTimSP_Click);

            this.cboKho.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboKho.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cboKho.Location = new System.Drawing.Point(308, 17);
            this.cboKho.Size = new System.Drawing.Size(175, 24);
            this.cboKho.SelectedIndexChanged += new System.EventHandler(this.cboKho_SelectedIndexChanged);

            this.btnKiemKe.BackColor = System.Drawing.Color.FromArgb(249, 115, 22);
            this.btnKiemKe.FlatAppearance.BorderSize = 0;
            this.btnKiemKe.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKiemKe.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnKiemKe.ForeColor = System.Drawing.Color.White;
            this.btnKiemKe.Location = new System.Drawing.Point(498, 13);
            this.btnKiemKe.Size = new System.Drawing.Size(185, 36);
            this.btnKiemKe.Text = "Kiểm kê & Điều chỉnh";
            this.btnKiemKe.UseVisualStyleBackColor = false;
            this.btnKiemKe.Click += new System.EventHandler(this.btnKiemKe_Click);

            this.btnXemLichSuSP.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.btnXemLichSuSP.FlatAppearance.BorderSize = 0;
            this.btnXemLichSuSP.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXemLichSuSP.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnXemLichSuSP.ForeColor = System.Drawing.Color.White;
            this.btnXemLichSuSP.Location = new System.Drawing.Point(695, 13);
            this.btnXemLichSuSP.Size = new System.Drawing.Size(150, 36);
            this.btnXemLichSuSP.Text = "Lịch sử SP chọn";
            this.btnXemLichSuSP.UseVisualStyleBackColor = false;
            this.btnXemLichSuSP.Click += new System.EventHandler(this.btnXemLichSuSP_Click);

            this.btnLamMoiTon.BackColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.btnLamMoiTon.FlatAppearance.BorderSize = 0;
            this.btnLamMoiTon.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLamMoiTon.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnLamMoiTon.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.btnLamMoiTon.Location = new System.Drawing.Point(858, 13);
            this.btnLamMoiTon.Size = new System.Drawing.Size(100, 36);
            this.btnLamMoiTon.Text = "Làm mới";
            this.btnLamMoiTon.UseVisualStyleBackColor = false;
            this.btnLamMoiTon.Click += new System.EventHandler(this.btnLamMoiTon_Click);

            this.dgvTonKho.AllowUserToAddRows = false;
            this.dgvTonKho.AllowUserToDeleteRows = false;
            this.dgvTonKho.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTonKho.BackgroundColor = System.Drawing.Color.White;
            this.dgvTonKho.ColumnHeadersHeight = 36;
            this.dgvTonKho.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvTonKho.ReadOnly = true;
            this.dgvTonKho.RowHeadersVisible = false;
            this.dgvTonKho.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;

            // Tab 2: Sap het
            this.tabSapHet.BackColor = System.Drawing.Color.White;
            this.tabSapHet.Controls.Add(this.dgvSapHet);
            this.tabSapHet.Controls.Add(this.pnlSapHetTop);
            this.tabSapHet.Text = "Hàng sắp hết (<= 10)";

            this.pnlSapHetTop.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.pnlSapHetTop.Controls.Add(this.btnLamMoiSapHet);
            this.pnlSapHetTop.Controls.Add(this.lblSapHetInfo);
            this.pnlSapHetTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSapHetTop.Size = new System.Drawing.Size(1010, 56);

            this.lblSapHetInfo.AutoSize = true;
            this.lblSapHetInfo.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblSapHetInfo.ForeColor = System.Drawing.Color.FromArgb(234, 88, 12);
            this.lblSapHetInfo.Location = new System.Drawing.Point(16, 17);
            this.lblSapHetInfo.Text = "Danh sách sản phẩm có số lượng tồn <= 10 cần nhập thêm";

            this.btnLamMoiSapHet.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnLamMoiSapHet.FlatAppearance.BorderSize = 0;
            this.btnLamMoiSapHet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLamMoiSapHet.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnLamMoiSapHet.ForeColor = System.Drawing.Color.White;
            this.btnLamMoiSapHet.Location = new System.Drawing.Point(860, 11);
            this.btnLamMoiSapHet.Size = new System.Drawing.Size(110, 34);
            this.btnLamMoiSapHet.Text = "Làm mới";
            this.btnLamMoiSapHet.UseVisualStyleBackColor = false;
            this.btnLamMoiSapHet.Click += new System.EventHandler(this.btnLamMoiSapHet_Click);

            this.dgvSapHet.AllowUserToAddRows = false;
            this.dgvSapHet.AllowUserToDeleteRows = false;
            this.dgvSapHet.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSapHet.BackgroundColor = System.Drawing.Color.White;
            this.dgvSapHet.ColumnHeadersHeight = 36;
            this.dgvSapHet.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvSapHet.ReadOnly = true;
            this.dgvSapHet.RowHeadersVisible = false;
            this.dgvSapHet.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;

            // Tab 3: Lich su
            this.tabLichSu.BackColor = System.Drawing.Color.White;
            this.tabLichSu.Controls.Add(this.dgvLichSu);
            this.tabLichSu.Controls.Add(this.pnlLichSuTop);
            this.tabLichSu.Text = "Lịch sử nhập / xuất / điều chỉnh";

            this.pnlLichSuTop.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.pnlLichSuTop.Controls.Add(this.btnLamMoiLS);
            this.pnlLichSuTop.Controls.Add(this.cboLoaiGD);
            this.pnlLichSuTop.Controls.Add(this.btnTimLS);
            this.pnlLichSuTop.Controls.Add(this.txtTimLS);
            this.pnlLichSuTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlLichSuTop.Size = new System.Drawing.Size(1010, 58);

            this.txtTimLS.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtTimLS.Location = new System.Drawing.Point(16, 15);
            this.txtTimLS.Size = new System.Drawing.Size(240, 25);

            this.btnTimLS.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnTimLS.FlatAppearance.BorderSize = 0;
            this.btnTimLS.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTimLS.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnTimLS.ForeColor = System.Drawing.Color.White;
            this.btnTimLS.Location = new System.Drawing.Point(268, 13);
            this.btnTimLS.Size = new System.Drawing.Size(100, 32);
            this.btnTimLS.Text = "Tìm kiếm";
            this.btnTimLS.UseVisualStyleBackColor = false;
            this.btnTimLS.Click += new System.EventHandler(this.btnTimLS_Click);

            this.cboLoaiGD.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLoaiGD.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cboLoaiGD.Location = new System.Drawing.Point(385, 15);
            this.cboLoaiGD.Size = new System.Drawing.Size(180, 24);
            this.cboLoaiGD.SelectedIndexChanged += new System.EventHandler(this.cboLoaiGD_SelectedIndexChanged);

            this.btnLamMoiLS.BackColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.btnLamMoiLS.FlatAppearance.BorderSize = 0;
            this.btnLamMoiLS.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLamMoiLS.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnLamMoiLS.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.btnLamMoiLS.Location = new System.Drawing.Point(580, 13);
            this.btnLamMoiLS.Size = new System.Drawing.Size(100, 32);
            this.btnLamMoiLS.Text = "Làm mới";
            this.btnLamMoiLS.UseVisualStyleBackColor = false;
            this.btnLamMoiLS.Click += new System.EventHandler(this.btnLamMoiLS_Click);

            this.dgvLichSu.AllowUserToAddRows = false;
            this.dgvLichSu.AllowUserToDeleteRows = false;
            this.dgvLichSu.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvLichSu.BackgroundColor = System.Drawing.Color.White;
            this.dgvLichSu.ColumnHeadersHeight = 36;
            this.dgvLichSu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvLichSu.ReadOnly = true;
            this.dgvLichSu.RowHeadersVisible = false;
            this.dgvLichSu.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;

            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.tabTonKho);
            this.Name = "UC_TonKhoKho";
            this.Size = new System.Drawing.Size(1018, 624);
            this.Load += new System.EventHandler(this.UC_TonKhoKho_Load);
            this.tabTonKho.ResumeLayout(false);
            this.tabTonHienTai.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTonKho)).EndInit();
            this.pnlTonTop.ResumeLayout(false);
            this.pnlTonTop.PerformLayout();
            this.tabSapHet.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSapHet)).EndInit();
            this.pnlSapHetTop.ResumeLayout(false);
            this.pnlSapHetTop.PerformLayout();
            this.tabLichSu.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLichSu)).EndInit();
            this.pnlLichSuTop.ResumeLayout(false);
            this.pnlLichSuTop.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
