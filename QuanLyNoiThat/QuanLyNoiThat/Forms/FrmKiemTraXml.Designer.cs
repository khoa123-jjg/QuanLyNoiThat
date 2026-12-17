
namespace QuanLyNoiThat.Forms
{
    partial class FrmKiemTraXml
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btnKiemTra;
        private System.Windows.Forms.Button btnXuatBaoCao;
        private System.Windows.Forms.Button btnDong;
        private System.Windows.Forms.TextBox txtKetQua;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlTop = new System.Windows.Forms.Panel();
            this.btnDong = new System.Windows.Forms.Button();
            this.btnXuatBaoCao = new System.Windows.Forms.Button();
            this.btnKiemTra = new System.Windows.Forms.Button();
            this.lblTitle = new System.Windows.Forms.Label();
            this.txtKetQua = new System.Windows.Forms.TextBox();

            this.pnlTop.SuspendLayout();
            this.SuspendLayout();

            // pnlTop
            this.pnlTop.BackColor = System.Drawing.Color.White;
            this.pnlTop.Controls.Add(this.btnDong);
            this.pnlTop.Controls.Add(this.btnXuatBaoCao);
            this.pnlTop.Controls.Add(this.btnKiemTra);
            this.pnlTop.Controls.Add(this.lblTitle);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(0, 0);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(900, 68);
            this.pnlTop.TabIndex = 0;

            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font(
                "Segoe UI", 11.5F,
                System.Drawing.FontStyle.Bold);

            this.lblTitle.ForeColor =
                System.Drawing.Color.FromArgb(30, 41, 59);

            this.lblTitle.Location =
                new System.Drawing.Point(16, 23);

            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size =
                new System.Drawing.Size(130, 21);

            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "BÁO CÁO / XML";

            // btnKiemTra
            this.btnKiemTra.Anchor =
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Right;

            this.btnKiemTra.BackColor =
                System.Drawing.Color.FromArgb(37, 99, 235);

            this.btnKiemTra.FlatAppearance.BorderSize = 0;
            this.btnKiemTra.FlatStyle =
                System.Windows.Forms.FlatStyle.Flat;

            this.btnKiemTra.Font = new System.Drawing.Font(
                "Segoe UI", 9.5F,
                System.Drawing.FontStyle.Bold);

            this.btnKiemTra.ForeColor =
                System.Drawing.Color.White;

            this.btnKiemTra.Location =
                new System.Drawing.Point(440, 16);

            this.btnKiemTra.Name = "btnKiemTra";
            this.btnKiemTra.Size =
                new System.Drawing.Size(160, 36);

            this.btnKiemTra.TabIndex = 1;
            this.btnKiemTra.Text = "Kiểm tra XML";
            this.btnKiemTra.UseVisualStyleBackColor = false;
            this.btnKiemTra.Click +=
                new System.EventHandler(this.btnKiemTra_Click);

            // btnXuatBaoCao
            this.btnXuatBaoCao.Anchor =
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Right;

            this.btnXuatBaoCao.BackColor =
                System.Drawing.Color.FromArgb(234, 88, 12);

            this.btnXuatBaoCao.FlatAppearance.BorderSize = 0;
            this.btnXuatBaoCao.FlatStyle =
                System.Windows.Forms.FlatStyle.Flat;

            this.btnXuatBaoCao.Font = new System.Drawing.Font(
                "Segoe UI", 9.5F,
                System.Drawing.FontStyle.Bold);

            this.btnXuatBaoCao.ForeColor =
                System.Drawing.Color.White;

            this.btnXuatBaoCao.Location =
                new System.Drawing.Point(610, 16);

            this.btnXuatBaoCao.Name = "btnXuatBaoCao";
            this.btnXuatBaoCao.Size =
                new System.Drawing.Size(165, 36);

            this.btnXuatBaoCao.TabIndex = 2;
            this.btnXuatBaoCao.Text = "Xuất báo cáo XML";
            this.btnXuatBaoCao.UseVisualStyleBackColor = false;
            this.btnXuatBaoCao.Enabled = false;
            this.btnXuatBaoCao.Click +=
                new System.EventHandler(this.btnXuatBaoCao_Click);

            // btnDong
            this.btnDong.Anchor =
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Right;

            this.btnDong.BackColor =
                System.Drawing.Color.FromArgb(226, 232, 240);

            this.btnDong.FlatAppearance.BorderSize = 0;
            this.btnDong.FlatStyle =
                System.Windows.Forms.FlatStyle.Flat;

            this.btnDong.Font = new System.Drawing.Font(
                "Segoe UI", 9.5F);

            this.btnDong.ForeColor =
                System.Drawing.Color.FromArgb(30, 41, 59);

            this.btnDong.Location =
                new System.Drawing.Point(785, 16);

            this.btnDong.Name = "btnDong";
            this.btnDong.Size =
                new System.Drawing.Size(100, 36);

            this.btnDong.TabIndex = 3;
            this.btnDong.Text = "Đóng";
            this.btnDong.UseVisualStyleBackColor = false;
            this.btnDong.Click +=
                new System.EventHandler(this.btnDong_Click);

            // txtKetQua
            this.txtKetQua.BackColor =
                System.Drawing.Color.White;

            this.txtKetQua.Dock =
                System.Windows.Forms.DockStyle.Fill;

            this.txtKetQua.Font =
                new System.Drawing.Font("Consolas", 10F);

            this.txtKetQua.Location =
                new System.Drawing.Point(0, 68);

            this.txtKetQua.Multiline = true;
            this.txtKetQua.Name = "txtKetQua";
            this.txtKetQua.ReadOnly = true;

            this.txtKetQua.ScrollBars =
                System.Windows.Forms.ScrollBars.Both;

            this.txtKetQua.TabIndex = 1;
            this.txtKetQua.WordWrap = false;

            // FrmKiemTraXml
            this.AutoScaleDimensions =
                new System.Drawing.SizeF(6F, 13F);

            this.AutoScaleMode =
                System.Windows.Forms.AutoScaleMode.Font;

            this.ClientSize =
                new System.Drawing.Size(900, 500);

            this.Controls.Add(this.txtKetQua);
            this.Controls.Add(this.pnlTop);

            this.MinimumSize =
                new System.Drawing.Size(760, 420);

            this.Name = "FrmKiemTraXml";
            this.StartPosition =
                System.Windows.Forms.FormStartPosition.CenterParent;

            this.Text = "Báo cáo / XML";

            this.Load +=
                new System.EventHandler(this.FrmKiemTraXml_Load);

            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
