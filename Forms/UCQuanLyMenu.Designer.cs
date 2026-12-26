namespace CafeManagement.Forms
{
    partial class UCQuanLyMenu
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
        private System.Windows.Forms.TextBox txtTimKiem;
        private System.Windows.Forms.ComboBox cboLoaiFilter;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.DataGridView dgvSanPham;
        private System.Windows.Forms.Panel pnlForm;
        private System.Windows.Forms.Label lblTenSP;
        private System.Windows.Forms.TextBox txtTenSP;
        private System.Windows.Forms.Label lblLoai;
        private System.Windows.Forms.ComboBox cboLoaiSP;
        private System.Windows.Forms.Label lblDonGia;
        private System.Windows.Forms.NumericUpDown numDonGia;
        private System.Windows.Forms.Label lblDvt;
        private System.Windows.Forms.TextBox txtDvt;
        private System.Windows.Forms.Label lblMoTa;
        private System.Windows.Forms.TextBox txtMoTa;
        private System.Windows.Forms.CheckBox chkTrangThai;
        private System.Windows.Forms.Button btnLuu;
        private System.Windows.Forms.Button btnHuyForm;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Label lblFormTitle;

        private void InitializeComponent()
        {
            this.pnlTop = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.txtTimKiem = new System.Windows.Forms.TextBox();
            this.cboLoaiFilter = new System.Windows.Forms.ComboBox();
            this.btnThem = new System.Windows.Forms.Button();
            this.dgvSanPham = new System.Windows.Forms.DataGridView();
            this.pnlForm = new System.Windows.Forms.Panel();
            this.lblFormTitle = new System.Windows.Forms.Label();
            this.lblTenSP = new System.Windows.Forms.Label();
            this.txtTenSP = new System.Windows.Forms.TextBox();
            this.lblLoai = new System.Windows.Forms.Label();
            this.cboLoaiSP = new System.Windows.Forms.ComboBox();
            this.lblDonGia = new System.Windows.Forms.Label();
            this.numDonGia = new System.Windows.Forms.NumericUpDown();
            this.lblDvt = new System.Windows.Forms.Label();
            this.txtDvt = new System.Windows.Forms.TextBox();
            this.lblMoTa = new System.Windows.Forms.Label();
            this.txtMoTa = new System.Windows.Forms.TextBox();
            this.chkTrangThai = new System.Windows.Forms.CheckBox();
            this.btnLuu = new System.Windows.Forms.Button();
            this.btnHuyForm = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSanPham)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numDonGia)).BeginInit();
            this.SuspendLayout();

            // pnlTop
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Height = 65;
            this.pnlTop.BackColor = System.Drawing.Color.White;

            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.ColorTranslator.FromHtml("#3E2723");
            this.lblTitle.Location = new System.Drawing.Point(15, 18);
            this.lblTitle.Size = new System.Drawing.Size(280, 30);
            this.lblTitle.Text = "📋 QUẢN LÝ MENU";

            this.txtTimKiem.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtTimKiem.Location = new System.Drawing.Point(330, 18);
            this.txtTimKiem.Size = new System.Drawing.Size(220, 28);
            this.txtTimKiem.PlaceholderText = "🔍 Tìm tên sản phẩm...";
            this.txtTimKiem.TextChanged += new System.EventHandler(this.txtTimKiem_TextChanged);

            this.cboLoaiFilter.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboLoaiFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLoaiFilter.Location = new System.Drawing.Point(560, 18);
            this.cboLoaiFilter.Size = new System.Drawing.Size(160, 28);
            this.cboLoaiFilter.SelectedIndexChanged += new System.EventHandler(this.cboLoaiFilter_SelectedIndexChanged);

            this.btnThem.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnThem.BackColor = System.Drawing.Color.FromArgb(76, 175, 80);
            this.btnThem.ForeColor = System.Drawing.Color.White;
            this.btnThem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThem.FlatAppearance.BorderSize = 0;
            this.btnThem.Location = new System.Drawing.Point(740, 16);
            this.btnThem.Size = new System.Drawing.Size(140, 32);
            this.btnThem.Text = "➕ Thêm sản phẩm";
            this.btnThem.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);

            this.pnlTop.Controls.Add(this.lblTitle);
            this.pnlTop.Controls.Add(this.txtTimKiem);
            this.pnlTop.Controls.Add(this.cboLoaiFilter);
            this.pnlTop.Controls.Add(this.btnThem);

            // dgvSanPham
            this.dgvSanPham.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvSanPham.AllowUserToAddRows = false;
            this.dgvSanPham.ReadOnly = true;
            this.dgvSanPham.RowHeadersVisible = false;
            this.dgvSanPham.BackgroundColor = System.Drawing.Color.White;
            this.dgvSanPham.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSanPham.MultiSelect = false;
            this.dgvSanPham.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dgvSanPham.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.dgvSanPham.RowTemplate.Height = 34;
            this.dgvSanPham.AutoGenerateColumns = false;
            this.dgvSanPham.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvSanPham_CellDoubleClick);

            // pnlForm (form thêm/sửa sản phẩm - hiện bên phải)
            this.pnlForm.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlForm.Width = 360;
            this.pnlForm.BackColor = System.Drawing.Color.White;
            this.pnlForm.Visible = false;
            this.pnlForm.Padding = new System.Windows.Forms.Padding(20);

            this.lblFormTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblFormTitle.ForeColor = System.Drawing.ColorTranslator.FromHtml("#3E2723");
            this.lblFormTitle.Location = new System.Drawing.Point(20, 20);
            this.lblFormTitle.Size = new System.Drawing.Size(300, 30);
            this.lblFormTitle.Text = "Thêm sản phẩm mới";

            this.lblTenSP.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTenSP.Location = new System.Drawing.Point(20, 65);
            this.lblTenSP.Size = new System.Drawing.Size(150, 23);
            this.lblTenSP.Text = "Tên sản phẩm";

            this.txtTenSP.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtTenSP.Location = new System.Drawing.Point(20, 90);
            this.txtTenSP.Size = new System.Drawing.Size(310, 30);

            this.lblLoai.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblLoai.Location = new System.Drawing.Point(20, 130);
            this.lblLoai.Size = new System.Drawing.Size(150, 23);
            this.lblLoai.Text = "Loại sản phẩm";

            this.cboLoaiSP.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.cboLoaiSP.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLoaiSP.Location = new System.Drawing.Point(20, 155);
            this.cboLoaiSP.Size = new System.Drawing.Size(310, 30);

            this.lblDonGia.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblDonGia.Location = new System.Drawing.Point(20, 195);
            this.lblDonGia.Size = new System.Drawing.Size(150, 23);
            this.lblDonGia.Text = "Đơn giá (VNĐ)";

            this.numDonGia.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.numDonGia.Location = new System.Drawing.Point(20, 220);
            this.numDonGia.Size = new System.Drawing.Size(150, 30);
            this.numDonGia.Maximum = 10000000;
            this.numDonGia.Increment = 1000;
            this.numDonGia.ThousandsSeparator = true;

            this.lblDvt.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblDvt.Location = new System.Drawing.Point(185, 195);
            this.lblDvt.Size = new System.Drawing.Size(145, 23);
            this.lblDvt.Text = "Đơn vị tính";

            this.txtDvt.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtDvt.Location = new System.Drawing.Point(185, 220);
            this.txtDvt.Size = new System.Drawing.Size(145, 30);
            this.txtDvt.Text = "Ly";

            this.lblMoTa.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblMoTa.Location = new System.Drawing.Point(20, 260);
            this.lblMoTa.Size = new System.Drawing.Size(150, 23);
            this.lblMoTa.Text = "Mô tả (tùy chọn)";

            this.txtMoTa.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtMoTa.Location = new System.Drawing.Point(20, 285);
            this.txtMoTa.Size = new System.Drawing.Size(310, 70);
            this.txtMoTa.Multiline = true;

            this.chkTrangThai.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.chkTrangThai.Location = new System.Drawing.Point(20, 370);
            this.chkTrangThai.Size = new System.Drawing.Size(200, 25);
            this.chkTrangThai.Text = "Đang bán (hiển thị trên Menu)";
            this.chkTrangThai.Checked = true;

            this.btnLuu.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnLuu.BackColor = System.Drawing.Color.FromArgb(33, 150, 243);
            this.btnLuu.ForeColor = System.Drawing.Color.White;
            this.btnLuu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLuu.FlatAppearance.BorderSize = 0;
            this.btnLuu.Location = new System.Drawing.Point(20, 415);
            this.btnLuu.Size = new System.Drawing.Size(150, 40);
            this.btnLuu.Text = "💾 Lưu";
            this.btnLuu.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);

            this.btnHuyForm.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.btnHuyForm.BackColor = System.Drawing.Color.FromArgb(230, 230, 230);
            this.btnHuyForm.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHuyForm.Location = new System.Drawing.Point(180, 415);
            this.btnHuyForm.Size = new System.Drawing.Size(150, 40);
            this.btnHuyForm.Text = "Hủy";
            this.btnHuyForm.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHuyForm.Click += new System.EventHandler(this.btnHuyForm_Click);

            this.btnXoa.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.btnXoa.BackColor = System.Drawing.Color.FromArgb(255, 205, 210);
            this.btnXoa.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXoa.Location = new System.Drawing.Point(20, 465);
            this.btnXoa.Size = new System.Drawing.Size(310, 38);
            this.btnXoa.Text = "🗑️ Xóa sản phẩm này";
            this.btnXoa.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnXoa.Visible = false;
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);

            this.pnlForm.Controls.Add(this.lblFormTitle);
            this.pnlForm.Controls.Add(this.lblTenSP);
            this.pnlForm.Controls.Add(this.txtTenSP);
            this.pnlForm.Controls.Add(this.lblLoai);
            this.pnlForm.Controls.Add(this.cboLoaiSP);
            this.pnlForm.Controls.Add(this.lblDonGia);
            this.pnlForm.Controls.Add(this.numDonGia);
            this.pnlForm.Controls.Add(this.lblDvt);
            this.pnlForm.Controls.Add(this.txtDvt);
            this.pnlForm.Controls.Add(this.lblMoTa);
            this.pnlForm.Controls.Add(this.txtMoTa);
            this.pnlForm.Controls.Add(this.chkTrangThai);
            this.pnlForm.Controls.Add(this.btnLuu);
            this.pnlForm.Controls.Add(this.btnHuyForm);
            this.pnlForm.Controls.Add(this.btnXoa);

            // UCQuanLyMenu
            this.Controls.Add(this.dgvSanPham);
            this.Controls.Add(this.pnlForm);
            this.Controls.Add(this.pnlTop);
            this.Name = "UCQuanLyMenu";
            this.Size = new System.Drawing.Size(1000, 700);
            this.Load += new System.EventHandler(this.UCQuanLyMenu_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSanPham)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numDonGia)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
