namespace CafeManagement.Forms
{
    partial class FrmOrder
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTenBan;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Panel pnlMenuArea;
        private System.Windows.Forms.Panel pnlMenuFilter;
        private System.Windows.Forms.ComboBox cboLoaiMon;
        private System.Windows.Forms.TextBox txtTimKiem;
        private System.Windows.Forms.FlowLayoutPanel flpMenu;
        private System.Windows.Forms.Panel pnlOrderArea;
        private System.Windows.Forms.Label lblDanhSachMon;
        private System.Windows.Forms.DataGridView dgvChiTiet;
        private System.Windows.Forms.Panel pnlBottom;
        private System.Windows.Forms.Label lblTongTienText;
        private System.Windows.Forms.Label lblTongTien;
        private System.Windows.Forms.Button btnThanhToan;
        private System.Windows.Forms.Button btnInTamTinh;
        private System.Windows.Forms.Button btnHuyBan;

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            pnlHeader = new Panel();
            lblTenBan = new Label();
            btnClose = new Button();
            pnlMenuArea = new Panel();
            flpMenu = new FlowLayoutPanel();
            pnlMenuFilter = new Panel();
            cboLoaiMon = new ComboBox();
            txtTimKiem = new TextBox();
            pnlOrderArea = new Panel();
            dgvChiTiet = new DataGridView();
            pnlBottom = new Panel();
            lblTongTienText = new Label();
            lblTongTien = new Label();
            btnInTamTinh = new Button();
            btnHuyBan = new Button();
            btnThanhToan = new Button();
            lblDanhSachMon = new Label();
            pnlHeader.SuspendLayout();
            pnlMenuArea.SuspendLayout();
            pnlMenuFilter.SuspendLayout();
            pnlOrderArea.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvChiTiet).BeginInit();
            pnlBottom.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(111, 78, 55);
            pnlHeader.Controls.Add(lblTenBan);
            pnlHeader.Controls.Add(btnClose);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Margin = new Padding(4);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1500, 69);
            pnlHeader.TabIndex = 2;
            // 
            // lblTenBan
            // 
            lblTenBan.Dock = DockStyle.Fill;
            lblTenBan.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTenBan.ForeColor = Color.White;
            lblTenBan.Location = new Point(0, 0);
            lblTenBan.Margin = new Padding(4, 0, 4, 0);
            lblTenBan.Name = "lblTenBan";
            lblTenBan.Padding = new Padding(19, 0, 75, 0);
            lblTenBan.Size = new Size(1431, 69);
            lblTenBan.TabIndex = 0;
            lblTenBan.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnClose
            // 
            btnClose.BackColor = Color.Transparent;
            btnClose.Cursor = Cursors.Hand;
            btnClose.Dock = DockStyle.Right;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.FlatAppearance.MouseOverBackColor = Color.FromArgb(180, 50, 20);
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            btnClose.ForeColor = Color.White;
            btnClose.Location = new Point(1431, 0);
            btnClose.Margin = new Padding(4);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(69, 69);
            btnClose.TabIndex = 1;
            btnClose.Text = "✕";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;
            // 
            // pnlMenuArea
            // 
            pnlMenuArea.BackColor = Color.White;
            pnlMenuArea.Controls.Add(flpMenu);
            pnlMenuArea.Controls.Add(pnlMenuFilter);
            pnlMenuArea.Dock = DockStyle.Left;
            pnlMenuArea.Location = new Point(0, 69);
            pnlMenuArea.Margin = new Padding(4);
            pnlMenuArea.Name = "pnlMenuArea";
            pnlMenuArea.Padding = new Padding(15, 12, 15, 12);
            pnlMenuArea.Size = new Size(525, 781);
            pnlMenuArea.TabIndex = 1;
            // 
            // flpMenu
            // 
            flpMenu.AutoScroll = true;
            flpMenu.BackColor = Color.White;
            flpMenu.Dock = DockStyle.Fill;
            flpMenu.Location = new Point(15, 68);
            flpMenu.Margin = new Padding(4);
            flpMenu.Name = "flpMenu";
            flpMenu.Padding = new Padding(0, 6, 0, 0);
            flpMenu.Size = new Size(695, 701);
            flpMenu.TabIndex = 0;
            // 
            // pnlMenuFilter
            // 
            pnlMenuFilter.BackColor = Color.White;
            pnlMenuFilter.Controls.Add(cboLoaiMon);
            pnlMenuFilter.Controls.Add(txtTimKiem);
            pnlMenuFilter.Dock = DockStyle.Top;
            pnlMenuFilter.Location = new Point(15, 12);
            pnlMenuFilter.Margin = new Padding(4);
            pnlMenuFilter.Name = "pnlMenuFilter";
            pnlMenuFilter.Size = new Size(695, 56);
            pnlMenuFilter.TabIndex = 1;
            // 
            // cboLoaiMon
            // 
            cboLoaiMon.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLoaiMon.Font = new Font("Segoe UI", 10F);
            cboLoaiMon.Location = new Point(0, 9);
            cboLoaiMon.Margin = new Padding(4);
            cboLoaiMon.Name = "cboLoaiMon";
            cboLoaiMon.Size = new Size(212, 31);
            cboLoaiMon.TabIndex = 0;
            cboLoaiMon.SelectedIndexChanged += cboLoaiMon_SelectedIndexChanged;
            // 
            // txtTimKiem
            // 
            txtTimKiem.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtTimKiem.Font = new Font("Segoe UI", 10F);
            txtTimKiem.Location = new Point(225, 9);
            txtTimKiem.Margin = new Padding(4);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.PlaceholderText = "🔍 Tìm kiếm món...";
            txtTimKiem.Size = new Size(466, 30);
            txtTimKiem.TabIndex = 1;
            txtTimKiem.TextChanged += txtTimKiem_TextChanged;
            // 
            // pnlOrderArea
            // 
            pnlOrderArea.BackColor = Color.FromArgb(250, 248, 245);
            pnlOrderArea.Controls.Add(dgvChiTiet);
            pnlOrderArea.Controls.Add(pnlBottom);
            pnlOrderArea.Controls.Add(lblDanhSachMon);
            pnlOrderArea.Dock = DockStyle.Fill;
            pnlOrderArea.Location = new Point(725, 69);
            pnlOrderArea.Margin = new Padding(4);
            pnlOrderArea.Name = "pnlOrderArea";
            pnlOrderArea.Size = new Size(775, 781);
            pnlOrderArea.TabIndex = 0;
            // 
            // dgvChiTiet
            // 
            dgvChiTiet.AllowUserToAddRows = false;
            dgvChiTiet.AllowUserToDeleteRows = false;
            dgvChiTiet.BackgroundColor = Color.White;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.Control;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvChiTiet.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvChiTiet.ColumnHeadersHeight = 29;
            dgvChiTiet.Dock = DockStyle.Fill;
            dgvChiTiet.Font = new Font("Segoe UI", 10F);
            dgvChiTiet.Location = new Point(0, 48);
            dgvChiTiet.Margin = new Padding(0);
            dgvChiTiet.Name = "dgvChiTiet";
            dgvChiTiet.RowHeadersVisible = false;
            dgvChiTiet.RowHeadersWidth = 51;
            dgvChiTiet.RowTemplate.Height = 36;
            dgvChiTiet.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvChiTiet.Size = new Size(775, 595);
            dgvChiTiet.TabIndex = 0;
            dgvChiTiet.CellClick += dgvChiTiet_CellClick;
            dgvChiTiet.CellEndEdit += dgvChiTiet_CellEndEdit;
            // 
            // pnlBottom
            // 
            pnlBottom.BackColor = Color.White;
            pnlBottom.Controls.Add(lblTongTienText);
            pnlBottom.Controls.Add(lblTongTien);
            pnlBottom.Controls.Add(btnInTamTinh);
            pnlBottom.Controls.Add(btnHuyBan);
            pnlBottom.Controls.Add(btnThanhToan);
            pnlBottom.Dock = DockStyle.Bottom;
            pnlBottom.Location = new Point(0, 643);
            pnlBottom.Margin = new Padding(4);
            pnlBottom.Name = "pnlBottom";
            pnlBottom.Padding = new Padding(12, 10, 12, 10);
            pnlBottom.Size = new Size(775, 138);
            pnlBottom.TabIndex = 1;
            // 
            // lblTongTienText
            // 
            lblTongTienText.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblTongTienText.ForeColor = Color.FromArgb(62, 39, 35);
            lblTongTienText.Location = new Point(12, 10);
            lblTongTienText.Margin = new Padding(4, 0, 4, 0);
            lblTongTienText.Name = "lblTongTienText";
            lblTongTienText.Size = new Size(175, 40);
            lblTongTienText.TabIndex = 0;
            lblTongTienText.Text = "TỔNG TIỀN:";
            // 
            // lblTongTien
            // 
            lblTongTien.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTongTien.ForeColor = Color.FromArgb(211, 47, 47);
            lblTongTien.Location = new Point(194, 6);
            lblTongTien.Margin = new Padding(4, 0, 4, 0);
            lblTongTien.Name = "lblTongTien";
            lblTongTien.Size = new Size(350, 48);
            lblTongTien.TabIndex = 1;
            lblTongTien.Text = "0 đ";
            // 
            // btnInTamTinh
            // 
            btnInTamTinh.BackColor = Color.FromArgb(238, 238, 238);
            btnInTamTinh.Cursor = Cursors.Hand;
            btnInTamTinh.FlatAppearance.BorderColor = Color.Silver;
            btnInTamTinh.FlatStyle = FlatStyle.Flat;
            btnInTamTinh.Font = new Font("Segoe UI", 10.5F);
            btnInTamTinh.Location = new Point(12, 65);
            btnInTamTinh.Margin = new Padding(4);
            btnInTamTinh.Name = "btnInTamTinh";
            btnInTamTinh.Size = new Size(194, 52);
            btnInTamTinh.TabIndex = 2;
            btnInTamTinh.Text = "🖨️ In tạm tính";
            btnInTamTinh.UseVisualStyleBackColor = false;
            btnInTamTinh.Click += btnInTamTinh_Click;
            // 
            // btnHuyBan
            // 
            btnHuyBan.BackColor = Color.FromArgb(255, 205, 210);
            btnHuyBan.Cursor = Cursors.Hand;
            btnHuyBan.FlatAppearance.BorderColor = Color.FromArgb(239, 154, 154);
            btnHuyBan.FlatStyle = FlatStyle.Flat;
            btnHuyBan.Font = new Font("Segoe UI", 10.5F);
            btnHuyBan.Location = new Point(219, 65);
            btnHuyBan.Margin = new Padding(4);
            btnHuyBan.Name = "btnHuyBan";
            btnHuyBan.Size = new Size(181, 52);
            btnHuyBan.TabIndex = 3;
            btnHuyBan.Text = "✖ Hủy bàn";
            btnHuyBan.UseVisualStyleBackColor = false;
            btnHuyBan.Click += btnHuyBan_Click;
            // 
            // btnThanhToan
            // 
            btnThanhToan.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnThanhToan.BackColor = Color.FromArgb(56, 142, 60);
            btnThanhToan.Cursor = Cursors.Hand;
            btnThanhToan.FlatAppearance.BorderSize = 0;
            btnThanhToan.FlatAppearance.MouseOverBackColor = Color.FromArgb(27, 94, 32);
            btnThanhToan.FlatStyle = FlatStyle.Flat;
            btnThanhToan.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            btnThanhToan.ForeColor = Color.White;
            btnThanhToan.Location = new Point(418, 60);
            btnThanhToan.Margin = new Padding(4);
            btnThanhToan.Name = "btnThanhToan";
            btnThanhToan.Size = new Size(288, 58);
            btnThanhToan.TabIndex = 4;
            btnThanhToan.Text = "💰  THANH TOÁN";
            btnThanhToan.UseVisualStyleBackColor = false;
            btnThanhToan.Click += btnThanhToan_Click;
            // 
            // lblDanhSachMon
            // 
            lblDanhSachMon.BackColor = Color.FromArgb(250, 248, 245);
            lblDanhSachMon.Dock = DockStyle.Top;
            lblDanhSachMon.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblDanhSachMon.ForeColor = Color.FromArgb(62, 39, 35);
            lblDanhSachMon.Location = new Point(0, 0);
            lblDanhSachMon.Margin = new Padding(4, 0, 4, 0);
            lblDanhSachMon.Name = "lblDanhSachMon";
            lblDanhSachMon.Padding = new Padding(12, 0, 0, 0);
            lblDanhSachMon.Size = new Size(775, 48);
            lblDanhSachMon.TabIndex = 2;
            lblDanhSachMon.Text = "\U0001f9fe ĐƠN GỌI MÓN";
            lblDanhSachMon.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // FrmOrder
            // 
            AutoScaleDimensions = new SizeF(120F, 120F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(1500, 850);
            Controls.Add(pnlOrderArea);
            Controls.Add(pnlMenuArea);
            Controls.Add(pnlHeader);
            FormBorderStyle = FormBorderStyle.None;
            KeyPreview = true;
            Margin = new Padding(4);
            MinimumSize = new Size(1475, 650);
            Name = "FrmOrder";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Gọi món";
            pnlHeader.ResumeLayout(false);
            pnlMenuArea.ResumeLayout(false);
            pnlMenuFilter.ResumeLayout(false);
            pnlMenuFilter.PerformLayout();
            pnlOrderArea.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvChiTiet).EndInit();
            pnlBottom.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}
