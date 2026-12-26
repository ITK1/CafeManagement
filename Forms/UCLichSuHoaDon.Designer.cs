namespace CafeManagement.Forms
{
    partial class UCLichSuHoaDon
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
        private System.Windows.Forms.Button btnTimKiem;
        private System.Windows.Forms.DataGridView dgvHoaDon;
        private System.Windows.Forms.Panel pnlBottom;
        private System.Windows.Forms.Label lblTongSoHD;
        private System.Windows.Forms.Label lblTongDoanhThu;
        private System.Windows.Forms.Button btnXemChiTiet;
        private System.Windows.Forms.Button btnInLai;

        private void InitializeComponent()
        {
            this.pnlTop = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblTuNgay = new System.Windows.Forms.Label();
            this.dtpTuNgay = new System.Windows.Forms.DateTimePicker();
            this.lblDenNgay = new System.Windows.Forms.Label();
            this.dtpDenNgay = new System.Windows.Forms.DateTimePicker();
            this.btnTimKiem = new System.Windows.Forms.Button();
            this.dgvHoaDon = new System.Windows.Forms.DataGridView();
            this.pnlBottom = new System.Windows.Forms.Panel();
            this.lblTongSoHD = new System.Windows.Forms.Label();
            this.lblTongDoanhThu = new System.Windows.Forms.Label();
            this.btnXemChiTiet = new System.Windows.Forms.Button();
            this.btnInLai = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHoaDon)).BeginInit();
            this.SuspendLayout();

            // pnlTop
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Height = 70;
            this.pnlTop.BackColor = System.Drawing.Color.White;

            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.ColorTranslator.FromHtml("#3E2723");
            this.lblTitle.Location = new System.Drawing.Point(15, 22);
            this.lblTitle.Size = new System.Drawing.Size(260, 30);
            this.lblTitle.Text = "🧾 LỊCH SỬ HÓA ĐƠN";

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

            this.btnTimKiem.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnTimKiem.BackColor = System.Drawing.ColorTranslator.FromHtml("#6F4E37");
            this.btnTimKiem.ForeColor = System.Drawing.Color.White;
            this.btnTimKiem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTimKiem.FlatAppearance.BorderSize = 0;
            this.btnTimKiem.Location = new System.Drawing.Point(700, 21);
            this.btnTimKiem.Size = new System.Drawing.Size(110, 32);
            this.btnTimKiem.Text = "🔍 Tìm kiếm";
            this.btnTimKiem.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTimKiem.Click += new System.EventHandler(this.btnTimKiem_Click);

            this.pnlTop.Controls.Add(this.lblTitle);
            this.pnlTop.Controls.Add(this.lblTuNgay);
            this.pnlTop.Controls.Add(this.dtpTuNgay);
            this.pnlTop.Controls.Add(this.lblDenNgay);
            this.pnlTop.Controls.Add(this.dtpDenNgay);
            this.pnlTop.Controls.Add(this.btnTimKiem);

            // dgvHoaDon
            this.dgvHoaDon.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvHoaDon.AllowUserToAddRows = false;
            this.dgvHoaDon.ReadOnly = true;
            this.dgvHoaDon.RowHeadersVisible = false;
            this.dgvHoaDon.BackgroundColor = System.Drawing.Color.White;
            this.dgvHoaDon.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvHoaDon.MultiSelect = false;
            this.dgvHoaDon.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dgvHoaDon.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.dgvHoaDon.RowTemplate.Height = 34;
            this.dgvHoaDon.AutoGenerateColumns = false;
            this.dgvHoaDon.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvHoaDon_CellDoubleClick);

            // pnlBottom
            this.pnlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBottom.Height = 55;
            this.pnlBottom.BackColor = System.Drawing.Color.White;

            this.lblTongSoHD.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblTongSoHD.Location = new System.Drawing.Point(15, 16);
            this.lblTongSoHD.Size = new System.Drawing.Size(200, 25);
            this.lblTongSoHD.Text = "Tổng số hóa đơn: 0";

            this.lblTongDoanhThu.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblTongDoanhThu.ForeColor = System.Drawing.Color.FromArgb(211, 47, 47);
            this.lblTongDoanhThu.Location = new System.Drawing.Point(230, 14);
            this.lblTongDoanhThu.Size = new System.Drawing.Size(300, 28);
            this.lblTongDoanhThu.Text = "Tổng doanh thu: 0 đ";

            this.btnXemChiTiet.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnXemChiTiet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXemChiTiet.BackColor = System.Drawing.Color.FromArgb(230, 230, 230);
            this.btnXemChiTiet.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnXemChiTiet.Location = new System.Drawing.Point(800, 10);
            this.btnXemChiTiet.Size = new System.Drawing.Size(130, 35);
            this.btnXemChiTiet.Text = "📄 Xem chi tiết";
            this.btnXemChiTiet.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnXemChiTiet.Click += new System.EventHandler(this.btnXemChiTiet_Click);

            this.pnlBottom.Controls.Add(this.lblTongSoHD);
            this.pnlBottom.Controls.Add(this.lblTongDoanhThu);
            this.pnlBottom.Controls.Add(this.btnXemChiTiet);

            // UCLichSuHoaDon
            this.Controls.Add(this.dgvHoaDon);
            this.Controls.Add(this.pnlBottom);
            this.Controls.Add(this.pnlTop);
            this.Name = "UCLichSuHoaDon";
            this.Size = new System.Drawing.Size(1000, 700);
            this.Load += new System.EventHandler(this.UCLichSuHoaDon_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvHoaDon)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
