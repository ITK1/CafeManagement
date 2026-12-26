namespace CafeManagement.Forms
{
    partial class FrmDangNhap
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private System.Windows.Forms.Panel pnlLeft;
        private System.Windows.Forms.Panel pnlRight;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubTitle;
        private System.Windows.Forms.Label lblUser;
        private System.Windows.Forms.Label lblPass;
        private System.Windows.Forms.TextBox txtTenDangNhap;
        private System.Windows.Forms.TextBox txtMatKhau;
        private System.Windows.Forms.Button btnDangNhap;
        private System.Windows.Forms.Label lblLogo;
        private System.Windows.Forms.Label lblError;
        private System.Windows.Forms.CheckBox chkShowPassword;

        private void InitializeComponent()
        {
            this.pnlLeft = new System.Windows.Forms.Panel();
            this.pnlRight = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubTitle = new System.Windows.Forms.Label();
            this.lblUser = new System.Windows.Forms.Label();
            this.lblPass = new System.Windows.Forms.Label();
            this.txtTenDangNhap = new System.Windows.Forms.TextBox();
            this.txtMatKhau = new System.Windows.Forms.TextBox();
            this.btnDangNhap = new System.Windows.Forms.Button();
            this.lblLogo = new System.Windows.Forms.Label();
            this.lblError = new System.Windows.Forms.Label();
            this.chkShowPassword = new System.Windows.Forms.CheckBox();
            this.pnlRight.SuspendLayout();
            this.SuspendLayout();

            // pnlLeft (banner màu bên trái)
            this.pnlLeft.BackColor = System.Drawing.ColorTranslator.FromHtml("#6F4E37");
            this.pnlLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlLeft.Location = new System.Drawing.Point(0, 0);
            this.pnlLeft.Name = "pnlLeft";
            this.pnlLeft.Size = new System.Drawing.Size(380, 500);
            this.pnlLeft.TabIndex = 0;

            // lblLogo
            this.lblLogo.Font = new System.Drawing.Font("Segoe UI", 48F, System.Drawing.FontStyle.Bold);
            this.lblLogo.ForeColor = System.Drawing.Color.White;
            this.lblLogo.Location = new System.Drawing.Point(120, 160);
            this.lblLogo.Name = "lblLogo";
            this.lblLogo.Size = new System.Drawing.Size(140, 90);
            this.lblLogo.Text = "☕";
            this.lblLogo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            System.Windows.Forms.Label lblBrand = new System.Windows.Forms.Label();
            lblBrand.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            lblBrand.ForeColor = System.Drawing.Color.White;
            lblBrand.Location = new System.Drawing.Point(40, 260);
            lblBrand.Size = new System.Drawing.Size(300, 40);
            lblBrand.Text = "CAFE MANAGER";
            lblBrand.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            System.Windows.Forms.Label lblTag = new System.Windows.Forms.Label();
            lblTag.Font = new System.Drawing.Font("Segoe UI", 10F);
            lblTag.ForeColor = System.Drawing.Color.FromArgb(230, 220, 210);
            lblTag.Location = new System.Drawing.Point(40, 305);
            lblTag.Size = new System.Drawing.Size(300, 30);
            lblTag.Text = "Hệ thống quản lý quán Cà phê / Trà sữa";
            lblTag.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.pnlLeft.Controls.Add(this.lblLogo);
            this.pnlLeft.Controls.Add(lblBrand);
            this.pnlLeft.Controls.Add(lblTag);

            // pnlRight
            this.pnlRight.BackColor = System.Drawing.Color.White;
            this.pnlRight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRight.Location = new System.Drawing.Point(380, 0);
            this.pnlRight.Name = "pnlRight";
            this.pnlRight.Size = new System.Drawing.Size(420, 500);
            this.pnlRight.TabIndex = 1;

            // lblTitle
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.ColorTranslator.FromHtml("#3E2723");
            this.lblTitle.Location = new System.Drawing.Point(60, 90);
            this.lblTitle.Size = new System.Drawing.Size(300, 45);
            this.lblTitle.Text = "Đăng nhập";

            // lblSubTitle
            this.lblSubTitle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSubTitle.ForeColor = System.Drawing.Color.Gray;
            this.lblSubTitle.Location = new System.Drawing.Point(62, 135);
            this.lblSubTitle.Size = new System.Drawing.Size(300, 25);
            this.lblSubTitle.Text = "Vui lòng đăng nhập để tiếp tục";

            // lblUser
            this.lblUser.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblUser.ForeColor = System.Drawing.ColorTranslator.FromHtml("#3E2723");
            this.lblUser.Location = new System.Drawing.Point(62, 195);
            this.lblUser.Size = new System.Drawing.Size(150, 23);
            this.lblUser.Text = "Tên đăng nhập";

            // txtTenDangNhap
            this.txtTenDangNhap.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.txtTenDangNhap.Location = new System.Drawing.Point(62, 222);
            this.txtTenDangNhap.Size = new System.Drawing.Size(300, 32);
            this.txtTenDangNhap.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;

            // lblPass
            this.lblPass.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblPass.ForeColor = System.Drawing.ColorTranslator.FromHtml("#3E2723");
            this.lblPass.Location = new System.Drawing.Point(62, 270);
            this.lblPass.Size = new System.Drawing.Size(150, 23);
            this.lblPass.Text = "Mật khẩu";

            // txtMatKhau
            this.txtMatKhau.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.txtMatKhau.Location = new System.Drawing.Point(62, 297);
            this.txtMatKhau.Size = new System.Drawing.Size(300, 32);
            this.txtMatKhau.UseSystemPasswordChar = true;
            this.txtMatKhau.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;

            // chkShowPassword
            this.chkShowPassword.AutoSize = true;
            this.chkShowPassword.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.chkShowPassword.ForeColor = System.Drawing.Color.Gray;
            this.chkShowPassword.Location = new System.Drawing.Point(62, 335);
            this.chkShowPassword.Text = "Hiện mật khẩu";
            this.chkShowPassword.CheckedChanged += new System.EventHandler(this.chkShowPassword_CheckedChanged);

            // lblError
            this.lblError.ForeColor = System.Drawing.Color.Red;
            this.lblError.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblError.Location = new System.Drawing.Point(62, 360);
            this.lblError.Size = new System.Drawing.Size(320, 40);
            this.lblError.Text = "";

            // btnDangNhap
            this.btnDangNhap.BackColor = System.Drawing.ColorTranslator.FromHtml("#6F4E37");
            this.btnDangNhap.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDangNhap.FlatAppearance.BorderSize = 0;
            this.btnDangNhap.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnDangNhap.ForeColor = System.Drawing.Color.White;
            this.btnDangNhap.Location = new System.Drawing.Point(62, 405);
            this.btnDangNhap.Size = new System.Drawing.Size(300, 45);
            this.btnDangNhap.Text = "ĐĂNG NHẬP";
            this.btnDangNhap.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDangNhap.Click += new System.EventHandler(this.btnDangNhap_Click);

            this.pnlRight.Controls.Add(this.lblTitle);
            this.pnlRight.Controls.Add(this.lblSubTitle);
            this.pnlRight.Controls.Add(this.lblUser);
            this.pnlRight.Controls.Add(this.txtTenDangNhap);
            this.pnlRight.Controls.Add(this.lblPass);
            this.pnlRight.Controls.Add(this.txtMatKhau);
            this.pnlRight.Controls.Add(this.chkShowPassword);
            this.pnlRight.Controls.Add(this.lblError);
            this.pnlRight.Controls.Add(this.btnDangNhap);

            // FrmDangNhap
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(800, 500);
            this.Controls.Add(this.pnlRight);
            this.Controls.Add(this.pnlLeft);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FrmDangNhap";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Đăng nhập - Cafe Manager";
            this.KeyPreview = true;
            this.pnlRight.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion
    }
}
