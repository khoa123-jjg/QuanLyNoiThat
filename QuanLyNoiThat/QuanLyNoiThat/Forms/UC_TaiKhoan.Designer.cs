namespace QuanLyNoiThat.Forms
{
    partial class UC_TaiKhoan
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlInput;
        private System.Windows.Forms.Label lblMaTK;
        private System.Windows.Forms.TextBox txtMaTK;
        private System.Windows.Forms.Label lblTenDN;
        private System.Windows.Forms.TextBox txtTenDN;
        private System.Windows.Forms.Label lblMatKhau;
        private System.Windows.Forms.TextBox txtMatKhau;
        private System.Windows.Forms.Label lblHoTen;
        private System.Windows.Forms.TextBox txtHoTen;
        private System.Windows.Forms.Label lblVaiTro;
        private System.Windows.Forms.ComboBox cboVaiTro;
        private System.Windows.Forms.CheckBox chkTrangThai;
        private System.Windows.Forms.GroupBox grpNhanVienKho;
        private System.Windows.Forms.Label lblMaNV;
        private System.Windows.Forms.TextBox txtMaNV;
        private System.Windows.Forms.Label lblChucVu;
        private System.Windows.Forms.TextBox txtChucVu;
        private System.Windows.Forms.Label lblKho;
        private System.Windows.Forms.ComboBox cboKho;
        private System.Windows.Forms.Label lblNgayVaoLam;
        private System.Windows.Forms.DateTimePicker dtpNgayVaoLam;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnKhoaMo;
        private System.Windows.Forms.Button btnLamMoi;
        private System.Windows.Forms.Panel pnlList;
        private System.Windows.Forms.Panel pnlSearch;
        private System.Windows.Forms.TextBox txtTimKiem;
        private System.Windows.Forms.Button btnTimKiem;
        private System.Windows.Forms.Label lblLocVaiTro;
        private System.Windows.Forms.ComboBox cboLocVaiTro;
        private System.Windows.Forms.DataGridView dgvTaiKhoan;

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
            this.pnlInput = new System.Windows.Forms.Panel();
            this.btnLamMoi = new System.Windows.Forms.Button();
            this.btnKhoaMo = new System.Windows.Forms.Button();
            this.btnSua = new System.Windows.Forms.Button();
            this.btnThem = new System.Windows.Forms.Button();
            this.grpNhanVienKho = new System.Windows.Forms.GroupBox();
            this.dtpNgayVaoLam = new System.Windows.Forms.DateTimePicker();
            this.lblNgayVaoLam = new System.Windows.Forms.Label();
            this.cboKho = new System.Windows.Forms.ComboBox();
            this.lblKho = new System.Windows.Forms.Label();
            this.txtChucVu = new System.Windows.Forms.TextBox();
            this.lblChucVu = new System.Windows.Forms.Label();
            this.txtMaNV = new System.Windows.Forms.TextBox();
            this.lblMaNV = new System.Windows.Forms.Label();
            this.chkTrangThai = new System.Windows.Forms.CheckBox();
            this.cboVaiTro = new System.Windows.Forms.ComboBox();
            this.lblVaiTro = new System.Windows.Forms.Label();
            this.txtHoTen = new System.Windows.Forms.TextBox();
            this.lblHoTen = new System.Windows.Forms.Label();
            this.txtMatKhau = new System.Windows.Forms.TextBox();
            this.lblMatKhau = new System.Windows.Forms.Label();
            this.txtTenDN = new System.Windows.Forms.TextBox();
            this.lblTenDN = new System.Windows.Forms.Label();
            this.txtMaTK = new System.Windows.Forms.TextBox();
            this.lblMaTK = new System.Windows.Forms.Label();
            this.pnlList = new System.Windows.Forms.Panel();
            this.dgvTaiKhoan = new System.Windows.Forms.DataGridView();
            this.pnlSearch = new System.Windows.Forms.Panel();
            this.cboLocVaiTro = new System.Windows.Forms.ComboBox();
            this.lblLocVaiTro = new System.Windows.Forms.Label();
            this.btnTimKiem = new System.Windows.Forms.Button();
            this.txtTimKiem = new System.Windows.Forms.TextBox();
            this.pnlInput.SuspendLayout();
            this.grpNhanVienKho.SuspendLayout();
            this.pnlList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTaiKhoan)).BeginInit();
            this.pnlSearch.SuspendLayout();
            this.SuspendLayout();

            // pnlInput
            this.pnlInput.BackColor = System.Drawing.Color.White;
            this.pnlInput.Controls.Add(this.btnLamMoi);
            this.pnlInput.Controls.Add(this.btnKhoaMo);
            this.pnlInput.Controls.Add(this.btnSua);
            this.pnlInput.Controls.Add(this.btnThem);
            this.pnlInput.Controls.Add(this.grpNhanVienKho);
            this.pnlInput.Controls.Add(this.chkTrangThai);
            this.pnlInput.Controls.Add(this.cboVaiTro);
            this.pnlInput.Controls.Add(this.lblVaiTro);
            this.pnlInput.Controls.Add(this.txtHoTen);
            this.pnlInput.Controls.Add(this.lblHoTen);
            this.pnlInput.Controls.Add(this.txtMatKhau);
            this.pnlInput.Controls.Add(this.lblMatKhau);
            this.pnlInput.Controls.Add(this.txtTenDN);
            this.pnlInput.Controls.Add(this.lblTenDN);
            this.pnlInput.Controls.Add(this.txtMaTK);
            this.pnlInput.Controls.Add(this.lblMaTK);
            this.pnlInput.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlInput.Size = new System.Drawing.Size(1018, 250);

            this.lblMaTK.AutoSize = true;
            this.lblMaTK.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblMaTK.Location = new System.Drawing.Point(16, 14);
            this.lblMaTK.Text = "Mã TK:";

            this.txtMaTK.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.txtMaTK.Location = new System.Drawing.Point(16, 34);
            this.txtMaTK.ReadOnly = true;
            this.txtMaTK.Size = new System.Drawing.Size(120, 24);

            this.lblTenDN.AutoSize = true;
            this.lblTenDN.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblTenDN.Location = new System.Drawing.Point(152, 14);
            this.lblTenDN.Text = "Tên đăng nhập (*):";

            this.txtTenDN.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtTenDN.Location = new System.Drawing.Point(152, 34);
            this.txtTenDN.Size = new System.Drawing.Size(200, 24);

            this.lblMatKhau.AutoSize = true;
            this.lblMatKhau.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblMatKhau.Location = new System.Drawing.Point(368, 14);
            this.lblMatKhau.Text = "Mật khẩu (để trống nếu không đổi):";

            this.txtMatKhau.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtMatKhau.Location = new System.Drawing.Point(368, 34);
            this.txtMatKhau.Size = new System.Drawing.Size(210, 24);
            this.txtMatKhau.UseSystemPasswordChar = true;

            this.lblHoTen.AutoSize = true;
            this.lblHoTen.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblHoTen.Location = new System.Drawing.Point(16, 70);
            this.lblHoTen.Text = "Họ và tên (*):";

            this.txtHoTen.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtHoTen.Location = new System.Drawing.Point(16, 90);
            this.txtHoTen.Size = new System.Drawing.Size(250, 24);

            this.lblVaiTro.AutoSize = true;
            this.lblVaiTro.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblVaiTro.Location = new System.Drawing.Point(282, 70);
            this.lblVaiTro.Text = "Vai trò (*):";

            this.cboVaiTro.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboVaiTro.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cboVaiTro.Location = new System.Drawing.Point(282, 90);
            this.cboVaiTro.Size = new System.Drawing.Size(160, 24);
            this.cboVaiTro.SelectedIndexChanged += new System.EventHandler(this.cboVaiTro_SelectedIndexChanged);

            this.chkTrangThai.AutoSize = true;
            this.chkTrangThai.Checked = true;
            this.chkTrangThai.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkTrangThai.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.chkTrangThai.Location = new System.Drawing.Point(460, 92);
            this.chkTrangThai.Text = "Hoạt động";

            // grpNhanVienKho
            this.grpNhanVienKho.Controls.Add(this.dtpNgayVaoLam);
            this.grpNhanVienKho.Controls.Add(this.lblNgayVaoLam);
            this.grpNhanVienKho.Controls.Add(this.cboKho);
            this.grpNhanVienKho.Controls.Add(this.lblKho);
            this.grpNhanVienKho.Controls.Add(this.txtChucVu);
            this.grpNhanVienKho.Controls.Add(this.lblChucVu);
            this.grpNhanVienKho.Controls.Add(this.txtMaNV);
            this.grpNhanVienKho.Controls.Add(this.lblMaNV);
            this.grpNhanVienKho.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.grpNhanVienKho.Location = new System.Drawing.Point(600, 12);
            this.grpNhanVienKho.Size = new System.Drawing.Size(400, 175);
            this.grpNhanVienKho.TabStop = false;
            this.grpNhanVienKho.Text = "Thông tin Nhân viên kho (chỉ áp dụng vai trò NhanVien)";

            this.lblMaNV.AutoSize = true;
            this.lblMaNV.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblMaNV.Location = new System.Drawing.Point(14, 28);
            this.lblMaNV.Text = "Mã nhân viên (*):";

            this.txtMaNV.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtMaNV.Location = new System.Drawing.Point(14, 48);
            this.txtMaNV.Size = new System.Drawing.Size(170, 24);

            this.lblChucVu.AutoSize = true;
            this.lblChucVu.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblChucVu.Location = new System.Drawing.Point(200, 28);
            this.lblChucVu.Text = "Chức vụ:";

            this.txtChucVu.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtChucVu.Location = new System.Drawing.Point(200, 48);
            this.txtChucVu.Size = new System.Drawing.Size(184, 24);

            this.lblKho.AutoSize = true;
            this.lblKho.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblKho.Location = new System.Drawing.Point(14, 88);
            this.lblKho.Text = "Kho phân công:";

            this.cboKho.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboKho.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cboKho.Location = new System.Drawing.Point(14, 108);
            this.cboKho.Size = new System.Drawing.Size(170, 24);

            this.lblNgayVaoLam.AutoSize = true;
            this.lblNgayVaoLam.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblNgayVaoLam.Location = new System.Drawing.Point(200, 88);
            this.lblNgayVaoLam.Text = "Ngày vào làm:";

            this.dtpNgayVaoLam.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.dtpNgayVaoLam.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpNgayVaoLam.Location = new System.Drawing.Point(200, 108);
            this.dtpNgayVaoLam.Size = new System.Drawing.Size(184, 24);

            // Action Buttons
            this.btnThem.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnThem.FlatAppearance.BorderSize = 0;
            this.btnThem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThem.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnThem.ForeColor = System.Drawing.Color.White;
            this.btnThem.Location = new System.Drawing.Point(16, 150);
            this.btnThem.Size = new System.Drawing.Size(115, 36);
            this.btnThem.Text = "Thêm mới";
            this.btnThem.UseVisualStyleBackColor = false;
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);

            this.btnSua.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.btnSua.FlatAppearance.BorderSize = 0;
            this.btnSua.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSua.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnSua.ForeColor = System.Drawing.Color.White;
            this.btnSua.Location = new System.Drawing.Point(142, 150);
            this.btnSua.Size = new System.Drawing.Size(115, 36);
            this.btnSua.Text = "Cập nhật";
            this.btnSua.UseVisualStyleBackColor = false;
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);

            this.btnKhoaMo.BackColor = System.Drawing.Color.FromArgb(249, 115, 22);
            this.btnKhoaMo.FlatAppearance.BorderSize = 0;
            this.btnKhoaMo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKhoaMo.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnKhoaMo.ForeColor = System.Drawing.Color.White;
            this.btnKhoaMo.Location = new System.Drawing.Point(268, 150);
            this.btnKhoaMo.Size = new System.Drawing.Size(145, 36);
            this.btnKhoaMo.Text = "Khóa / Mở khóa";
            this.btnKhoaMo.UseVisualStyleBackColor = false;
            this.btnKhoaMo.Click += new System.EventHandler(this.btnKhoaMo_Click);

            this.btnLamMoi.BackColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.btnLamMoi.FlatAppearance.BorderSize = 0;
            this.btnLamMoi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLamMoi.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnLamMoi.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.btnLamMoi.Location = new System.Drawing.Point(424, 150);
            this.btnLamMoi.Size = new System.Drawing.Size(110, 36);
            this.btnLamMoi.Text = "Làm mới";
            this.btnLamMoi.UseVisualStyleBackColor = false;
            this.btnLamMoi.Click += new System.EventHandler(this.btnLamMoi_Click);

            // pnlList
            this.pnlList.BackColor = System.Drawing.Color.White;
            this.pnlList.Controls.Add(this.dgvTaiKhoan);
            this.pnlList.Controls.Add(this.pnlSearch);
            this.pnlList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlList.Padding = new System.Windows.Forms.Padding(12);

            this.pnlSearch.Controls.Add(this.cboLocVaiTro);
            this.pnlSearch.Controls.Add(this.lblLocVaiTro);
            this.pnlSearch.Controls.Add(this.btnTimKiem);
            this.pnlSearch.Controls.Add(this.txtTimKiem);
            this.pnlSearch.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSearch.Size = new System.Drawing.Size(994, 46);

            this.txtTimKiem.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtTimKiem.Location = new System.Drawing.Point(0, 6);
            this.txtTimKiem.Size = new System.Drawing.Size(280, 25);

            this.btnTimKiem.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnTimKiem.FlatAppearance.BorderSize = 0;
            this.btnTimKiem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTimKiem.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnTimKiem.ForeColor = System.Drawing.Color.White;
            this.btnTimKiem.Location = new System.Drawing.Point(290, 4);
            this.btnTimKiem.Size = new System.Drawing.Size(110, 32);
            this.btnTimKiem.Text = "Tìm kiếm";
            this.btnTimKiem.UseVisualStyleBackColor = false;
            this.btnTimKiem.Click += new System.EventHandler(this.btnTimKiem_Click);

            this.lblLocVaiTro.AutoSize = true;
            this.lblLocVaiTro.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblLocVaiTro.Location = new System.Drawing.Point(425, 10);
            this.lblLocVaiTro.Text = "Lọc vai trò:";

            this.cboLocVaiTro.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLocVaiTro.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cboLocVaiTro.Location = new System.Drawing.Point(505, 6);
            this.cboLocVaiTro.Size = new System.Drawing.Size(180, 24);
            this.cboLocVaiTro.SelectedIndexChanged += new System.EventHandler(this.cboLocVaiTro_SelectedIndexChanged);

            this.dgvTaiKhoan.AllowUserToAddRows = false;
            this.dgvTaiKhoan.AllowUserToDeleteRows = false;
            this.dgvTaiKhoan.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTaiKhoan.BackgroundColor = System.Drawing.Color.White;
            this.dgvTaiKhoan.ColumnHeadersHeight = 36;
            this.dgvTaiKhoan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvTaiKhoan.ReadOnly = true;
            this.dgvTaiKhoan.RowHeadersVisible = false;
            this.dgvTaiKhoan.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTaiKhoan.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvTaiKhoan_CellClick);

            // UC_TaiKhoan
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.Controls.Add(this.pnlList);
            this.Controls.Add(this.pnlInput);
            this.Name = "UC_TaiKhoan";
            this.Size = new System.Drawing.Size(1018, 624);
            this.Load += new System.EventHandler(this.UC_TaiKhoan_Load);
            this.pnlInput.ResumeLayout(false);
            this.pnlInput.PerformLayout();
            this.grpNhanVienKho.ResumeLayout(false);
            this.grpNhanVienKho.PerformLayout();
            this.pnlList.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTaiKhoan)).EndInit();
            this.pnlSearch.ResumeLayout(false);
            this.pnlSearch.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
