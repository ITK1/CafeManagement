namespace CafeManagement.Forms
{
    partial class FrmMain
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Panel pnlContent;
        private System.Windows.Forms.Label lblAppName;
        private System.Windows.Forms.Label lblUserInfo;
        private System.Windows.Forms.Label lblClock;
        private System.Windows.Forms.Button btnBan;
        private System.Windows.Forms.Button btnMenu;
        private System.Windows.Forms.Button btnNhanVien;
        private System.Windows.Forms.Button btnBaoCao;
        private System.Windows.Forms.Button btnLichSu;
        private System.Windows.Forms.Button btnDangXuat;
        private System.Windows.Forms.Timer timerClock;

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.pnlContent = new System.Windows.Forms.Panel();
            this.lblAppName = new System.Windows.Forms.Label();
            this.lblUserInfo = new System.Windows.Forms.Label();
            this.lblClock = new System.Windows.Forms.Label();
            this.btnBan = new System.Windows.Forms.Button();
            this.btnMenu = new System.Windows.Forms.Button();
            this.btnNhanVien = new System.Windows.Forms.Button();
            this.btnBaoCao = new System.Windows.Forms.Button();
            this.btnLichSu = new System.Windows.Forms.Button();
            this.btnDangXuat = new System.Windows.Forms.Button();
            this.timerClock = new System.Windows.Forms.Timer(this.components);
            this.SuspendLayout();

            // pnlSidebar
            this.pnlSidebar.BackColor = System.Drawing.ColorTranslator.FromHtml("#3E2723");
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Size = new System.Drawing.Size(220, 700);

            // lblAppName
            this.lblAppName.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblAppName.ForeColor = System.Drawing.Color.White;
            this.lblAppName.Location = new System.Drawing.Point(20, 25);
            this.lblAppName.Size = new System.Drawing.Size(180, 50);
            this.lblAppName.Text = "☕ CAFE MANAGER";

            SetupSidebarButton(this.btnBan, "🪑  Quản lý bàn", 100);
            SetupSidebarButton(this.btnMenu, "📋  Quản lý Menu", 155);
            SetupSidebarButton(this.btnLichSu, "🧾  Lịch sử hóa đơn", 210);
            SetupSidebarButton(this.btnBaoCao, "📊  Báo cáo doanh thu", 265);
            SetupSidebarButton(this.btnNhanVien, "👤  Quản lý nhân viên", 320);
            SetupSidebarButton(this.btnDangXuat, "🚪  Đăng xuất", 620);
            this.btnDangXuat.BackColor = System.Drawing.ColorTranslator.FromHtml("#5D4037");

            this.btnBan.Click += new System.EventHandler(this.btnBan_Click);
            this.btnMenu.Click += new System.EventHandler(this.btnMenu_Click);
            this.btnLichSu.Click += new System.EventHandler(this.btnLichSu_Click);
            this.btnBaoCao.Click += new System.EventHandler(this.btnBaoCao_Click);
            this.btnNhanVien.Click += new System.EventHandler(this.btnNhanVien_Click);
            this.btnDangXuat.Click += new System.EventHandler(this.btnDangXuat_Click);

            this.pnlSidebar.Controls.Add(this.lblAppName);
            this.pnlSidebar.Controls.Add(this.btnBan);
            this.pnlSidebar.Controls.Add(this.btnMenu);
            this.pnlSidebar.Controls.Add(this.btnLichSu);
            this.pnlSidebar.Controls.Add(this.btnBaoCao);
            this.pnlSidebar.Controls.Add(this.btnNhanVien);
            this.pnlSidebar.Controls.Add(this.btnDangXuat);

            // pnlHeader
            this.pnlHeader.BackColor = System.Drawing.Color.White;
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Size = new System.Drawing.Size(1000, 60);
            this.pnlHeader.Padding = new System.Windows.Forms.Padding(0, 0, 0, 1);

            // lblUserInfo
            this.lblUserInfo.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblUserInfo.ForeColor = System.Drawing.ColorTranslator.FromHtml("#3E2723");
            this.lblUserInfo.Location = new System.Drawing.Point(30, 18);
            this.lblUserInfo.Size = new System.Drawing.Size(400, 25);
            this.lblUserInfo.Text = "Xin chào, Nhân viên";

            // lblClock
            this.lblClock.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblClock.ForeColor = System.Drawing.Color.Gray;
            this.lblClock.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.lblClock.Location = new System.Drawing.Point(700, 20);
            this.lblClock.Size = new System.Drawing.Size(260, 25);
            this.lblClock.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            this.timerClock.Interval = 1000;
            this.timerClock.Tick += new System.EventHandler(this.timerClock_Tick);

            this.pnlHeader.Controls.Add(this.lblUserInfo);
            this.pnlHeader.Controls.Add(this.lblClock);

            // pnlContent - nơi load các UserControl module con
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.BackColor = System.Drawing.Color.FromArgb(245, 242, 238);
            this.pnlContent.Padding = new System.Windows.Forms.Padding(15);

            // FrmMain
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(1200, 700);
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.pnlSidebar);
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Name = "FrmMain";
            this.Text = "Cafe Manager - Hệ thống quản lý quán Cà phê/Trà sữa";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.ResumeLayout(false);
        }

        private void SetupSidebarButton(System.Windows.Forms.Button btn, string text, int top)
        {
            btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = System.Drawing.ColorTranslator.FromHtml("#3E2723");
            btn.ForeColor = System.Drawing.Color.White;
            btn.Font = new System.Drawing.Font("Segoe UI", 11F);
            btn.Location = new System.Drawing.Point(0, top);
            btn.Size = new System.Drawing.Size(220, 48);
            btn.Text = text;
            btn.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            btn.Padding = new System.Windows.Forms.Padding(25, 0, 0, 0);
            btn.Cursor = System.Windows.Forms.Cursors.Hand;
            btn.FlatAppearance.MouseOverBackColor = System.Drawing.ColorTranslator.FromHtml("#5D4037");
        }
    }
}
