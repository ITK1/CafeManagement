namespace CafeManagement.Forms
{
    partial class UCQuanLyNhanVien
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
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.DataGridView dgvNhanVien;
        private System.Windows.Forms.Panel pnlForm;
        private System.Windows.Forms.Label lblFormTitle;
        private System.Windows.Forms.Label lblHoTen;
        private System.Windows.Forms.TextBox txtHoTen;
        private System.Windows.Forms.Label lblTenDangNhap;
        private System.Windows.Forms.TextBox txtTenDangNhap;
        private System.Windows.Forms.Label lblMatKhau;
        private System.Windows.Forms.TextBox txtMatKhau;
        private System.Windows.Forms.Label lblGhiChuMK;
        private System.Windows.Forms.Label lblChucVu;
        private System.Windows.Forms.ComboBox cboChucVu;
        private System.Windows.Forms.Label lblSdt;
        private System.Windows.Forms.TextBox txtSdt;
        private System.Windows.Forms.Label lblLuong;
        private System.Windows.Forms.NumericUpDown numLuong;
        private System.Windows.Forms.CheckBox chkTrangThai;
        private System.Windows.Forms.Button btnLuu;
        private System.Windows.Forms.Button btnHuyForm;

        private void InitializeComponent()
        {
            this.pnlTop = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.btnThem = new System.Windows.Forms.Button();
            this.dgvNhanVien = new System.Windows.Forms.DataGridView();
            this.pnlForm = new System.Windows.Forms.Panel();
            this.lblFormTitle = new System.Windows.Forms.Label();
            this.lblHoTen = new System.Windows.Forms.Label();
            this.txtHoTen = new System.Windows.Forms.TextBox();
            this.lblTenDangNhap = new System.Windows.Forms.Label();
            this.txtTenDangNhap = new System.Windows.Forms.TextBox();
            this.lblMatKhau = new System.Windows.Forms.Label();
            this.txtMatKhau = new System.Windows.Forms.TextBox();
            this.lblGhiChuMK = new System.Windows.Forms.Label();
            this.lblChucVu = new System.Windows.Forms.Label();
            this.cboChucVu = new System.Windows.Forms.ComboBox();
            this.lblSdt = new System.Windows.Forms.Label();
            this.txtSdt = new System.Windows.Forms.TextBox();
            this.lblLuong = new System.Windows.Forms.Label();
            this.numLuong = new System.Windows.Forms.NumericUpDown();
            this.chkTrangThai = new System.Windows.Forms.CheckBox();
            this.btnLuu = new System.Windows.Forms.Button();
            this.btnHuyForm = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvNhanVien)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numLuong)).BeginInit();
            this.SuspendLayout();

            // pnlTop
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Height = 65;
            this.pnlTop.BackColor = System.Drawing.Color.White;

            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.ColorTranslator.FromHtml("#3E2723");
            this.lblTitle.Location = new System.Drawing.Point(15, 18);
            this.lblTitle.Size = new System.Drawing.Size(280, 30);
            this.lblTitle.Text = "👤 QUẢN LÝ NHÂN VIÊN";

            this.btnThem.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnThem.BackColor = System.Drawing.Color.FromArgb(76, 175, 80);
            this.btnThem.ForeColor = System.Drawing.Color.White;
            this.btnThem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThem.FlatAppearance.BorderSize = 0;
            this.btnThem.Location = new System.Drawing.Point(800, 16);
            this.btnThem.Size = new System.Drawing.Size(150, 32);
            this.btnThem.Text = "➕ Thêm nhân viên";
            this.btnThem.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);

            this.pnlTop.Controls.Add(this.lblTitle);
            this.pnlTop.Controls.Add(this.btnThem);

            // dgvNhanVien
            this.dgvNhanVien.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvNhanVien.AllowUserToAddRows = false;
            this.dgvNhanVien.ReadOnly = true;
            this.dgvNhanVien.RowHeadersVisible = false;
            this.dgvNhanVien.BackgroundColor = System.Drawing.Color.White;
            this.dgvNhanVien.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvNhanVien.MultiSelect = false;
            this.dgvNhanVien.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dgvNhanVien.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.dgvNhanVien.RowTemplate.Height = 34;
            this.dgvNhanVien.AutoGenerateColumns = false;
            this.dgvNhanVien.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvNhanVien_CellDoubleClick);

            // pnlForm
            this.pnlForm.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlForm.Width = 380;
            this.pnlForm.BackColor = System.Drawing.Color.White;
            this.pnlForm.Visible = false;
            this.pnlForm.AutoScroll = true;

            this.lblFormTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblFormTitle.ForeColor = System.Drawing.ColorTranslator.FromHtml("#3E2723");
            this.lblFormTitle.Location = new System.Drawing.Point(20, 20);
            this.lblFormTitle.Size = new System.Drawing.Size(300, 30);
            this.lblFormTitle.Text = "Thêm nhân viên mới";

            this.lblHoTen.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblHoTen.Location = new System.Drawing.Point(20, 65);
            this.lblHoTen.Size = new System.Drawing.Size(150, 23);
            this.lblHoTen.Text = "Họ và tên";

            this.txtHoTen.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtHoTen.Location = new System.Drawing.Point(20, 90);
            this.txtHoTen.Size = new System.Drawing.Size(330, 30);

            this.lblTenDangNhap.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTenDangNhap.Location = new System.Drawing.Point(20, 130);
            this.lblTenDangNhap.Size = new System.Drawing.Size(150, 23);
            this.lblTenDangNhap.Text = "Tên đăng nhập";

            this.txtTenDangNhap.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtTenDangNhap.Location = new System.Drawing.Point(20, 155);
            this.txtTenDangNhap.Size = new System.Drawing.Size(330, 30);

            this.lblMatKhau.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblMatKhau.Location = new System.Drawing.Point(20, 195);
            this.lblMatKhau.Size = new System.Drawing.Size(330, 23);
            this.lblMatKhau.Text = "Mật khẩu (để trống nếu không đổi)";

            this.txtMatKhau.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtMatKhau.Location = new System.Drawing.Point(20, 220);
            this.txtMatKhau.Size = new System.Drawing.Size(330, 30);
            this.txtMatKhau.UseSystemPasswordChar = true;

            this.lblGhiChuMK.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblGhiChuMK.ForeColor = System.Drawing.Color.Gray;
            this.lblGhiChuMK.Location = new System.Drawing.Point(20, 252);
            this.lblGhiChuMK.Size = new System.Drawing.Size(330, 18);
            this.lblGhiChuMK.Text = "* Bắt buộc nhập khi thêm mới";

            this.lblChucVu.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblChucVu.Location = new System.Drawing.Point(20, 278);
            this.lblChucVu.Size = new System.Drawing.Size(150, 23);
            this.lblChucVu.Text = "Chức vụ";

            this.cboChucVu.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.cboChucVu.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboChucVu.Location = new System.Drawing.Point(20, 303);
            this.cboChucVu.Size = new System.Drawing.Size(330, 30);

            this.lblSdt.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblSdt.Location = new System.Drawing.Point(20, 343);
            this.lblSdt.Size = new System.Drawing.Size(150, 23);
            this.lblSdt.Text = "Số điện thoại";

            this.txtSdt.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtSdt.Location = new System.Drawing.Point(20, 368);
            this.txtSdt.Size = new System.Drawing.Size(330, 30);

            this.lblLuong.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblLuong.Location = new System.Drawing.Point(20, 408);
            this.lblLuong.Size = new System.Drawing.Size(150, 23);
            this.lblLuong.Text = "Lương (VNĐ)";

            this.numLuong.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.numLuong.Location = new System.Drawing.Point(20, 433);
            this.numLuong.Size = new System.Drawing.Size(330, 30);
            this.numLuong.Maximum = 1000000000;
            this.numLuong.Increment = 500000;
            this.numLuong.ThousandsSeparator = true;

            this.chkTrangThai.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.chkTrangThai.Location = new System.Drawing.Point(20, 475);
            this.chkTrangThai.Size = new System.Drawing.Size(200, 25);
            this.chkTrangThai.Text = "Đang làm việc";
            this.chkTrangThai.Checked = true;

            this.btnLuu.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnLuu.BackColor = System.Drawing.Color.FromArgb(33, 150, 243);
            this.btnLuu.ForeColor = System.Drawing.Color.White;
            this.btnLuu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLuu.FlatAppearance.BorderSize = 0;
            this.btnLuu.Location = new System.Drawing.Point(20, 520);
            this.btnLuu.Size = new System.Drawing.Size(160, 40);
            this.btnLuu.Text = "💾 Lưu";
            this.btnLuu.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);

            this.btnHuyForm.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.btnHuyForm.BackColor = System.Drawing.Color.FromArgb(230, 230, 230);
            this.btnHuyForm.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHuyForm.Location = new System.Drawing.Point(190, 520);
            this.btnHuyForm.Size = new System.Drawing.Size(160, 40);
            this.btnHuyForm.Text = "Hủy";
            this.btnHuyForm.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHuyForm.Click += new System.EventHandler(this.btnHuyForm_Click);

            this.pnlForm.Controls.Add(this.lblFormTitle);
            this.pnlForm.Controls.Add(this.lblHoTen);
            this.pnlForm.Controls.Add(this.txtHoTen);
            this.pnlForm.Controls.Add(this.lblTenDangNhap);
            this.pnlForm.Controls.Add(this.txtTenDangNhap);
            this.pnlForm.Controls.Add(this.lblMatKhau);
            this.pnlForm.Controls.Add(this.txtMatKhau);
            this.pnlForm.Controls.Add(this.lblGhiChuMK);
            this.pnlForm.Controls.Add(this.lblChucVu);
            this.pnlForm.Controls.Add(this.cboChucVu);
            this.pnlForm.Controls.Add(this.lblSdt);
            this.pnlForm.Controls.Add(this.txtSdt);
            this.pnlForm.Controls.Add(this.lblLuong);
            this.pnlForm.Controls.Add(this.numLuong);
            this.pnlForm.Controls.Add(this.chkTrangThai);
            this.pnlForm.Controls.Add(this.btnLuu);
            this.pnlForm.Controls.Add(this.btnHuyForm);

            // UCQuanLyNhanVien
            this.Controls.Add(this.dgvNhanVien);
            this.Controls.Add(this.pnlForm);
            this.Controls.Add(this.pnlTop);
            this.Name = "UCQuanLyNhanVien";
            this.Size = new System.Drawing.Size(1000, 700);
            this.Load += new System.EventHandler(this.UCQuanLyNhanVien_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvNhanVien)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numLuong)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
