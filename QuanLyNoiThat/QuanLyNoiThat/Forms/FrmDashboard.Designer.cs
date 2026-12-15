namespace QuanLyNoiThat.Forms
{
    partial class FrmDashboard
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TableLayoutPanel tlpCards;
        private System.Windows.Forms.Panel cardSanPham;
        private System.Windows.Forms.Panel barSanPham;
        private System.Windows.Forms.Label lblTitleSanPham;
        private System.Windows.Forms.Label lblValSanPham;
        private System.Windows.Forms.Panel cardDanhMuc;
        private System.Windows.Forms.Panel barDanhMuc;
        private System.Windows.Forms.Label lblTitleDanhMuc;
        private System.Windows.Forms.Label lblValDanhMuc;
        private System.Windows.Forms.Panel cardNhaCungCap;
        private System.Windows.Forms.Panel barNhaCungCap;
        private System.Windows.Forms.Label lblTitleNCC;
        private System.Windows.Forms.Label lblValNCC;
        private System.Windows.Forms.Panel cardTonKho;
        private System.Windows.Forms.Panel barTonKho;
        private System.Windows.Forms.Label lblTitleTonKho;
        private System.Windows.Forms.Label lblValTonKho;
        private System.Windows.Forms.Panel pnlGridContainer;
        private System.Windows.Forms.Panel pnlGridHeader;
        private System.Windows.Forms.Label lblGridTitle;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.DataGridView dgvSapHet;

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
            this.tlpCards = new System.Windows.Forms.TableLayoutPanel();
            this.cardSanPham = new System.Windows.Forms.Panel();
            this.lblValSanPham = new System.Windows.Forms.Label();
            this.lblTitleSanPham = new System.Windows.Forms.Label();
            this.barSanPham = new System.Windows.Forms.Panel();
            this.cardDanhMuc = new System.Windows.Forms.Panel();
            this.lblValDanhMuc = new System.Windows.Forms.Label();
            this.lblTitleDanhMuc = new System.Windows.Forms.Label();
            this.barDanhMuc = new System.Windows.Forms.Panel();
            this.cardNhaCungCap = new System.Windows.Forms.Panel();
            this.lblValNCC = new System.Windows.Forms.Label();
            this.lblTitleNCC = new System.Windows.Forms.Label();
            this.barNhaCungCap = new System.Windows.Forms.Panel();
            this.cardTonKho = new System.Windows.Forms.Panel();
            this.lblValTonKho = new System.Windows.Forms.Label();
            this.lblTitleTonKho = new System.Windows.Forms.Label();
            this.barTonKho = new System.Windows.Forms.Panel();
            this.pnlGridContainer = new System.Windows.Forms.Panel();
            this.dgvSapHet = new System.Windows.Forms.DataGridView();
            this.pnlGridHeader = new System.Windows.Forms.Panel();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.lblGridTitle = new System.Windows.Forms.Label();
            this.tlpCards.SuspendLayout();
            this.cardSanPham.SuspendLayout();
            this.cardDanhMuc.SuspendLayout();
            this.cardNhaCungCap.SuspendLayout();
            this.cardTonKho.SuspendLayout();
            this.pnlGridContainer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSapHet)).BeginInit();
            this.pnlGridHeader.SuspendLayout();
            this.SuspendLayout();

            // tlpCards
            this.tlpCards.ColumnCount = 4;
            this.tlpCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpCards.Controls.Add(this.cardSanPham, 0, 0);
            this.tlpCards.Controls.Add(this.cardDanhMuc, 1, 0);
            this.tlpCards.Controls.Add(this.cardNhaCungCap, 2, 0);
            this.tlpCards.Controls.Add(this.cardTonKho, 3, 0);
            this.tlpCards.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpCards.Location = new System.Drawing.Point(0, 0);
            this.tlpCards.Name = "tlpCards";
            this.tlpCards.RowCount = 1;
            this.tlpCards.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpCards.Size = new System.Drawing.Size(1018, 130);
            this.tlpCards.TabIndex = 0;

            // cardSanPham
            this.cardSanPham.BackColor = System.Drawing.Color.White;
            this.cardSanPham.Controls.Add(this.lblValSanPham);
            this.cardSanPham.Controls.Add(this.lblTitleSanPham);
            this.cardSanPham.Controls.Add(this.barSanPham);
            this.cardSanPham.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardSanPham.Margin = new System.Windows.Forms.Padding(0, 0, 12, 12);
            this.cardSanPham.Name = "cardSanPham";

            this.barSanPham.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.barSanPham.Dock = System.Windows.Forms.DockStyle.Top;
            this.barSanPham.Size = new System.Drawing.Size(242, 5);

            this.lblTitleSanPham.AutoSize = true;
            this.lblTitleSanPham.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblTitleSanPham.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblTitleSanPham.Location = new System.Drawing.Point(16, 22);
            this.lblTitleSanPham.Text = "Tổng số sản phẩm";

            this.lblValSanPham.AutoSize = true;
            this.lblValSanPham.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.lblValSanPham.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblValSanPham.Location = new System.Drawing.Point(16, 52);
            this.lblValSanPham.Text = "0";

            // cardDanhMuc
            this.cardDanhMuc.BackColor = System.Drawing.Color.White;
            this.cardDanhMuc.Controls.Add(this.lblValDanhMuc);
            this.cardDanhMuc.Controls.Add(this.lblTitleDanhMuc);
            this.cardDanhMuc.Controls.Add(this.barDanhMuc);
            this.cardDanhMuc.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardDanhMuc.Margin = new System.Windows.Forms.Padding(6, 0, 12, 12);
            this.cardDanhMuc.Name = "cardDanhMuc";

            this.barDanhMuc.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.barDanhMuc.Dock = System.Windows.Forms.DockStyle.Top;
            this.barDanhMuc.Size = new System.Drawing.Size(242, 5);

            this.lblTitleDanhMuc.AutoSize = true;
            this.lblTitleDanhMuc.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblTitleDanhMuc.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblTitleDanhMuc.Location = new System.Drawing.Point(16, 22);
            this.lblTitleDanhMuc.Text = "Tổng số danh mục";

            this.lblValDanhMuc.AutoSize = true;
            this.lblValDanhMuc.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.lblValDanhMuc.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblValDanhMuc.Location = new System.Drawing.Point(16, 52);
            this.lblValDanhMuc.Text = "0";

            // cardNhaCungCap
            this.cardNhaCungCap.BackColor = System.Drawing.Color.White;
            this.cardNhaCungCap.Controls.Add(this.lblValNCC);
            this.cardNhaCungCap.Controls.Add(this.lblTitleNCC);
            this.cardNhaCungCap.Controls.Add(this.barNhaCungCap);
            this.cardNhaCungCap.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardNhaCungCap.Margin = new System.Windows.Forms.Padding(6, 0, 12, 12);
            this.cardNhaCungCap.Name = "cardNhaCungCap";

            this.barNhaCungCap.BackColor = System.Drawing.Color.FromArgb(14, 165, 233);
            this.barNhaCungCap.Dock = System.Windows.Forms.DockStyle.Top;
            this.barNhaCungCap.Size = new System.Drawing.Size(242, 5);

            this.lblTitleNCC.AutoSize = true;
            this.lblTitleNCC.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblTitleNCC.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblTitleNCC.Location = new System.Drawing.Point(16, 22);
            this.lblTitleNCC.Text = "Tổng số nhà cung cấp";

            this.lblValNCC.AutoSize = true;
            this.lblValNCC.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.lblValNCC.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblValNCC.Location = new System.Drawing.Point(16, 52);
            this.lblValNCC.Text = "0";

            // cardTonKho
            this.cardTonKho.BackColor = System.Drawing.Color.White;
            this.cardTonKho.Controls.Add(this.lblValTonKho);
            this.cardTonKho.Controls.Add(this.lblTitleTonKho);
            this.cardTonKho.Controls.Add(this.barTonKho);
            this.cardTonKho.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardTonKho.Margin = new System.Windows.Forms.Padding(6, 0, 0, 12);
            this.cardTonKho.Name = "cardTonKho";

            this.barTonKho.BackColor = System.Drawing.Color.FromArgb(249, 115, 22);
            this.barTonKho.Dock = System.Windows.Forms.DockStyle.Top;
            this.barTonKho.Size = new System.Drawing.Size(242, 5);

            this.lblTitleTonKho.AutoSize = true;
            this.lblTitleTonKho.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblTitleTonKho.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblTitleTonKho.Location = new System.Drawing.Point(16, 22);
            this.lblTitleTonKho.Text = "Tổng số lượng tồn kho";

            this.lblValTonKho.AutoSize = true;
            this.lblValTonKho.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.lblValTonKho.ForeColor = System.Drawing.Color.FromArgb(234, 88, 12);
            this.lblValTonKho.Location = new System.Drawing.Point(16, 52);
            this.lblValTonKho.Text = "0";

            // pnlGridContainer
            this.pnlGridContainer.BackColor = System.Drawing.Color.White;
            this.pnlGridContainer.Controls.Add(this.dgvSapHet);
            this.pnlGridContainer.Controls.Add(this.pnlGridHeader);
            this.pnlGridContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlGridContainer.Padding = new System.Windows.Forms.Padding(16);

            // pnlGridHeader
            this.pnlGridHeader.Controls.Add(this.btnRefresh);
            this.pnlGridHeader.Controls.Add(this.lblGridTitle);
            this.pnlGridHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlGridHeader.Size = new System.Drawing.Size(986, 46);

            this.lblGridTitle.AutoSize = true;
            this.lblGridTitle.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold);
            this.lblGridTitle.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblGridTitle.Location = new System.Drawing.Point(0, 10);
            this.lblGridTitle.Text = "Sản phẩm cần lưu ý tồn kho (Số lượng <= 10)";

            this.btnRefresh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnRefresh.FlatAppearance.BorderSize = 0;
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.Location = new System.Drawing.Point(856, 4);
            this.btnRefresh.Size = new System.Drawing.Size(130, 34);
            this.btnRefresh.Text = "Làm mới số liệu";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);

            // dgvSapHet
            this.dgvSapHet.AllowUserToAddRows = false;
            this.dgvSapHet.AllowUserToDeleteRows = false;
            this.dgvSapHet.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSapHet.BackgroundColor = System.Drawing.Color.White;
            this.dgvSapHet.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvSapHet.ColumnHeadersHeight = 36;
            this.dgvSapHet.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvSapHet.ReadOnly = true;
            this.dgvSapHet.RowHeadersVisible = false;
            this.dgvSapHet.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;

            // FrmDashboard
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.ClientSize = new System.Drawing.Size(1018, 624);
            this.Controls.Add(this.pnlGridContainer);
            this.Controls.Add(this.tlpCards);
            this.Name = "FrmDashboard";
            this.Text = "Dashboard";
            this.Load += new System.EventHandler(this.FrmDashboard_Load);
            this.tlpCards.ResumeLayout(false);
            this.cardSanPham.ResumeLayout(false);
            this.cardSanPham.PerformLayout();
            this.cardDanhMuc.ResumeLayout(false);
            this.cardDanhMuc.PerformLayout();
            this.cardNhaCungCap.ResumeLayout(false);
            this.cardNhaCungCap.PerformLayout();
            this.cardTonKho.ResumeLayout(false);
            this.cardTonKho.PerformLayout();
            this.pnlGridContainer.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSapHet)).EndInit();
            this.pnlGridHeader.ResumeLayout(false);
            this.pnlGridHeader.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
