namespace QuanLyNoiThat.Forms
{
    partial class UC_QuanLyXML
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblLoaiDuLieu;
        private System.Windows.Forms.ComboBox cboLoaiDuLieu;
        private System.Windows.Forms.Button btnXuatXml;
        private System.Windows.Forms.Button btnNhapXml;
        private System.Windows.Forms.Button btnXacNhanNhap;
        private System.Windows.Forms.Panel pnlFileStatus;
        private System.Windows.Forms.Label lblFileTitle;
        private System.Windows.Forms.Label lblFilePath;
        private System.Windows.Forms.Label lblThongBao;
        private System.Windows.Forms.Panel pnlSummary;
        private System.Windows.Forms.Label lblTongDoc;
        private System.Windows.Forms.Label lblHopLe;
        private System.Windows.Forms.Label lblTrungSql;
        private System.Windows.Forms.Label lblSoLoi;
        private System.Windows.Forms.Panel pnlGrid;
        private System.Windows.Forms.Label lblGridTitle;
        private System.Windows.Forms.DataGridView dgvChiTietLoi;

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
            this.pnlTop = new System.Windows.Forms.Panel();
            this.btnXacNhanNhap = new System.Windows.Forms.Button();
            this.btnNhapXml = new System.Windows.Forms.Button();
            this.btnXuatXml = new System.Windows.Forms.Button();
            this.cboLoaiDuLieu = new System.Windows.Forms.ComboBox();
            this.lblLoaiDuLieu = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlFileStatus = new System.Windows.Forms.Panel();
            this.lblThongBao = new System.Windows.Forms.Label();
            this.lblFilePath = new System.Windows.Forms.Label();
            this.lblFileTitle = new System.Windows.Forms.Label();
            this.pnlSummary = new System.Windows.Forms.Panel();
            this.lblSoLoi = new System.Windows.Forms.Label();
            this.lblTrungSql = new System.Windows.Forms.Label();
            this.lblHopLe = new System.Windows.Forms.Label();
            this.lblTongDoc = new System.Windows.Forms.Label();
            this.pnlGrid = new System.Windows.Forms.Panel();
            this.dgvChiTietLoi = new System.Windows.Forms.DataGridView();
            this.lblGridTitle = new System.Windows.Forms.Label();
            this.pnlTop.SuspendLayout();
            this.pnlFileStatus.SuspendLayout();
            this.pnlSummary.SuspendLayout();
            this.pnlGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvChiTietLoi)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlTop
            // 
            this.pnlTop.BackColor = System.Drawing.Color.White;
            this.pnlTop.Controls.Add(this.btnXacNhanNhap);
            this.pnlTop.Controls.Add(this.btnNhapXml);
            this.pnlTop.Controls.Add(this.btnXuatXml);
            this.pnlTop.Controls.Add(this.cboLoaiDuLieu);
            this.pnlTop.Controls.Add(this.lblLoaiDuLieu);
            this.pnlTop.Controls.Add(this.lblTitle);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(0, 0);
            this.pnlTop.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(1357, 133);
            this.pnlTop.TabIndex = 3;
            // 
            // btnXacNhanNhap
            // 
            this.btnXacNhanNhap.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(115)))), ((int)(((byte)(22)))));
            this.btnXacNhanNhap.Enabled = false;
            this.btnXacNhanNhap.FlatAppearance.BorderSize = 0;
            this.btnXacNhanNhap.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXacNhanNhap.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnXacNhanNhap.ForeColor = System.Drawing.Color.White;
            this.btnXacNhanNhap.Location = new System.Drawing.Point(899, 58);
            this.btnXacNhanNhap.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnXacNhanNhap.Name = "btnXacNhanNhap";
            this.btnXacNhanNhap.Size = new System.Drawing.Size(280, 44);
            this.btnXacNhanNhap.TabIndex = 0;
            this.btnXacNhanNhap.Text = "Xác nhận nhập vào SQL";
            this.btnXacNhanNhap.UseVisualStyleBackColor = false;
            this.btnXacNhanNhap.Click += new System.EventHandler(this.btnXacNhanNhap_Click);
            // 
            // btnNhapXml
            // 
            this.btnNhapXml.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnNhapXml.FlatAppearance.BorderSize = 0;
            this.btnNhapXml.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNhapXml.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnNhapXml.ForeColor = System.Drawing.Color.White;
            this.btnNhapXml.Location = new System.Drawing.Point(676, 58);
            this.btnNhapXml.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnNhapXml.Name = "btnNhapXml";
            this.btnNhapXml.Size = new System.Drawing.Size(207, 44);
            this.btnNhapXml.TabIndex = 1;
            this.btnNhapXml.Text = "Nhập XML (Chọn file)";
            this.btnNhapXml.UseVisualStyleBackColor = false;
            this.btnNhapXml.Click += new System.EventHandler(this.btnNhapXml_Click);
            // 
            // btnXuatXml
            // 
            this.btnXuatXml.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnXuatXml.FlatAppearance.BorderSize = 0;
            this.btnXuatXml.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXuatXml.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnXuatXml.ForeColor = System.Drawing.Color.White;
            this.btnXuatXml.Location = new System.Drawing.Point(480, 58);
            this.btnXuatXml.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnXuatXml.Name = "btnXuatXml";
            this.btnXuatXml.Size = new System.Drawing.Size(180, 44);
            this.btnXuatXml.TabIndex = 2;
            this.btnXuatXml.Text = "Xuất XML";
            this.btnXuatXml.UseVisualStyleBackColor = false;
            this.btnXuatXml.Click += new System.EventHandler(this.btnXuatXml_Click);
            // 
            // cboLoaiDuLieu
            // 
            this.cboLoaiDuLieu.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLoaiDuLieu.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboLoaiDuLieu.Location = new System.Drawing.Point(144, 64);
            this.cboLoaiDuLieu.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cboLoaiDuLieu.Name = "cboLoaiDuLieu";
            this.cboLoaiDuLieu.Size = new System.Drawing.Size(305, 31);
            this.cboLoaiDuLieu.TabIndex = 3;
            // 
            // lblLoaiDuLieu
            // 
            this.lblLoaiDuLieu.AutoSize = true;
            this.lblLoaiDuLieu.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblLoaiDuLieu.Location = new System.Drawing.Point(21, 69);
            this.lblLoaiDuLieu.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblLoaiDuLieu.Name = "lblLoaiDuLieu";
            this.lblLoaiDuLieu.Size = new System.Drawing.Size(93, 21);
            this.lblLoaiDuLieu.TabIndex = 4;
            this.lblLoaiDuLieu.Text = "Loại dữ liệu:";
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblTitle.Location = new System.Drawing.Point(21, 15);
            this.lblTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(461, 28);
            this.lblTitle.TabIndex = 5;
            this.lblTitle.Text = "Nhập / Xuất dữ liệu XML (SQL Server <-> XML)";
            // 
            // pnlFileStatus
            // 
            this.pnlFileStatus.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.pnlFileStatus.Controls.Add(this.lblThongBao);
            this.pnlFileStatus.Controls.Add(this.lblFilePath);
            this.pnlFileStatus.Controls.Add(this.lblFileTitle);
            this.pnlFileStatus.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFileStatus.Location = new System.Drawing.Point(0, 133);
            this.pnlFileStatus.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlFileStatus.Name = "pnlFileStatus";
            this.pnlFileStatus.Size = new System.Drawing.Size(1357, 89);
            this.pnlFileStatus.TabIndex = 2;
            // 
            // lblThongBao
            // 
            this.lblThongBao.AutoSize = true;
            this.lblThongBao.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblThongBao.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.lblThongBao.Location = new System.Drawing.Point(21, 49);
            this.lblThongBao.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblThongBao.Name = "lblThongBao";
            this.lblThongBao.Size = new System.Drawing.Size(292, 21);
            this.lblThongBao.TabIndex = 0;
            this.lblThongBao.Text = "Sẵn sàng thực hiện Nhập / Xuất XML.";
            // 
            // lblFilePath
            // 
            this.lblFilePath.AutoSize = true;
            this.lblFilePath.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblFilePath.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblFilePath.Location = new System.Drawing.Point(193, 15);
            this.lblFilePath.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblFilePath.Name = "lblFilePath";
            this.lblFilePath.Size = new System.Drawing.Size(120, 21);
            this.lblFilePath.TabIndex = 1;
            this.lblFilePath.Text = "(Chưa chọn tệp)";
            // 
            // lblFileTitle
            // 
            this.lblFileTitle.AutoSize = true;
            this.lblFileTitle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblFileTitle.Location = new System.Drawing.Point(21, 15);
            this.lblFileTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblFileTitle.Name = "lblFileTitle";
            this.lblFileTitle.Size = new System.Drawing.Size(144, 21);
            this.lblFileTitle.TabIndex = 2;
            this.lblFileTitle.Text = "Tệp XML đã chọn:";
            // 
            // pnlSummary
            // 
            this.pnlSummary.BackColor = System.Drawing.Color.White;
            this.pnlSummary.Controls.Add(this.lblSoLoi);
            this.pnlSummary.Controls.Add(this.lblTrungSql);
            this.pnlSummary.Controls.Add(this.lblHopLe);
            this.pnlSummary.Controls.Add(this.lblTongDoc);
            this.pnlSummary.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSummary.Location = new System.Drawing.Point(0, 222);
            this.pnlSummary.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlSummary.Name = "pnlSummary";
            this.pnlSummary.Size = new System.Drawing.Size(1357, 59);
            this.pnlSummary.TabIndex = 1;
            // 
            // lblSoLoi
            // 
            this.lblSoLoi.AutoSize = true;
            this.lblSoLoi.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblSoLoi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.lblSoLoi.Location = new System.Drawing.Point(827, 17);
            this.lblSoLoi.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSoLoi.Name = "lblSoLoi";
            this.lblSoLoi.Size = new System.Drawing.Size(180, 23);
            this.lblSoLoi.TabIndex = 0;
            this.lblSoLoi.Text = "Không hợp lệ / Lỗi: 0";
            // 
            // lblTrungSql
            // 
            this.lblTrungSql.AutoSize = true;
            this.lblTrungSql.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTrungSql.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(88)))), ((int)(((byte)(12)))));
            this.lblTrungSql.Location = new System.Drawing.Point(493, 17);
            this.lblTrungSql.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTrungSql.Name = "lblTrungSql";
            this.lblTrungSql.Size = new System.Drawing.Size(217, 23);
            this.lblTrungSql.TabIndex = 1;
            this.lblTrungSql.Text = "Trùng mã SQL (bỏ qua): 0";
            // 
            // lblHopLe
            // 
            this.lblHopLe.AutoSize = true;
            this.lblHopLe.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblHopLe.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(163)))), ((int)(((byte)(74)))));
            this.lblHopLe.Location = new System.Drawing.Point(240, 17);
            this.lblHopLe.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblHopLe.Name = "lblHopLe";
            this.lblHopLe.Size = new System.Drawing.Size(133, 23);
            this.lblHopLe.TabIndex = 2;
            this.lblHopLe.Text = "Hợp lệ (mới): 0";
            // 
            // lblTongDoc
            // 
            this.lblTongDoc.AutoSize = true;
            this.lblTongDoc.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTongDoc.Location = new System.Drawing.Point(21, 17);
            this.lblTongDoc.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTongDoc.Name = "lblTongDoc";
            this.lblTongDoc.Size = new System.Drawing.Size(105, 23);
            this.lblTongDoc.TabIndex = 3;
            this.lblTongDoc.Text = "Tổng đọc: 0";
            // 
            // pnlGrid
            // 
            this.pnlGrid.BackColor = System.Drawing.Color.White;
            this.pnlGrid.Controls.Add(this.dgvChiTietLoi);
            this.pnlGrid.Controls.Add(this.lblGridTitle);
            this.pnlGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlGrid.Location = new System.Drawing.Point(0, 281);
            this.pnlGrid.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlGrid.Name = "pnlGrid";
            this.pnlGrid.Padding = new System.Windows.Forms.Padding(21, 20, 21, 20);
            this.pnlGrid.Size = new System.Drawing.Size(1357, 487);
            this.pnlGrid.TabIndex = 0;
            // 
            // dgvChiTietLoi
            // 
            this.dgvChiTietLoi.AllowUserToAddRows = false;
            this.dgvChiTietLoi.AllowUserToDeleteRows = false;
            this.dgvChiTietLoi.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvChiTietLoi.BackgroundColor = System.Drawing.Color.White;
            this.dgvChiTietLoi.ColumnHeadersHeight = 34;
            this.dgvChiTietLoi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvChiTietLoi.Location = new System.Drawing.Point(21, 53);
            this.dgvChiTietLoi.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dgvChiTietLoi.Name = "dgvChiTietLoi";
            this.dgvChiTietLoi.ReadOnly = true;
            this.dgvChiTietLoi.RowHeadersVisible = false;
            this.dgvChiTietLoi.RowHeadersWidth = 51;
            this.dgvChiTietLoi.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvChiTietLoi.Size = new System.Drawing.Size(1315, 414);
            this.dgvChiTietLoi.TabIndex = 0;
            // 
            // lblGridTitle
            // 
            this.lblGridTitle.AutoSize = true;
            this.lblGridTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblGridTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblGridTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblGridTitle.Location = new System.Drawing.Point(21, 20);
            this.lblGridTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblGridTitle.Name = "lblGridTitle";
            this.lblGridTitle.Padding = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.lblGridTitle.Size = new System.Drawing.Size(431, 33);
            this.lblGridTitle.TabIndex = 1;
            this.lblGridTitle.Text = "Chi tiết bản ghi trùng mã hoặc lỗi khi kiểm tra XML:";
            // 
            // UC_QuanLyXML
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.Controls.Add(this.pnlGrid);
            this.Controls.Add(this.pnlSummary);
            this.Controls.Add(this.pnlFileStatus);
            this.Controls.Add(this.pnlTop);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "UC_QuanLyXML";
            this.Size = new System.Drawing.Size(1357, 768);
            this.Load += new System.EventHandler(this.UC_QuanLyXML_Load);
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.pnlFileStatus.ResumeLayout(false);
            this.pnlFileStatus.PerformLayout();
            this.pnlSummary.ResumeLayout(false);
            this.pnlSummary.PerformLayout();
            this.pnlGrid.ResumeLayout(false);
            this.pnlGrid.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvChiTietLoi)).EndInit();
            this.ResumeLayout(false);

        }
    }
}
