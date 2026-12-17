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
        private System.Windows.Forms.Label lblSubSanPham;
        private System.Windows.Forms.Panel cardTonKho;
        private System.Windows.Forms.Panel barTonKho;
        private System.Windows.Forms.Label lblTitleTonKho;
        private System.Windows.Forms.Label lblValTonKho;
        private System.Windows.Forms.Label lblSubTonKho;
        private System.Windows.Forms.Panel cardDoanhThu;
        private System.Windows.Forms.Panel barDoanhThu;
        private System.Windows.Forms.Label lblTitleDoanhThu;
        private System.Windows.Forms.Label lblValDoanhThu;
        private System.Windows.Forms.Label lblSubDoanhThu;
        private System.Windows.Forms.Panel cardNhapKho;
        private System.Windows.Forms.Panel barNhapKho;
        private System.Windows.Forms.Label lblTitleNhapKho;
        private System.Windows.Forms.Label lblValNhapKho;
        private System.Windows.Forms.Label lblSubNhapKho;
        private System.Windows.Forms.Panel pnlOrderStats;
        private System.Windows.Forms.Label lblOrderStats;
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
            this.lblSubSanPham = new System.Windows.Forms.Label();
            this.lblValSanPham = new System.Windows.Forms.Label();
            this.lblTitleSanPham = new System.Windows.Forms.Label();
            this.barSanPham = new System.Windows.Forms.Panel();
            this.cardTonKho = new System.Windows.Forms.Panel();
            this.lblSubTonKho = new System.Windows.Forms.Label();
            this.lblValTonKho = new System.Windows.Forms.Label();
            this.lblTitleTonKho = new System.Windows.Forms.Label();
            this.barTonKho = new System.Windows.Forms.Panel();
            this.cardDoanhThu = new System.Windows.Forms.Panel();
            this.lblSubDoanhThu = new System.Windows.Forms.Label();
            this.lblValDoanhThu = new System.Windows.Forms.Label();
            this.lblTitleDoanhThu = new System.Windows.Forms.Label();
            this.barDoanhThu = new System.Windows.Forms.Panel();
            this.cardNhapKho = new System.Windows.Forms.Panel();
            this.lblSubNhapKho = new System.Windows.Forms.Label();
            this.lblValNhapKho = new System.Windows.Forms.Label();
            this.lblTitleNhapKho = new System.Windows.Forms.Label();
            this.barNhapKho = new System.Windows.Forms.Panel();
            this.pnlOrderStats = new System.Windows.Forms.Panel();
            this.lblOrderStats = new System.Windows.Forms.Label();
            this.pnlGridContainer = new System.Windows.Forms.Panel();
            this.dgvSapHet = new System.Windows.Forms.DataGridView();
            this.pnlGridHeader = new System.Windows.Forms.Panel();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.lblGridTitle = new System.Windows.Forms.Label();
            this.tlpCards.SuspendLayout();
            this.cardSanPham.SuspendLayout();
            this.cardTonKho.SuspendLayout();
            this.cardDoanhThu.SuspendLayout();
            this.cardNhapKho.SuspendLayout();
            this.pnlOrderStats.SuspendLayout();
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
            this.tlpCards.Controls.Add(this.cardTonKho, 1, 0);
            this.tlpCards.Controls.Add(this.cardDoanhThu, 2, 0);
            this.tlpCards.Controls.Add(this.cardNhapKho, 3, 0);
            this.tlpCards.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpCards.Location = new System.Drawing.Point(0, 0);
            this.tlpCards.RowCount = 1;
            this.tlpCards.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpCards.Size = new System.Drawing.Size(1018, 136);

            // cardSanPham
            this.cardSanPham.BackColor = System.Drawing.Color.White;
            this.cardSanPham.Controls.Add(this.lblSubSanPham);
            this.cardSanPham.Controls.Add(this.lblValSanPham);
            this.cardSanPham.Controls.Add(this.lblTitleSanPham);
            this.cardSanPham.Controls.Add(this.barSanPham);
            this.cardSanPham.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardSanPham.Margin = new System.Windows.Forms.Padding(0, 0, 10, 10);

            this.barSanPham.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.barSanPham.Dock = System.Windows.Forms.DockStyle.Top;
            this.barSanPham.Size = new System.Drawing.Size(242, 5);

            this.lblTitleSanPham.AutoSize = true;
            this.lblTitleSanPham.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblTitleSanPham.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblTitleSanPham.Location = new System.Drawing.Point(14, 16);
            this.lblTitleSanPham.Text = "Sản phẩm đang kinh doanh";

            this.lblValSanPham.AutoSize = true;
            this.lblValSanPham.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblValSanPham.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblValSanPham.Location = new System.Drawing.Point(14, 42);
            this.lblValSanPham.Text = "0";

            this.lblSubSanPham.AutoSize = true;
            this.lblSubSanPham.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblSubSanPham.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblSubSanPham.Location = new System.Drawing.Point(14, 92);
            this.lblSubSanPham.Text = "DM: 0 | NCC: 0 | TK: 0";

            // cardTonKho
            this.cardTonKho.BackColor = System.Drawing.Color.White;
            this.cardTonKho.Controls.Add(this.lblSubTonKho);
            this.cardTonKho.Controls.Add(this.lblValTonKho);
            this.cardTonKho.Controls.Add(this.lblTitleTonKho);
            this.cardTonKho.Controls.Add(this.barTonKho);
            this.cardTonKho.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardTonKho.Margin = new System.Windows.Forms.Padding(5, 0, 10, 10);

            this.barTonKho.BackColor = System.Drawing.Color.FromArgb(249, 115, 22);
            this.barTonKho.Dock = System.Windows.Forms.DockStyle.Top;
            this.barTonKho.Size = new System.Drawing.Size(242, 5);

            this.lblTitleTonKho.AutoSize = true;
            this.lblTitleTonKho.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblTitleTonKho.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblTitleTonKho.Location = new System.Drawing.Point(14, 16);
            this.lblTitleTonKho.Text = "Tổng số lượng tồn kho";

            this.lblValTonKho.AutoSize = true;
            this.lblValTonKho.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblValTonKho.ForeColor = System.Drawing.Color.FromArgb(234, 88, 12);
            this.lblValTonKho.Location = new System.Drawing.Point(14, 42);
            this.lblValTonKho.Text = "0";

            this.lblSubTonKho.AutoSize = true;
            this.lblSubTonKho.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblSubTonKho.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblSubTonKho.Location = new System.Drawing.Point(14, 92);
            this.lblSubTonKho.Text = "Giá trị tồn: 0 VNĐ";

            // cardDoanhThu
            this.cardDoanhThu.BackColor = System.Drawing.Color.White;
            this.cardDoanhThu.Controls.Add(this.lblSubDoanhThu);
            this.cardDoanhThu.Controls.Add(this.lblValDoanhThu);
            this.cardDoanhThu.Controls.Add(this.lblTitleDoanhThu);
            this.cardDoanhThu.Controls.Add(this.barDoanhThu);
            this.cardDoanhThu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardDoanhThu.Margin = new System.Windows.Forms.Padding(5, 0, 10, 10);

            this.barDoanhThu.BackColor = System.Drawing.Color.FromArgb(22, 163, 74);
            this.barDoanhThu.Dock = System.Windows.Forms.DockStyle.Top;
            this.barDoanhThu.Size = new System.Drawing.Size(242, 5);

            this.lblTitleDoanhThu.AutoSize = true;
            this.lblTitleDoanhThu.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblTitleDoanhThu.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblTitleDoanhThu.Location = new System.Drawing.Point(14, 16);
            this.lblTitleDoanhThu.Text = "Tổng doanh thu (Hoàn thành)";

            this.lblValDoanhThu.AutoSize = true;
            this.lblValDoanhThu.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblValDoanhThu.ForeColor = System.Drawing.Color.FromArgb(22, 163, 74);
            this.lblValDoanhThu.Location = new System.Drawing.Point(14, 48);
            this.lblValDoanhThu.Text = "0 VNĐ";

            this.lblSubDoanhThu.AutoSize = true;
            this.lblSubDoanhThu.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblSubDoanhThu.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblSubDoanhThu.Location = new System.Drawing.Point(14, 92);
            this.lblSubDoanhThu.Text = "Không tính đơn hủy / từ chối";

            // cardNhapKho
            this.cardNhapKho.BackColor = System.Drawing.Color.White;
            this.cardNhapKho.Controls.Add(this.lblSubNhapKho);
            this.cardNhapKho.Controls.Add(this.lblValNhapKho);
            this.cardNhapKho.Controls.Add(this.lblTitleNhapKho);
            this.cardNhapKho.Controls.Add(this.barNhapKho);
            this.cardNhapKho.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardNhapKho.Margin = new System.Windows.Forms.Padding(5, 0, 0, 10);

            this.barNhapKho.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.barNhapKho.Dock = System.Windows.Forms.DockStyle.Top;
            this.barNhapKho.Size = new System.Drawing.Size(242, 5);

            this.lblTitleNhapKho.AutoSize = true;
            this.lblTitleNhapKho.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblTitleNhapKho.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblTitleNhapKho.Location = new System.Drawing.Point(14, 16);
            this.lblTitleNhapKho.Text = "Tổng giá trị nhập kho";

            this.lblValNhapKho.AutoSize = true;
            this.lblValNhapKho.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblValNhapKho.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblValNhapKho.Location = new System.Drawing.Point(14, 48);
            this.lblValNhapKho.Text = "0 VNĐ";

            this.lblSubNhapKho.AutoSize = true;
            this.lblSubNhapKho.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblSubNhapKho.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblSubNhapKho.Location = new System.Drawing.Point(14, 92);
            this.lblSubNhapKho.Text = "Tính theo phiếu nhập hoàn thành";

            // pnlOrderStats
            this.pnlOrderStats.BackColor = System.Drawing.Color.White;
            this.pnlOrderStats.Controls.Add(this.lblOrderStats);
            this.pnlOrderStats.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlOrderStats.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.pnlOrderStats.Size = new System.Drawing.Size(1018, 46);

            this.lblOrderStats.AutoSize = true;
            this.lblOrderStats.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblOrderStats.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblOrderStats.Location = new System.Drawing.Point(14, 13);
            this.lblOrderStats.Text = "Thống kê đơn hàng: Tổng: 0 | Chờ xác nhận: 0 | Đang chuẩn bị: 0 | Đã xuất kho: 0 | Hoàn thành: 0 | Đã hủy: 0";

            // pnlGridContainer
            this.pnlGridContainer.BackColor = System.Drawing.Color.White;
            this.pnlGridContainer.Controls.Add(this.dgvSapHet);
            this.pnlGridContainer.Controls.Add(this.pnlGridHeader);
            this.pnlGridContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlGridContainer.Padding = new System.Windows.Forms.Padding(16);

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

            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.ClientSize = new System.Drawing.Size(1018, 624);
            this.Controls.Add(this.pnlGridContainer);
            this.Controls.Add(this.pnlOrderStats);
            this.Controls.Add(this.tlpCards);
            this.Name = "FrmDashboard";
            this.Text = "Dashboard";
            this.Load += new System.EventHandler(this.FrmDashboard_Load);
            this.tlpCards.ResumeLayout(false);
            this.cardSanPham.ResumeLayout(false);
            this.cardSanPham.PerformLayout();
            this.cardTonKho.ResumeLayout(false);
            this.cardTonKho.PerformLayout();
            this.cardDoanhThu.ResumeLayout(false);
            this.cardDoanhThu.PerformLayout();
            this.cardNhapKho.ResumeLayout(false);
            this.cardNhapKho.PerformLayout();
            this.pnlOrderStats.ResumeLayout(false);
            this.pnlOrderStats.PerformLayout();
            this.pnlGridContainer.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSapHet)).EndInit();
            this.pnlGridHeader.ResumeLayout(false);
            this.pnlGridHeader.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
