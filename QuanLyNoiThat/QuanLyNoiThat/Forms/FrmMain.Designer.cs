namespace QuanLyNoiThat.Forms
{
    partial class FrmMain
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Panel pnlBrand;
        private System.Windows.Forms.Label lblBrandTitle;
        private System.Windows.Forms.Label lblBrandSub;
        private System.Windows.Forms.Button btnDashboard;
        private System.Windows.Forms.Button btnSanPham;
        private System.Windows.Forms.Button btnDanhMuc;
        private System.Windows.Forms.Button btnNhaCungCap;
        private System.Windows.Forms.Button btnDonHang;
        private System.Windows.Forms.Button btnKiemTraXml;
        private System.Windows.Forms.Button btnQuanLyXml;
        private System.Windows.Forms.Button btnTaiKhoan;
        private System.Windows.Forms.Button btnPhieuNhap;
        private System.Windows.Forms.Button btnPhieuXuat;
        private System.Windows.Forms.Button btnTonKho;
        private System.Windows.Forms.Button btnDangXuat;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblPageTitle;
        private System.Windows.Forms.Panel pnlUserInfo;
        private System.Windows.Forms.Label lblUserName;
        private System.Windows.Forms.Label lblUserRole;
        private System.Windows.Forms.Panel pnlContent;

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
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.btnDangXuat = new System.Windows.Forms.Button();
            this.btnTonKho = new System.Windows.Forms.Button();
            this.btnPhieuXuat = new System.Windows.Forms.Button();
            this.btnPhieuNhap = new System.Windows.Forms.Button();
            this.btnTaiKhoan = new System.Windows.Forms.Button();
            this.btnQuanLyXml = new System.Windows.Forms.Button();
            this.btnKiemTraXml = new System.Windows.Forms.Button();
            this.btnDonHang = new System.Windows.Forms.Button();
            this.btnNhaCungCap = new System.Windows.Forms.Button();
            this.btnDanhMuc = new System.Windows.Forms.Button();
            this.btnSanPham = new System.Windows.Forms.Button();
            this.btnDashboard = new System.Windows.Forms.Button();
            this.pnlBrand = new System.Windows.Forms.Panel();
            this.lblBrandSub = new System.Windows.Forms.Label();
            this.lblBrandTitle = new System.Windows.Forms.Label();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.pnlUserInfo = new System.Windows.Forms.Panel();
            this.lblUserRole = new System.Windows.Forms.Label();
            this.lblUserName = new System.Windows.Forms.Label();
            this.lblPageTitle = new System.Windows.Forms.Label();
            this.pnlContent = new System.Windows.Forms.Panel();
            this.pnlSidebar.SuspendLayout();
            this.pnlBrand.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.pnlUserInfo.SuspendLayout();
            this.SuspendLayout();

            // pnlSidebar
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.pnlSidebar.Controls.Add(this.btnDangXuat);
            this.pnlSidebar.Controls.Add(this.btnTonKho);
            this.pnlSidebar.Controls.Add(this.btnPhieuXuat);
            this.pnlSidebar.Controls.Add(this.btnPhieuNhap);
            this.pnlSidebar.Controls.Add(this.btnTaiKhoan);
            this.pnlSidebar.Controls.Add(this.btnQuanLyXml);
            this.pnlSidebar.Controls.Add(this.btnKiemTraXml);
            this.pnlSidebar.Controls.Add(this.btnDonHang);
            this.pnlSidebar.Controls.Add(this.btnNhaCungCap);
            this.pnlSidebar.Controls.Add(this.btnDanhMuc);
            this.pnlSidebar.Controls.Add(this.btnSanPham);
            this.pnlSidebar.Controls.Add(this.btnDashboard);
            this.pnlSidebar.Controls.Add(this.pnlBrand);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Location = new System.Drawing.Point(0, 0);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(230, 720);
            this.pnlSidebar.TabIndex = 0;

            // pnlBrand
            this.pnlBrand.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.pnlBrand.Controls.Add(this.lblBrandSub);
            this.pnlBrand.Controls.Add(this.lblBrandTitle);
            this.pnlBrand.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlBrand.Location = new System.Drawing.Point(0, 0);
            this.pnlBrand.Name = "pnlBrand";
            this.pnlBrand.Size = new System.Drawing.Size(230, 76);
            this.pnlBrand.TabIndex = 0;

            // lblBrandTitle
            this.lblBrandTitle.AutoSize = true;
            this.lblBrandTitle.Font = new System.Drawing.Font("Segoe UI", 12.5F, System.Drawing.FontStyle.Bold);
            this.lblBrandTitle.ForeColor = System.Drawing.Color.White;
            this.lblBrandTitle.Location = new System.Drawing.Point(18, 15);
            this.lblBrandTitle.Name = "lblBrandTitle";
            this.lblBrandTitle.Size = new System.Drawing.Size(185, 23);
            this.lblBrandTitle.TabIndex = 0;
            this.lblBrandTitle.Text = "NỘI THẤT STORE";

            // lblBrandSub
            this.lblBrandSub.AutoSize = true;
            this.lblBrandSub.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblBrandSub.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.lblBrandSub.Location = new System.Drawing.Point(20, 42);
            this.lblBrandSub.Name = "lblBrandSub";
            this.lblBrandSub.Size = new System.Drawing.Size(145, 15);
            this.lblBrandSub.TabIndex = 1;
            this.lblBrandSub.Text = "Quản lý bán hàng & XML";

            // btnDashboard
            this.btnDashboard.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnDashboard.FlatAppearance.BorderSize = 0;
            this.btnDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDashboard.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnDashboard.ForeColor = System.Drawing.Color.White;
            this.btnDashboard.Location = new System.Drawing.Point(12, 94);
            this.btnDashboard.Name = "btnDashboard";
            this.btnDashboard.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnDashboard.Size = new System.Drawing.Size(206, 44);
            this.btnDashboard.TabIndex = 1;
            this.btnDashboard.Text = "Tổng quan";
            this.btnDashboard.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDashboard.UseVisualStyleBackColor = false;
            this.btnDashboard.Click += new System.EventHandler(this.btnDashboard_Click);

            // btnSanPham
            this.btnSanPham.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.btnSanPham.FlatAppearance.BorderSize = 0;
            this.btnSanPham.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSanPham.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnSanPham.ForeColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.btnSanPham.Location = new System.Drawing.Point(12, 146);
            this.btnSanPham.Name = "btnSanPham";
            this.btnSanPham.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnSanPham.Size = new System.Drawing.Size(206, 44);
            this.btnSanPham.TabIndex = 2;
            this.btnSanPham.Text = "Quản lý sản phẩm";
            this.btnSanPham.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSanPham.UseVisualStyleBackColor = false;
            this.btnSanPham.Click += new System.EventHandler(this.btnSanPham_Click);

            // btnDanhMuc
            this.btnDanhMuc.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.btnDanhMuc.FlatAppearance.BorderSize = 0;
            this.btnDanhMuc.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDanhMuc.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnDanhMuc.ForeColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.btnDanhMuc.Location = new System.Drawing.Point(12, 198);
            this.btnDanhMuc.Name = "btnDanhMuc";
            this.btnDanhMuc.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnDanhMuc.Size = new System.Drawing.Size(206, 44);
            this.btnDanhMuc.TabIndex = 3;
            this.btnDanhMuc.Text = "Quản lý danh mục";
            this.btnDanhMuc.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDanhMuc.UseVisualStyleBackColor = false;
            this.btnDanhMuc.Click += new System.EventHandler(this.btnDanhMuc_Click);

            // btnNhaCungCap
            this.btnNhaCungCap.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.btnNhaCungCap.FlatAppearance.BorderSize = 0;
            this.btnNhaCungCap.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNhaCungCap.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnNhaCungCap.ForeColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.btnNhaCungCap.Location = new System.Drawing.Point(12, 250);
            this.btnNhaCungCap.Name = "btnNhaCungCap";
            this.btnNhaCungCap.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnNhaCungCap.Size = new System.Drawing.Size(206, 44);
            this.btnNhaCungCap.TabIndex = 4;
            this.btnNhaCungCap.Text = "Quản lý nhà cung cấp";
            this.btnNhaCungCap.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNhaCungCap.UseVisualStyleBackColor = false;
            this.btnNhaCungCap.Click += new System.EventHandler(this.btnNhaCungCap_Click);

            // btnDonHang
            this.btnDonHang.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.btnDonHang.FlatAppearance.BorderSize = 0;
            this.btnDonHang.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDonHang.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnDonHang.ForeColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.btnDonHang.Location = new System.Drawing.Point(12, 302);
            this.btnDonHang.Name = "btnDonHang";
            this.btnDonHang.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnDonHang.Size = new System.Drawing.Size(206, 44);
            this.btnDonHang.TabIndex = 5;
            this.btnDonHang.Text = "Quản lý đơn hàng";
            this.btnDonHang.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDonHang.UseVisualStyleBackColor = false;
            this.btnDonHang.Click += new System.EventHandler(this.btnDonHang_Click);

            // btnKiemTraXml
            this.btnKiemTraXml.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.btnKiemTraXml.FlatAppearance.BorderSize = 0;
            this.btnKiemTraXml.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKiemTraXml.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnKiemTraXml.ForeColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.btnKiemTraXml.Location = new System.Drawing.Point(12, 354);
            this.btnKiemTraXml.Name = "btnKiemTraXml";
            this.btnKiemTraXml.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnKiemTraXml.Size = new System.Drawing.Size(206, 44);
            this.btnKiemTraXml.TabIndex = 6;
            this.btnKiemTraXml.Text = "Báo cáo/XML";
            this.btnKiemTraXml.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnKiemTraXml.UseVisualStyleBackColor = false;
            this.btnKiemTraXml.Click += new System.EventHandler(this.btnKiemTraXml_Click);

            // btnQuanLyXml
            this.btnQuanLyXml.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.btnQuanLyXml.FlatAppearance.BorderSize = 0;
            this.btnQuanLyXml.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQuanLyXml.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnQuanLyXml.ForeColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.btnQuanLyXml.Location = new System.Drawing.Point(12, 406);
            this.btnQuanLyXml.Name = "btnQuanLyXml";
            this.btnQuanLyXml.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnQuanLyXml.Size = new System.Drawing.Size(206, 44);
            this.btnQuanLyXml.TabIndex = 7;
            this.btnQuanLyXml.Text = "Nhập / Xuất XML";
            this.btnQuanLyXml.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnQuanLyXml.UseVisualStyleBackColor = false;
            this.btnQuanLyXml.Click += new System.EventHandler(this.btnQuanLyXml_Click);

            // btnTaiKhoan
            this.btnTaiKhoan.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.btnTaiKhoan.FlatAppearance.BorderSize = 0;
            this.btnTaiKhoan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTaiKhoan.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnTaiKhoan.ForeColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.btnTaiKhoan.Location = new System.Drawing.Point(12, 458);
            this.btnTaiKhoan.Name = "btnTaiKhoan";
            this.btnTaiKhoan.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnTaiKhoan.Size = new System.Drawing.Size(206, 44);
            this.btnTaiKhoan.TabIndex = 8;
            this.btnTaiKhoan.Text = "Quản lý tài khoản";
            this.btnTaiKhoan.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnTaiKhoan.UseVisualStyleBackColor = false;
            this.btnTaiKhoan.Click += new System.EventHandler(this.btnTaiKhoan_Click);

            // btnPhieuNhap (chỉ dành cho Nhân viên kho)
            this.btnPhieuNhap.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.btnPhieuNhap.FlatAppearance.BorderSize = 0;
            this.btnPhieuNhap.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPhieuNhap.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnPhieuNhap.ForeColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.btnPhieuNhap.Location = new System.Drawing.Point(12, 354);
            this.btnPhieuNhap.Name = "btnPhieuNhap";
            this.btnPhieuNhap.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnPhieuNhap.Size = new System.Drawing.Size(206, 44);
            this.btnPhieuNhap.TabIndex = 9;
            this.btnPhieuNhap.Text = "Quản lý phiếu nhập";
            this.btnPhieuNhap.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnPhieuNhap.UseVisualStyleBackColor = false;
            this.btnPhieuNhap.Click += new System.EventHandler(this.btnPhieuNhap_Click);

            // btnPhieuXuat (Admin chỉ xem; Nhân viên kho thao tác đầy đủ)
            this.btnPhieuXuat.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.btnPhieuXuat.FlatAppearance.BorderSize = 0;
            this.btnPhieuXuat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPhieuXuat.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnPhieuXuat.ForeColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.btnPhieuXuat.Location = new System.Drawing.Point(12, 510);
            this.btnPhieuXuat.Name = "btnPhieuXuat";
            this.btnPhieuXuat.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnPhieuXuat.Size = new System.Drawing.Size(206, 44);
            this.btnPhieuXuat.TabIndex = 10;
            this.btnPhieuXuat.Text = "Quản lý phiếu xuất";
            this.btnPhieuXuat.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnPhieuXuat.UseVisualStyleBackColor = false;
            this.btnPhieuXuat.Click += new System.EventHandler(this.btnPhieuXuat_Click);

            // btnTonKho (Admin & Nhân viên kho)
            this.btnTonKho.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.btnTonKho.FlatAppearance.BorderSize = 0;
            this.btnTonKho.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTonKho.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnTonKho.ForeColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.btnTonKho.Location = new System.Drawing.Point(12, 562);
            this.btnTonKho.Name = "btnTonKho";
            this.btnTonKho.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnTonKho.Size = new System.Drawing.Size(206, 44);
            this.btnTonKho.TabIndex = 11;
            this.btnTonKho.Text = "Tồn kho & Kiểm kê";
            this.btnTonKho.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnTonKho.UseVisualStyleBackColor = false;
            this.btnTonKho.Click += new System.EventHandler(this.btnTonKho_Click);

            // btnDangXuat
            this.btnDangXuat.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnDangXuat.BackColor = System.Drawing.Color.FromArgb(234, 88, 12);
            this.btnDangXuat.FlatAppearance.BorderSize = 0;
            this.btnDangXuat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDangXuat.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnDangXuat.ForeColor = System.Drawing.Color.White;
            this.btnDangXuat.Location = new System.Drawing.Point(12, 660);
            this.btnDangXuat.Name = "btnDangXuat";
            this.btnDangXuat.Size = new System.Drawing.Size(206, 42);
            this.btnDangXuat.TabIndex = 5;
            this.btnDangXuat.Text = "Đăng xuất";
            this.btnDangXuat.UseVisualStyleBackColor = false;
            this.btnDangXuat.Click += new System.EventHandler(this.btnDangXuat_Click);

            // pnlHeader
            this.pnlHeader.BackColor = System.Drawing.Color.White;
            this.pnlHeader.Controls.Add(this.pnlUserInfo);
            this.pnlHeader.Controls.Add(this.lblPageTitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(230, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1050, 64);
            this.pnlHeader.TabIndex = 1;

            // lblPageTitle
            this.lblPageTitle.AutoSize = true;
            this.lblPageTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblPageTitle.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblPageTitle.Location = new System.Drawing.Point(20, 18);
            this.lblPageTitle.Name = "lblPageTitle";
            this.lblPageTitle.Size = new System.Drawing.Size(120, 25);
            this.lblPageTitle.TabIndex = 0;
            this.lblPageTitle.Text = "Tổng quan";

            // pnlUserInfo
            this.pnlUserInfo.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlUserInfo.Location = new System.Drawing.Point(750, 0);
            this.pnlUserInfo.Name = "pnlUserInfo";
            this.pnlUserInfo.Size = new System.Drawing.Size(300, 64);
            this.pnlUserInfo.TabIndex = 1;
            this.pnlUserInfo.Controls.Add(this.lblUserRole);
            this.pnlUserInfo.Controls.Add(this.lblUserName);

            // lblUserName
            this.lblUserName.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblUserName.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblUserName.Location = new System.Drawing.Point(10, 12);
            this.lblUserName.Name = "lblUserName";
            this.lblUserName.Size = new System.Drawing.Size(270, 20);
            this.lblUserName.TabIndex = 0;
            this.lblUserName.Text = "Người dùng";
            this.lblUserName.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            // lblUserRole
            this.lblUserRole.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblUserRole.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblUserRole.Location = new System.Drawing.Point(10, 34);
            this.lblUserRole.Name = "lblUserRole";
            this.lblUserRole.Size = new System.Drawing.Size(270, 18);
            this.lblUserRole.TabIndex = 1;
            this.lblUserRole.Text = "Vai trò";
            this.lblUserRole.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            // pnlContent
            this.pnlContent.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Location = new System.Drawing.Point(230, 64);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Padding = new System.Windows.Forms.Padding(16);
            this.pnlContent.Size = new System.Drawing.Size(1050, 656);
            this.pnlContent.TabIndex = 2;

            // FrmMain
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1280, 720);
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.pnlSidebar);
            this.MinimumSize = new System.Drawing.Size(1024, 640);
            this.Name = "FrmMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Quản lý cửa hàng nội thất";
            this.Load += new System.EventHandler(this.FrmMain_Load);
            this.pnlSidebar.ResumeLayout(false);
            this.pnlBrand.ResumeLayout(false);
            this.pnlBrand.PerformLayout();
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlUserInfo.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}
