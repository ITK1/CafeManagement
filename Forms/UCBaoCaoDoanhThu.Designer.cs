namespace CafeManagement.Forms
{
    partial class UCBaoCaoDoanhThu
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblTuNgay;
        private System.Windows.Forms.DateTimePicker dtpTuNgay;
        private System.Windows.Forms.Label lblDenNgay;
        private System.Windows.Forms.DateTimePicker dtpDenNgay;
        private System.Windows.Forms.Button btnXemBaoCao;
        private System.Windows.Forms.Panel pnlCards;
        private System.Windows.Forms.Panel pnlCard1;
        private System.Windows.Forms.Panel pnlCard2;
        private System.Windows.Forms.Panel pnlCard3;
        private System.Windows.Forms.Label lblCard1Title;
        private System.Windows.Forms.Label lblCard1Value;
        private System.Windows.Forms.Label lblCard2Title;
        private System.Windows.Forms.Label lblCard2Value;
        private System.Windows.Forms.Label lblCard3Title;
        private System.Windows.Forms.Label lblCard3Value;
        private System.Windows.Forms.TabControl tabBaoCao;
        private System.Windows.Forms.TabPage tabDoanhThuNgay;
        private System.Windows.Forms.TabPage tabSanPhamBanChay;
        private System.Windows.Forms.TabPage tabNhanVien;
        private System.Windows.Forms.DataGridView dgvDoanhThuNgay;
        private System.Windows.Forms.DataGridView dgvSanPhamBanChay;
        private System.Windows.Forms.DataGridView dgvNhanVien;

        private void InitializeComponent()
        {
            this.pnlTop = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblTuNgay = new System.Windows.Forms.Label();
            this.dtpTuNgay = new System.Windows.Forms.DateTimePicker();
            this.lblDenNgay = new System.Windows.Forms.Label();
            this.dtpDenNgay = new System.Windows.Forms.DateTimePicker();
            this.btnXemBaoCao = new System.Windows.Forms.Button();
            this.pnlCards = new System.Windows.Forms.Panel();
            this.pnlCard1 = new System.Windows.Forms.Panel();
            this.pnlCard2 = new System.Windows.Forms.Panel();
            this.pnlCard3 = new System.Windows.Forms.Panel();
            this.lblCard1Title = new System.Windows.Forms.Label();
            this.lblCard1Value = new System.Windows.Forms.Label();
            this.lblCard2Title = new System.Windows.Forms.Label();
            this.lblCard2Value = new System.Windows.Forms.Label();
            this.lblCard3Title = new System.Windows.Forms.Label();
            this.lblCard3Value = new System.Windows.Forms.Label();
            this.tabBaoCao = new System.Windows.Forms.TabControl();
            this.tabDoanhThuNgay = new System.Windows.Forms.TabPage();
            this.tabSanPhamBanChay = new System.Windows.Forms.TabPage();
            this.tabNhanVien = new System.Windows.Forms.TabPage();
            this.dgvDoanhThuNgay = new System.Windows.Forms.DataGridView();
            this.dgvSanPhamBanChay = new System.Windows.Forms.DataGridView();
            this.dgvNhanVien = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDoanhThuNgay)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSanPhamBanChay)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvNhanVien)).BeginInit();
            this.tabBaoCao.SuspendLayout();
            this.tabDoanhThuNgay.SuspendLayout();
            this.tabSanPhamBanChay.SuspendLayout();
            this.tabNhanVien.SuspendLayout();
            this.SuspendLayout();

            // pnlTop
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Height = 70;
            this.pnlTop.BackColor = System.Drawing.Color.White;

            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.ColorTranslator.FromHtml("#3E2723");
            this.lblTitle.Location = new System.Drawing.Point(15, 22);
            this.lblTitle.Size = new System.Drawing.Size(260, 30);
            this.lblTitle.Text = "📊 BÁO CÁO DOANH THU";

            this.lblTuNgay.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblTuNgay.Location = new System.Drawing.Point(300, 26);
            this.lblTuNgay.Size = new System.Drawing.Size(55, 23);
            this.lblTuNgay.Text = "Từ ngày:";

            this.dtpTuNgay.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.dtpTuNgay.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpTuNgay.Location = new System.Drawing.Point(360, 23);
            this.dtpTuNgay.Size = new System.Drawing.Size(120, 28);

            this.lblDenNgay.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblDenNgay.Location = new System.Drawing.Point(495, 26);
            this.lblDenNgay.Size = new System.Drawing.Size(65, 23);
            this.lblDenNgay.Text = "Đến ngày:";

            this.dtpDenNgay.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.dtpDenNgay.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDenNgay.Location = new System.Drawing.Point(565, 23);
            this.dtpDenNgay.Size = new System.Drawing.Size(120, 28);

            this.btnXemBaoCao.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnXemBaoCao.BackColor = System.Drawing.ColorTranslator.FromHtml("#6F4E37");
            this.btnXemBaoCao.ForeColor = System.Drawing.Color.White;
            this.btnXemBaoCao.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXemBaoCao.FlatAppearance.BorderSize = 0;
            this.btnXemBaoCao.Location = new System.Drawing.Point(700, 21);
            this.btnXemBaoCao.Size = new System.Drawing.Size(130, 32);
            this.btnXemBaoCao.Text = "📈 Xem báo cáo";
            this.btnXemBaoCao.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnXemBaoCao.Click += new System.EventHandler(this.btnXemBaoCao_Click);

            this.pnlTop.Controls.Add(this.lblTitle);
            this.pnlTop.Controls.Add(this.lblTuNgay);
            this.pnlTop.Controls.Add(this.dtpTuNgay);
            this.pnlTop.Controls.Add(this.lblDenNgay);
            this.pnlTop.Controls.Add(this.dtpDenNgay);
            this.pnlTop.Controls.Add(this.btnXemBaoCao);

            // pnlCards (3 card thống kê nhanh)
            this.pnlCards.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlCards.Height = 110;
            this.pnlCards.BackColor = System.Drawing.Color.FromArgb(245, 242, 238);
            this.pnlCards.Padding = new System.Windows.Forms.Padding(0, 10, 0, 10);

            SetupCard(this.pnlCard1, this.lblCard1Title, this.lblCard1Value, 0, "Doanh thu hôm nay",
                System.Drawing.Color.FromArgb(76, 175, 80));
            SetupCard(this.pnlCard2, this.lblCard2Title, this.lblCard2Value, 1, "Số đơn hôm nay",
                System.Drawing.Color.FromArgb(33, 150, 243));
            SetupCard(this.pnlCard3, this.lblCard3Title, this.lblCard3Value, 2, "Doanh thu tháng này",
                System.Drawing.Color.FromArgb(255, 152, 0));

            this.pnlCards.Controls.Add(this.pnlCard1);
            this.pnlCards.Controls.Add(this.pnlCard2);
            this.pnlCards.Controls.Add(this.pnlCard3);

            // dgvDoanhThuNgay
            this.dgvDoanhThuNgay.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvDoanhThuNgay.AllowUserToAddRows = false;
            this.dgvDoanhThuNgay.ReadOnly = true;
            this.dgvDoanhThuNgay.RowHeadersVisible = false;
            this.dgvDoanhThuNgay.BackgroundColor = System.Drawing.Color.White;
            this.dgvDoanhThuNgay.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dgvDoanhThuNgay.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.dgvDoanhThuNgay.RowTemplate.Height = 32;
            this.dgvDoanhThuNgay.AutoGenerateColumns = false;

            // dgvSanPhamBanChay
            this.dgvSanPhamBanChay.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvSanPhamBanChay.AllowUserToAddRows = false;
            this.dgvSanPhamBanChay.ReadOnly = true;
            this.dgvSanPhamBanChay.RowHeadersVisible = false;
            this.dgvSanPhamBanChay.BackgroundColor = System.Drawing.Color.White;
            this.dgvSanPhamBanChay.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dgvSanPhamBanChay.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.dgvSanPhamBanChay.RowTemplate.Height = 32;
            this.dgvSanPhamBanChay.AutoGenerateColumns = false;

            // dgvNhanVien
            this.dgvNhanVien.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvNhanVien.AllowUserToAddRows = false;
            this.dgvNhanVien.ReadOnly = true;
            this.dgvNhanVien.RowHeadersVisible = false;
            this.dgvNhanVien.BackgroundColor = System.Drawing.Color.White;
            this.dgvNhanVien.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dgvNhanVien.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.dgvNhanVien.RowTemplate.Height = 32;

            // tabBaoCao
            this.tabBaoCao.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabBaoCao.Font = new System.Drawing.Font("Segoe UI", 10F);

            this.tabDoanhThuNgay.Text = "📅 Doanh thu theo ngày";
            this.tabDoanhThuNgay.Controls.Add(this.dgvDoanhThuNgay);
            this.tabDoanhThuNgay.Padding = new System.Windows.Forms.Padding(10);

            this.tabSanPhamBanChay.Text = "🏆 Top sản phẩm bán chạy";
            this.tabSanPhamBanChay.Controls.Add(this.dgvSanPhamBanChay);
            this.tabSanPhamBanChay.Padding = new System.Windows.Forms.Padding(10);

            this.tabNhanVien.Text = "👤 Doanh thu theo nhân viên";
            this.tabNhanVien.Controls.Add(this.dgvNhanVien);
            this.tabNhanVien.Padding = new System.Windows.Forms.Padding(10);

            this.tabBaoCao.Controls.Add(this.tabDoanhThuNgay);
            this.tabBaoCao.Controls.Add(this.tabSanPhamBanChay);
            this.tabBaoCao.Controls.Add(this.tabNhanVien);

            // UCBaoCaoDoanhThu
            this.Controls.Add(this.tabBaoCao);
            this.Controls.Add(this.pnlCards);
            this.Controls.Add(this.pnlTop);
            this.Name = "UCBaoCaoDoanhThu";
            this.Size = new System.Drawing.Size(1000, 700);
            this.Load += new System.EventHandler(this.UCBaoCaoDoanhThu_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDoanhThuNgay)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSanPhamBanChay)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvNhanVien)).EndInit();
            this.tabBaoCao.ResumeLayout(false);
            this.tabDoanhThuNgay.ResumeLayout(false);
            this.tabSanPhamBanChay.ResumeLayout(false);
            this.tabNhanVien.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private void SetupCard(System.Windows.Forms.Panel pnl, System.Windows.Forms.Label lblTitle,
            System.Windows.Forms.Label lblValue, int index, string titleText, System.Drawing.Color accentColor)
        {
            pnl.BackColor = System.Drawing.Color.White;
            pnl.Location = new System.Drawing.Point(15 + index * 320, 5);
            pnl.Size = new System.Drawing.Size(300, 95);
            pnl.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;

            var accentBar = new System.Windows.Forms.Panel
            {
                BackColor = accentColor,
                Location = new System.Drawing.Point(0, 0),
                Size = new System.Drawing.Size(6, 95)
            };

            lblTitle.Font = new System.Drawing.Font("Segoe UI", 10F);
            lblTitle.ForeColor = System.Drawing.Color.Gray;
            lblTitle.Location = new System.Drawing.Point(20, 15);
            lblTitle.Size = new System.Drawing.Size(260, 23);
            lblTitle.Text = titleText;

            lblValue.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            lblValue.ForeColor = System.Drawing.ColorTranslator.FromHtml("#3E2723");
            lblValue.Location = new System.Drawing.Point(20, 42);
            lblValue.Size = new System.Drawing.Size(260, 40);
            lblValue.Text = "0";

            pnl.Controls.Add(accentBar);
            pnl.Controls.Add(lblTitle);
            pnl.Controls.Add(lblValue);
        }
    }
}
