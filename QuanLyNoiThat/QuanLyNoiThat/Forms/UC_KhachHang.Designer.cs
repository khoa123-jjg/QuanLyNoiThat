namespace QuanLyNoiThat.Forms
{
    partial class UC_KhachHang
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TabControl tabKhachHang;
        private System.Windows.Forms.TabPage tabTrangChu;
        private System.Windows.Forms.TabPage tabSanPham;
        private System.Windows.Forms.TabPage tabGioHang;
        private System.Windows.Forms.TabPage tabDonHang;
        private System.Windows.Forms.TabPage tabDiaChi;

        // Tab Trang chu
        private System.Windows.Forms.Label lblChaoMung;
        private System.Windows.Forms.Label lblMoTaHome;
        private System.Windows.Forms.Label lblHomeSpCount;
        private System.Windows.Forms.Label lblHomeCartCount;
        private System.Windows.Forms.Label lblHomeOrderCount;
        private System.Windows.Forms.Button btnGoMuaSam;
        private System.Windows.Forms.Button btnGoGioHang;
        private System.Windows.Forms.Button btnGoDonHang;

        // Tab San pham
        private System.Windows.Forms.Panel pnlSpFilter;
        private System.Windows.Forms.TextBox txtTimSP;
        private System.Windows.Forms.Button btnTimSP;
        private System.Windows.Forms.ComboBox cboLocDanhMuc;
        private System.Windows.Forms.ComboBox cboLocGia;
        private System.Windows.Forms.DataGridView dgvSanPham;
        private System.Windows.Forms.Panel pnlSpRight;
        private System.Windows.Forms.PictureBox picSanPham;
        private System.Windows.Forms.Label lblSpChon;
        private System.Windows.Forms.NumericUpDown nudSoLuongMua;
        private System.Windows.Forms.Button btnXemChiTietSP;
        private System.Windows.Forms.Button btnThemVaoGio;

        // Tab Gio hang
        private System.Windows.Forms.DataGridView dgvGioHang;
        private System.Windows.Forms.Panel pnlCartBottom;
        private System.Windows.Forms.NumericUpDown nudSoLuongGio;
        private System.Windows.Forms.Button btnCapNhatSL;
        private System.Windows.Forms.Button btnXoaKhoiGio;
        private System.Windows.Forms.Button btnXoaTatCaGio;
        private System.Windows.Forms.Label lblTongTienGio;
        private System.Windows.Forms.Button btnDatHang;

        // Tab Don hang
        private System.Windows.Forms.Panel pnlOrderTop;
        private System.Windows.Forms.Button btnXemChiTietDH;
        private System.Windows.Forms.Button btnHuyDon;
        private System.Windows.Forms.Button btnDaNhanHang;
        private System.Windows.Forms.Button btnLamMoiDH;
        private System.Windows.Forms.DataGridView dgvDonHangCuaToi;

        // Tab Dia chi
        private System.Windows.Forms.Panel pnlDiaChiInput;
        private System.Windows.Forms.Label lblDcTenNN;
        private System.Windows.Forms.TextBox txtDcTenNN;
        private System.Windows.Forms.Label lblDcSDT;
        private System.Windows.Forms.TextBox txtDcSDT;
        private System.Windows.Forms.Label lblDcChiTiet;
        private System.Windows.Forms.TextBox txtDcChiTiet;
        private System.Windows.Forms.CheckBox chkDcMacDinh;
        private System.Windows.Forms.Button btnThemDC;
        private System.Windows.Forms.Button btnSuaDC;
        private System.Windows.Forms.Button btnXoaDC;
        private System.Windows.Forms.Button btnMacDinhDC;
        private System.Windows.Forms.Button btnLamMoiDC;
        private System.Windows.Forms.DataGridView dgvDiaChi;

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
            this.tabKhachHang = new System.Windows.Forms.TabControl();
            this.tabTrangChu = new System.Windows.Forms.TabPage();
            this.btnGoDonHang = new System.Windows.Forms.Button();
            this.btnGoGioHang = new System.Windows.Forms.Button();
            this.btnGoMuaSam = new System.Windows.Forms.Button();
            this.lblHomeOrderCount = new System.Windows.Forms.Label();
            this.lblHomeCartCount = new System.Windows.Forms.Label();
            this.lblHomeSpCount = new System.Windows.Forms.Label();
            this.lblMoTaHome = new System.Windows.Forms.Label();
            this.lblChaoMung = new System.Windows.Forms.Label();
            this.tabSanPham = new System.Windows.Forms.TabPage();
            this.dgvSanPham = new System.Windows.Forms.DataGridView();
            this.pnlSpRight = new System.Windows.Forms.Panel();
            this.btnThemVaoGio = new System.Windows.Forms.Button();
            this.btnXemChiTietSP = new System.Windows.Forms.Button();
            this.nudSoLuongMua = new System.Windows.Forms.NumericUpDown();
            this.lblSpChon = new System.Windows.Forms.Label();
            this.picSanPham = new System.Windows.Forms.PictureBox();
            this.pnlSpFilter = new System.Windows.Forms.Panel();
            this.cboLocGia = new System.Windows.Forms.ComboBox();
            this.cboLocDanhMuc = new System.Windows.Forms.ComboBox();
            this.btnTimSP = new System.Windows.Forms.Button();
            this.txtTimSP = new System.Windows.Forms.TextBox();
            this.tabGioHang = new System.Windows.Forms.TabPage();
            this.dgvGioHang = new System.Windows.Forms.DataGridView();
            this.pnlCartBottom = new System.Windows.Forms.Panel();
            this.btnDatHang = new System.Windows.Forms.Button();
            this.lblTongTienGio = new System.Windows.Forms.Label();
            this.btnXoaTatCaGio = new System.Windows.Forms.Button();
            this.btnXoaKhoiGio = new System.Windows.Forms.Button();
            this.btnCapNhatSL = new System.Windows.Forms.Button();
            this.nudSoLuongGio = new System.Windows.Forms.NumericUpDown();
            this.tabDonHang = new System.Windows.Forms.TabPage();
            this.dgvDonHangCuaToi = new System.Windows.Forms.DataGridView();
            this.pnlOrderTop = new System.Windows.Forms.Panel();
            this.btnLamMoiDH = new System.Windows.Forms.Button();
            this.btnDaNhanHang = new System.Windows.Forms.Button();
            this.btnHuyDon = new System.Windows.Forms.Button();
            this.btnXemChiTietDH = new System.Windows.Forms.Button();
            this.tabDiaChi = new System.Windows.Forms.TabPage();
            this.dgvDiaChi = new System.Windows.Forms.DataGridView();
            this.pnlDiaChiInput = new System.Windows.Forms.Panel();
            this.btnLamMoiDC = new System.Windows.Forms.Button();
            this.btnMacDinhDC = new System.Windows.Forms.Button();
            this.btnXoaDC = new System.Windows.Forms.Button();
            this.btnSuaDC = new System.Windows.Forms.Button();
            this.btnThemDC = new System.Windows.Forms.Button();
            this.chkDcMacDinh = new System.Windows.Forms.CheckBox();
            this.txtDcChiTiet = new System.Windows.Forms.TextBox();
            this.lblDcChiTiet = new System.Windows.Forms.Label();
            this.txtDcSDT = new System.Windows.Forms.TextBox();
            this.lblDcSDT = new System.Windows.Forms.Label();
            this.txtDcTenNN = new System.Windows.Forms.TextBox();
            this.lblDcTenNN = new System.Windows.Forms.Label();
            this.tabKhachHang.SuspendLayout();
            this.tabTrangChu.SuspendLayout();
            this.tabSanPham.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSanPham)).BeginInit();
            this.pnlSpRight.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudSoLuongMua)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picSanPham)).BeginInit();
            this.pnlSpFilter.SuspendLayout();
            this.tabGioHang.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGioHang)).BeginInit();
            this.pnlCartBottom.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudSoLuongGio)).BeginInit();
            this.tabDonHang.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDonHangCuaToi)).BeginInit();
            this.pnlOrderTop.SuspendLayout();
            this.tabDiaChi.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDiaChi)).BeginInit();
            this.pnlDiaChiInput.SuspendLayout();
            this.SuspendLayout();

            // tabKhachHang
            this.tabKhachHang.Controls.Add(this.tabTrangChu);
            this.tabKhachHang.Controls.Add(this.tabSanPham);
            this.tabKhachHang.Controls.Add(this.tabGioHang);
            this.tabKhachHang.Controls.Add(this.tabDonHang);
            this.tabKhachHang.Controls.Add(this.tabDiaChi);
            this.tabKhachHang.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabKhachHang.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.tabKhachHang.Name = "tabKhachHang";
            this.tabKhachHang.SelectedIndex = 0;
            this.tabKhachHang.Size = new System.Drawing.Size(1018, 624);

            // tabTrangChu
            this.tabTrangChu.BackColor = System.Drawing.Color.White;
            this.tabTrangChu.Controls.Add(this.btnGoDonHang);
            this.tabTrangChu.Controls.Add(this.btnGoGioHang);
            this.tabTrangChu.Controls.Add(this.btnGoMuaSam);
            this.tabTrangChu.Controls.Add(this.lblHomeOrderCount);
            this.tabTrangChu.Controls.Add(this.lblHomeCartCount);
            this.tabTrangChu.Controls.Add(this.lblHomeSpCount);
            this.tabTrangChu.Controls.Add(this.lblMoTaHome);
            this.tabTrangChu.Controls.Add(this.lblChaoMung);
            this.tabTrangChu.Padding = new System.Windows.Forms.Padding(20);
            this.tabTrangChu.Text = "Trang chủ";

            this.lblChaoMung.AutoSize = true;
            this.lblChaoMung.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblChaoMung.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblChaoMung.Location = new System.Drawing.Point(24, 24);
            this.lblChaoMung.Text = "Chào mừng đến với Cửa hàng Nội thất!";

            this.lblMoTaHome.AutoSize = true;
            this.lblMoTaHome.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.lblMoTaHome.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblMoTaHome.Location = new System.Drawing.Point(26, 66);
            this.lblMoTaHome.Text = "Khám phá các sản phẩm nội thất chất lượng cao, thêm vào giỏ hàng và theo dõi đơn hàng trực tuyến.";

            this.lblHomeSpCount.BackColor = System.Drawing.Color.FromArgb(239, 246, 255);
            this.lblHomeSpCount.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblHomeSpCount.ForeColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.lblHomeSpCount.Location = new System.Drawing.Point(26, 115);
            this.lblHomeSpCount.Padding = new System.Windows.Forms.Padding(16);
            this.lblHomeSpCount.Size = new System.Drawing.Size(280, 90);
            this.lblHomeSpCount.Text = "Sản phẩm đang bán: 0";
            this.lblHomeSpCount.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.lblHomeCartCount.BackColor = System.Drawing.Color.FromArgb(255, 247, 237);
            this.lblHomeCartCount.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblHomeCartCount.ForeColor = System.Drawing.Color.FromArgb(234, 88, 12);
            this.lblHomeCartCount.Location = new System.Drawing.Point(326, 115);
            this.lblHomeCartCount.Padding = new System.Windows.Forms.Padding(16);
            this.lblHomeCartCount.Size = new System.Drawing.Size(280, 90);
            this.lblHomeCartCount.Text = "Trong giỏ hàng: 0";
            this.lblHomeCartCount.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.lblHomeOrderCount.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.lblHomeOrderCount.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblHomeOrderCount.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblHomeOrderCount.Location = new System.Drawing.Point(626, 115);
            this.lblHomeOrderCount.Padding = new System.Windows.Forms.Padding(16);
            this.lblHomeOrderCount.Size = new System.Drawing.Size(280, 90);
            this.lblHomeOrderCount.Text = "Đơn hàng của tôi: 0";
            this.lblHomeOrderCount.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.btnGoMuaSam.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnGoMuaSam.FlatAppearance.BorderSize = 0;
            this.btnGoMuaSam.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGoMuaSam.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnGoMuaSam.ForeColor = System.Drawing.Color.White;
            this.btnGoMuaSam.Location = new System.Drawing.Point(26, 232);
            this.btnGoMuaSam.Size = new System.Drawing.Size(180, 42);
            this.btnGoMuaSam.Text = "Xem sản phẩm";
            this.btnGoMuaSam.UseVisualStyleBackColor = false;
            this.btnGoMuaSam.Click += new System.EventHandler(this.btnGoMuaSam_Click);

            this.btnGoGioHang.BackColor = System.Drawing.Color.FromArgb(249, 115, 22);
            this.btnGoGioHang.FlatAppearance.BorderSize = 0;
            this.btnGoGioHang.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGoGioHang.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnGoGioHang.ForeColor = System.Drawing.Color.White;
            this.btnGoGioHang.Location = new System.Drawing.Point(222, 232);
            this.btnGoGioHang.Size = new System.Drawing.Size(180, 42);
            this.btnGoGioHang.Text = "Mở giỏ hàng";
            this.btnGoGioHang.UseVisualStyleBackColor = false;
            this.btnGoGioHang.Click += new System.EventHandler(this.btnGoGioHang_Click);

            this.btnGoDonHang.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.btnGoDonHang.FlatAppearance.BorderSize = 0;
            this.btnGoDonHang.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGoDonHang.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnGoDonHang.ForeColor = System.Drawing.Color.White;
            this.btnGoDonHang.Location = new System.Drawing.Point(418, 232);
            this.btnGoDonHang.Size = new System.Drawing.Size(195, 42);
            this.btnGoDonHang.Text = "Đơn hàng của tôi";
            this.btnGoDonHang.UseVisualStyleBackColor = false;
            this.btnGoDonHang.Click += new System.EventHandler(this.btnGoDonHang_Click);

            // tabSanPham
            this.tabSanPham.BackColor = System.Drawing.Color.White;
            this.tabSanPham.Controls.Add(this.dgvSanPham);
            this.tabSanPham.Controls.Add(this.pnlSpRight);
            this.tabSanPham.Controls.Add(this.pnlSpFilter);
            this.tabSanPham.Text = "Danh sách sản phẩm";

            this.pnlSpFilter.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.pnlSpFilter.Controls.Add(this.cboLocGia);
            this.pnlSpFilter.Controls.Add(this.cboLocDanhMuc);
            this.pnlSpFilter.Controls.Add(this.btnTimSP);
            this.pnlSpFilter.Controls.Add(this.txtTimSP);
            this.pnlSpFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSpFilter.Size = new System.Drawing.Size(1010, 54);

            this.txtTimSP.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtTimSP.Location = new System.Drawing.Point(12, 14);
            this.txtTimSP.Size = new System.Drawing.Size(260, 25);

            this.btnTimSP.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnTimSP.FlatAppearance.BorderSize = 0;
            this.btnTimSP.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTimSP.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnTimSP.ForeColor = System.Drawing.Color.White;
            this.btnTimSP.Location = new System.Drawing.Point(282, 12);
            this.btnTimSP.Size = new System.Drawing.Size(100, 30);
            this.btnTimSP.Text = "Tìm kiếm";
            this.btnTimSP.UseVisualStyleBackColor = false;
            this.btnTimSP.Click += new System.EventHandler(this.btnTimSP_Click);

            this.cboLocDanhMuc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLocDanhMuc.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cboLocDanhMuc.Location = new System.Drawing.Point(400, 14);
            this.cboLocDanhMuc.Size = new System.Drawing.Size(200, 24);
            this.cboLocDanhMuc.SelectedIndexChanged += new System.EventHandler(this.FilterChanged);

            this.cboLocGia.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLocGia.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cboLocGia.Location = new System.Drawing.Point(616, 14);
            this.cboLocGia.Size = new System.Drawing.Size(180, 24);
            this.cboLocGia.SelectedIndexChanged += new System.EventHandler(this.FilterChanged);

            this.pnlSpRight.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.pnlSpRight.Controls.Add(this.btnThemVaoGio);
            this.pnlSpRight.Controls.Add(this.btnXemChiTietSP);
            this.pnlSpRight.Controls.Add(this.nudSoLuongMua);
            this.pnlSpRight.Controls.Add(this.lblSpChon);
            this.pnlSpRight.Controls.Add(this.picSanPham);
            this.pnlSpRight.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlSpRight.Size = new System.Drawing.Size(240, 540);

            this.picSanPham.BackColor = System.Drawing.Color.White;
            this.picSanPham.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picSanPham.Location = new System.Drawing.Point(16, 16);
            this.picSanPham.Size = new System.Drawing.Size(208, 190);
            this.picSanPham.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;

            this.lblSpChon.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblSpChon.Location = new System.Drawing.Point(16, 218);
            this.lblSpChon.Size = new System.Drawing.Size(208, 52);
            this.lblSpChon.Text = "Chọn sản phẩm từ bảng để xem chi tiết hoặc mua.";

            this.nudSoLuongMua.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.nudSoLuongMua.Location = new System.Drawing.Point(16, 280);
            this.nudSoLuongMua.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            this.nudSoLuongMua.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.nudSoLuongMua.Size = new System.Drawing.Size(90, 25);
            this.nudSoLuongMua.Value = new decimal(new int[] { 1, 0, 0, 0 });

            this.btnThemVaoGio.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnThemVaoGio.FlatAppearance.BorderSize = 0;
            this.btnThemVaoGio.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThemVaoGio.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnThemVaoGio.ForeColor = System.Drawing.Color.White;
            this.btnThemVaoGio.Location = new System.Drawing.Point(16, 318);
            this.btnThemVaoGio.Size = new System.Drawing.Size(208, 38);
            this.btnThemVaoGio.Text = "Thêm vào giỏ hàng";
            this.btnThemVaoGio.UseVisualStyleBackColor = false;
            this.btnThemVaoGio.Click += new System.EventHandler(this.btnThemVaoGio_Click);

            this.btnXemChiTietSP.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.btnXemChiTietSP.FlatAppearance.BorderSize = 0;
            this.btnXemChiTietSP.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXemChiTietSP.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnXemChiTietSP.ForeColor = System.Drawing.Color.White;
            this.btnXemChiTietSP.Location = new System.Drawing.Point(16, 366);
            this.btnXemChiTietSP.Size = new System.Drawing.Size(208, 38);
            this.btnXemChiTietSP.Text = "Xem chi tiết sản phẩm";
            this.btnXemChiTietSP.UseVisualStyleBackColor = false;
            this.btnXemChiTietSP.Click += new System.EventHandler(this.btnXemChiTietSP_Click);

            this.dgvSanPham.AllowUserToAddRows = false;
            this.dgvSanPham.AllowUserToDeleteRows = false;
            this.dgvSanPham.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSanPham.BackgroundColor = System.Drawing.Color.White;
            this.dgvSanPham.ColumnHeadersHeight = 36;
            this.dgvSanPham.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvSanPham.ReadOnly = true;
            this.dgvSanPham.RowHeadersVisible = false;
            this.dgvSanPham.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSanPham.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvSanPham_CellClick);

            // tabGioHang
            this.tabGioHang.BackColor = System.Drawing.Color.White;
            this.tabGioHang.Controls.Add(this.dgvGioHang);
            this.tabGioHang.Controls.Add(this.pnlCartBottom);
            this.tabGioHang.Text = "Giỏ hàng";

            this.pnlCartBottom.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.pnlCartBottom.Controls.Add(this.btnDatHang);
            this.pnlCartBottom.Controls.Add(this.lblTongTienGio);
            this.pnlCartBottom.Controls.Add(this.btnXoaTatCaGio);
            this.pnlCartBottom.Controls.Add(this.btnXoaKhoiGio);
            this.pnlCartBottom.Controls.Add(this.btnCapNhatSL);
            this.pnlCartBottom.Controls.Add(this.nudSoLuongGio);
            this.pnlCartBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlCartBottom.Size = new System.Drawing.Size(1010, 74);

            this.nudSoLuongGio.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.nudSoLuongGio.Location = new System.Drawing.Point(16, 22);
            this.nudSoLuongGio.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            this.nudSoLuongGio.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.nudSoLuongGio.Size = new System.Drawing.Size(75, 25);
            this.nudSoLuongGio.Value = new decimal(new int[] { 1, 0, 0, 0 });

            this.btnCapNhatSL.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnCapNhatSL.FlatAppearance.BorderSize = 0;
            this.btnCapNhatSL.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCapNhatSL.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnCapNhatSL.ForeColor = System.Drawing.Color.White;
            this.btnCapNhatSL.Location = new System.Drawing.Point(100, 17);
            this.btnCapNhatSL.Size = new System.Drawing.Size(130, 36);
            this.btnCapNhatSL.Text = "Cập nhật SL";
            this.btnCapNhatSL.UseVisualStyleBackColor = false;
            this.btnCapNhatSL.Click += new System.EventHandler(this.btnCapNhatSL_Click);

            this.btnXoaKhoiGio.BackColor = System.Drawing.Color.FromArgb(249, 115, 22);
            this.btnXoaKhoiGio.FlatAppearance.BorderSize = 0;
            this.btnXoaKhoiGio.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXoaKhoiGio.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnXoaKhoiGio.ForeColor = System.Drawing.Color.White;
            this.btnXoaKhoiGio.Location = new System.Drawing.Point(242, 17);
            this.btnXoaKhoiGio.Size = new System.Drawing.Size(120, 36);
            this.btnXoaKhoiGio.Text = "Xóa sản phẩm";
            this.btnXoaKhoiGio.UseVisualStyleBackColor = false;
            this.btnXoaKhoiGio.Click += new System.EventHandler(this.btnXoaKhoiGio_Click);

            this.btnXoaTatCaGio.BackColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.btnXoaTatCaGio.FlatAppearance.BorderSize = 0;
            this.btnXoaTatCaGio.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXoaTatCaGio.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnXoaTatCaGio.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.btnXoaTatCaGio.Location = new System.Drawing.Point(374, 17);
            this.btnXoaTatCaGio.Size = new System.Drawing.Size(100, 36);
            this.btnXoaTatCaGio.Text = "Xóa hết";
            this.btnXoaTatCaGio.UseVisualStyleBackColor = false;
            this.btnXoaTatCaGio.Click += new System.EventHandler(this.btnXoaTatCaGio_Click);

            this.lblTongTienGio.AutoSize = true;
            this.lblTongTienGio.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTongTienGio.ForeColor = System.Drawing.Color.FromArgb(234, 88, 12);
            this.lblTongTienGio.Location = new System.Drawing.Point(510, 22);
            this.lblTongTienGio.Text = "Tổng tiền: 0 VNĐ";

            this.btnDatHang.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnDatHang.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnDatHang.FlatAppearance.BorderSize = 0;
            this.btnDatHang.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDatHang.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnDatHang.ForeColor = System.Drawing.Color.White;
            this.btnDatHang.Location = new System.Drawing.Point(820, 16);
            this.btnDatHang.Size = new System.Drawing.Size(172, 40);
            this.btnDatHang.Text = "Tiến hành đặt hàng";
            this.btnDatHang.UseVisualStyleBackColor = false;
            this.btnDatHang.Click += new System.EventHandler(this.btnDatHang_Click);

            this.dgvGioHang.AllowUserToAddRows = false;
            this.dgvGioHang.AllowUserToDeleteRows = false;
            this.dgvGioHang.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvGioHang.BackgroundColor = System.Drawing.Color.White;
            this.dgvGioHang.ColumnHeadersHeight = 36;
            this.dgvGioHang.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvGioHang.ReadOnly = true;
            this.dgvGioHang.RowHeadersVisible = false;
            this.dgvGioHang.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvGioHang.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvGioHang_CellClick);

            // tabDonHang
            this.tabDonHang.BackColor = System.Drawing.Color.White;
            this.tabDonHang.Controls.Add(this.dgvDonHangCuaToi);
            this.tabDonHang.Controls.Add(this.pnlOrderTop);
            this.tabDonHang.Text = "Đơn hàng của tôi";

            this.pnlOrderTop.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.pnlOrderTop.Controls.Add(this.btnLamMoiDH);
            this.pnlOrderTop.Controls.Add(this.btnDaNhanHang);
            this.pnlOrderTop.Controls.Add(this.btnHuyDon);
            this.pnlOrderTop.Controls.Add(this.btnXemChiTietDH);
            this.pnlOrderTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlOrderTop.Size = new System.Drawing.Size(1010, 58);

            this.btnXemChiTietDH.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.btnXemChiTietDH.FlatAppearance.BorderSize = 0;
            this.btnXemChiTietDH.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXemChiTietDH.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnXemChiTietDH.ForeColor = System.Drawing.Color.White;
            this.btnXemChiTietDH.Location = new System.Drawing.Point(16, 11);
            this.btnXemChiTietDH.Size = new System.Drawing.Size(150, 36);
            this.btnXemChiTietDH.Text = "Xem chi tiết đơn";
            this.btnXemChiTietDH.UseVisualStyleBackColor = false;
            this.btnXemChiTietDH.Click += new System.EventHandler(this.btnXemChiTietDH_Click);

            this.btnHuyDon.BackColor = System.Drawing.Color.FromArgb(249, 115, 22);
            this.btnHuyDon.FlatAppearance.BorderSize = 0;
            this.btnHuyDon.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHuyDon.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnHuyDon.ForeColor = System.Drawing.Color.White;
            this.btnHuyDon.Location = new System.Drawing.Point(178, 11);
            this.btnHuyDon.Size = new System.Drawing.Size(130, 36);
            this.btnHuyDon.Text = "Hủy đơn hàng";
            this.btnHuyDon.UseVisualStyleBackColor = false;
            this.btnHuyDon.Click += new System.EventHandler(this.btnHuyDon_Click);

            this.btnDaNhanHang.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnDaNhanHang.FlatAppearance.BorderSize = 0;
            this.btnDaNhanHang.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDaNhanHang.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnDaNhanHang.ForeColor = System.Drawing.Color.White;
            this.btnDaNhanHang.Location = new System.Drawing.Point(320, 11);
            this.btnDaNhanHang.Size = new System.Drawing.Size(175, 36);
            this.btnDaNhanHang.Text = "Xác nhận đã nhận hàng";
            this.btnDaNhanHang.UseVisualStyleBackColor = false;
            this.btnDaNhanHang.Click += new System.EventHandler(this.btnDaNhanHang_Click);

            this.btnLamMoiDH.BackColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.btnLamMoiDH.FlatAppearance.BorderSize = 0;
            this.btnLamMoiDH.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLamMoiDH.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnLamMoiDH.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.btnLamMoiDH.Location = new System.Drawing.Point(507, 11);
            this.btnLamMoiDH.Size = new System.Drawing.Size(110, 36);
            this.btnLamMoiDH.Text = "Làm mới";
            this.btnLamMoiDH.UseVisualStyleBackColor = false;
            this.btnLamMoiDH.Click += new System.EventHandler(this.btnLamMoiDH_Click);

            this.dgvDonHangCuaToi.AllowUserToAddRows = false;
            this.dgvDonHangCuaToi.AllowUserToDeleteRows = false;
            this.dgvDonHangCuaToi.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDonHangCuaToi.BackgroundColor = System.Drawing.Color.White;
            this.dgvDonHangCuaToi.ColumnHeadersHeight = 36;
            this.dgvDonHangCuaToi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvDonHangCuaToi.ReadOnly = true;
            this.dgvDonHangCuaToi.RowHeadersVisible = false;
            this.dgvDonHangCuaToi.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;

            // tabDiaChi
            this.tabDiaChi.BackColor = System.Drawing.Color.White;
            this.tabDiaChi.Controls.Add(this.dgvDiaChi);
            this.tabDiaChi.Controls.Add(this.pnlDiaChiInput);
            this.tabDiaChi.Text = "Địa chỉ nhận hàng";

            this.pnlDiaChiInput.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.pnlDiaChiInput.Controls.Add(this.btnLamMoiDC);
            this.pnlDiaChiInput.Controls.Add(this.btnMacDinhDC);
            this.pnlDiaChiInput.Controls.Add(this.btnXoaDC);
            this.pnlDiaChiInput.Controls.Add(this.btnSuaDC);
            this.pnlDiaChiInput.Controls.Add(this.btnThemDC);
            this.pnlDiaChiInput.Controls.Add(this.chkDcMacDinh);
            this.pnlDiaChiInput.Controls.Add(this.txtDcChiTiet);
            this.pnlDiaChiInput.Controls.Add(this.lblDcChiTiet);
            this.pnlDiaChiInput.Controls.Add(this.txtDcSDT);
            this.pnlDiaChiInput.Controls.Add(this.lblDcSDT);
            this.pnlDiaChiInput.Controls.Add(this.txtDcTenNN);
            this.pnlDiaChiInput.Controls.Add(this.lblDcTenNN);
            this.pnlDiaChiInput.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlDiaChiInput.Size = new System.Drawing.Size(1010, 175);

            this.lblDcTenNN.AutoSize = true;
            this.lblDcTenNN.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblDcTenNN.Location = new System.Drawing.Point(16, 12);
            this.lblDcTenNN.Text = "Tên người nhận (*):";

            this.txtDcTenNN.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtDcTenNN.Location = new System.Drawing.Point(16, 34);
            this.txtDcTenNN.Size = new System.Drawing.Size(280, 25);

            this.lblDcSDT.AutoSize = true;
            this.lblDcSDT.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblDcSDT.Location = new System.Drawing.Point(316, 12);
            this.lblDcSDT.Text = "Số điện thoại (*):";

            this.txtDcSDT.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtDcSDT.Location = new System.Drawing.Point(316, 34);
            this.txtDcSDT.Size = new System.Drawing.Size(200, 25);

            this.lblDcChiTiet.AutoSize = true;
            this.lblDcChiTiet.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblDcChiTiet.Location = new System.Drawing.Point(536, 12);
            this.lblDcChiTiet.Text = "Địa chỉ chi tiết (*):";

            this.txtDcChiTiet.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtDcChiTiet.Location = new System.Drawing.Point(536, 34);
            this.txtDcChiTiet.Size = new System.Drawing.Size(450, 25);

            this.chkDcMacDinh.AutoSize = true;
            this.chkDcMacDinh.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.chkDcMacDinh.Location = new System.Drawing.Point(16, 74);
            this.chkDcMacDinh.Text = "Đặt làm địa chỉ mặc định";

            this.btnThemDC.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnThemDC.FlatAppearance.BorderSize = 0;
            this.btnThemDC.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThemDC.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnThemDC.ForeColor = System.Drawing.Color.White;
            this.btnThemDC.Location = new System.Drawing.Point(16, 114);
            this.btnThemDC.Size = new System.Drawing.Size(110, 36);
            this.btnThemDC.Text = "Thêm";
            this.btnThemDC.UseVisualStyleBackColor = false;
            this.btnThemDC.Click += new System.EventHandler(this.btnThemDC_Click);

            this.btnSuaDC.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.btnSuaDC.FlatAppearance.BorderSize = 0;
            this.btnSuaDC.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSuaDC.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnSuaDC.ForeColor = System.Drawing.Color.White;
            this.btnSuaDC.Location = new System.Drawing.Point(138, 114);
            this.btnSuaDC.Size = new System.Drawing.Size(110, 36);
            this.btnSuaDC.Text = "Sửa";
            this.btnSuaDC.UseVisualStyleBackColor = false;
            this.btnSuaDC.Click += new System.EventHandler(this.btnSuaDC_Click);

            this.btnXoaDC.BackColor = System.Drawing.Color.FromArgb(249, 115, 22);
            this.btnXoaDC.FlatAppearance.BorderSize = 0;
            this.btnXoaDC.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXoaDC.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnXoaDC.ForeColor = System.Drawing.Color.White;
            this.btnXoaDC.Location = new System.Drawing.Point(260, 114);
            this.btnXoaDC.Size = new System.Drawing.Size(110, 36);
            this.btnXoaDC.Text = "Xóa";
            this.btnXoaDC.UseVisualStyleBackColor = false;
            this.btnXoaDC.Click += new System.EventHandler(this.btnXoaDC_Click);

            this.btnMacDinhDC.BackColor = System.Drawing.Color.FromArgb(22, 163, 74);
            this.btnMacDinhDC.FlatAppearance.BorderSize = 0;
            this.btnMacDinhDC.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMacDinhDC.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnMacDinhDC.ForeColor = System.Drawing.Color.White;
            this.btnMacDinhDC.Location = new System.Drawing.Point(382, 114);
            this.btnMacDinhDC.Size = new System.Drawing.Size(160, 36);
            this.btnMacDinhDC.Text = "Đặt làm mặc định";
            this.btnMacDinhDC.UseVisualStyleBackColor = false;
            this.btnMacDinhDC.Click += new System.EventHandler(this.btnMacDinhDC_Click);

            this.btnLamMoiDC.BackColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.btnLamMoiDC.FlatAppearance.BorderSize = 0;
            this.btnLamMoiDC.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLamMoiDC.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnLamMoiDC.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.btnLamMoiDC.Location = new System.Drawing.Point(554, 114);
            this.btnLamMoiDC.Size = new System.Drawing.Size(110, 36);
            this.btnLamMoiDC.Text = "Làm mới";
            this.btnLamMoiDC.UseVisualStyleBackColor = false;
            this.btnLamMoiDC.Click += new System.EventHandler(this.btnLamMoiDC_Click);

            this.dgvDiaChi.AllowUserToAddRows = false;
            this.dgvDiaChi.AllowUserToDeleteRows = false;
            this.dgvDiaChi.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDiaChi.BackgroundColor = System.Drawing.Color.White;
            this.dgvDiaChi.ColumnHeadersHeight = 36;
            this.dgvDiaChi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvDiaChi.ReadOnly = true;
            this.dgvDiaChi.RowHeadersVisible = false;
            this.dgvDiaChi.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDiaChi.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDiaChi_CellClick);

            // UC_KhachHang
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.tabKhachHang);
            this.Name = "UC_KhachHang";
            this.Size = new System.Drawing.Size(1018, 624);
            this.Load += new System.EventHandler(this.UC_KhachHang_Load);
            this.tabKhachHang.ResumeLayout(false);
            this.tabTrangChu.ResumeLayout(false);
            this.tabTrangChu.PerformLayout();
            this.tabSanPham.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSanPham)).EndInit();
            this.pnlSpRight.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.nudSoLuongMua)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picSanPham)).EndInit();
            this.pnlSpFilter.ResumeLayout(false);
            this.pnlSpFilter.PerformLayout();
            this.tabGioHang.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvGioHang)).EndInit();
            this.pnlCartBottom.ResumeLayout(false);
            this.pnlCartBottom.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudSoLuongGio)).EndInit();
            this.tabDonHang.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDonHangCuaToi)).EndInit();
            this.pnlOrderTop.ResumeLayout(false);
            this.tabDiaChi.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDiaChi)).EndInit();
            this.pnlDiaChiInput.ResumeLayout(false);
            this.pnlDiaChiInput.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
