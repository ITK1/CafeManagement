namespace CafeManagement.Forms
{
    partial class UCQuanLyBan
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        // Top bar
        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.ComboBox cboKhuVuc;
        private System.Windows.Forms.Label lblKhuVuc;
        private System.Windows.Forms.Button btnThemBan;
        private System.Windows.Forms.Button btnRefresh;

        // Sơ đồ bàn + legend
        private System.Windows.Forms.FlowLayoutPanel flpBan;
        private System.Windows.Forms.Panel pnlLegend;
        private System.Windows.Forms.Timer timerAutoRefresh;

        // Panel danh sách "Đặt bàn đang chờ" (dưới sơ đồ bàn)
        private System.Windows.Forms.Panel pnlDanhSachDatBan;
        private System.Windows.Forms.Label lblTieuDeDatBan;
        private System.Windows.Forms.Label lblSoLuongDatBan;
        private System.Windows.Forms.Button btnRefreshDatBan;
        private System.Windows.Forms.DataGridView dgvDatBan;

        // Panel Thêm/Sửa bàn (bên phải)
        private System.Windows.Forms.Panel pnlBan;
        private System.Windows.Forms.Label lblFormBanTitle;
        private System.Windows.Forms.Label lblTenBanForm;
        private System.Windows.Forms.TextBox txtTenBan;
        private System.Windows.Forms.Label lblKhuVucForm;
        private System.Windows.Forms.ComboBox cboKhuVucForm;
        private System.Windows.Forms.Label lblSoGheForm;
        private System.Windows.Forms.NumericUpDown numSoGhe;
        private System.Windows.Forms.Button btnLuuBan;
        private System.Windows.Forms.Button btnHuyFormBan;
        private System.Windows.Forms.Button btnXoaBan;

        // Panel Đặt bàn trước (bên phải, dùng chung vùng với pnlBan)
        private System.Windows.Forms.Panel pnlDatBan;
        private System.Windows.Forms.Label lblFormDatBanTitle;
        private System.Windows.Forms.Label lblBanDaChon;
        private System.Windows.Forms.Label lblTenKhachForm;
        private System.Windows.Forms.TextBox txtTenKhach;
        private System.Windows.Forms.Label lblSdtKhachForm;
        private System.Windows.Forms.TextBox txtSdtKhach;
        private System.Windows.Forms.Label lblSoNguoiForm;
        private System.Windows.Forms.NumericUpDown numSoNguoiDat;
        private System.Windows.Forms.Label lblThoiGianDatForm;
        private System.Windows.Forms.DateTimePicker dtpThoiGianDat;
        private System.Windows.Forms.Label lblGhiChuDatForm;
        private System.Windows.Forms.TextBox txtGhiChuDat;
        private System.Windows.Forms.Button btnLuuDatBan;
        private System.Windows.Forms.Button btnHuyFormDatBan;
        private System.Windows.Forms.Button btnHuyDatBan;

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();

            this.pnlTop = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.cboKhuVuc = new System.Windows.Forms.ComboBox();
            this.lblKhuVuc = new System.Windows.Forms.Label();
            this.btnThemBan = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();

            this.flpBan = new System.Windows.Forms.FlowLayoutPanel();
            this.pnlLegend = new System.Windows.Forms.Panel();
            this.timerAutoRefresh = new System.Windows.Forms.Timer(this.components);

            this.pnlDanhSachDatBan = new System.Windows.Forms.Panel();
            this.lblTieuDeDatBan = new System.Windows.Forms.Label();
            this.lblSoLuongDatBan = new System.Windows.Forms.Label();
            this.btnRefreshDatBan = new System.Windows.Forms.Button();
            this.dgvDatBan = new System.Windows.Forms.DataGridView();

            this.pnlBan = new System.Windows.Forms.Panel();
            this.lblFormBanTitle = new System.Windows.Forms.Label();
            this.lblTenBanForm = new System.Windows.Forms.Label();
            this.txtTenBan = new System.Windows.Forms.TextBox();
            this.lblKhuVucForm = new System.Windows.Forms.Label();
            this.cboKhuVucForm = new System.Windows.Forms.ComboBox();
            this.lblSoGheForm = new System.Windows.Forms.Label();
            this.numSoGhe = new System.Windows.Forms.NumericUpDown();
            this.btnLuuBan = new System.Windows.Forms.Button();
            this.btnHuyFormBan = new System.Windows.Forms.Button();
            this.btnXoaBan = new System.Windows.Forms.Button();

            this.pnlDatBan = new System.Windows.Forms.Panel();
            this.lblFormDatBanTitle = new System.Windows.Forms.Label();
            this.lblBanDaChon = new System.Windows.Forms.Label();
            this.lblTenKhachForm = new System.Windows.Forms.Label();
            this.txtTenKhach = new System.Windows.Forms.TextBox();
            this.lblSdtKhachForm = new System.Windows.Forms.Label();
            this.txtSdtKhach = new System.Windows.Forms.TextBox();
            this.lblSoNguoiForm = new System.Windows.Forms.Label();
            this.numSoNguoiDat = new System.Windows.Forms.NumericUpDown();
            this.lblThoiGianDatForm = new System.Windows.Forms.Label();
            this.dtpThoiGianDat = new System.Windows.Forms.DateTimePicker();
            this.lblGhiChuDatForm = new System.Windows.Forms.Label();
            this.txtGhiChuDat = new System.Windows.Forms.TextBox();
            this.btnLuuDatBan = new System.Windows.Forms.Button();
            this.btnHuyFormDatBan = new System.Windows.Forms.Button();
            this.btnHuyDatBan = new System.Windows.Forms.Button();

            ((System.ComponentModel.ISupportInitialize)(this.numSoGhe)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSoNguoiDat)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDatBan)).BeginInit();
            this.SuspendLayout();

            // ===================== pnlTop =====================
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Height = 70;
            this.pnlTop.BackColor = System.Drawing.Color.White;

            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.ColorTranslator.FromHtml("#3E2723");
            this.lblTitle.Location = new System.Drawing.Point(15, 20);
            this.lblTitle.Size = new System.Drawing.Size(220, 30);
            this.lblTitle.Text = "🪑 SƠ ĐỒ BÀN";

            this.lblKhuVuc.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblKhuVuc.Location = new System.Drawing.Point(250, 25);
            this.lblKhuVuc.Size = new System.Drawing.Size(70, 23);
            this.lblKhuVuc.Text = "Khu vực:";

            this.cboKhuVuc.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboKhuVuc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboKhuVuc.Location = new System.Drawing.Point(320, 21);
            this.cboKhuVuc.Size = new System.Drawing.Size(170, 28);
            this.cboKhuVuc.SelectedIndexChanged += new System.EventHandler(this.cboKhuVuc_SelectedIndexChanged);

            this.btnThemBan.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnThemBan.BackColor = System.Drawing.Color.FromArgb(76, 175, 80);
            this.btnThemBan.ForeColor = System.Drawing.Color.White;
            this.btnThemBan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThemBan.FlatAppearance.BorderSize = 0;
            this.btnThemBan.Location = new System.Drawing.Point(510, 19);
            this.btnThemBan.Size = new System.Drawing.Size(120, 32);
            this.btnThemBan.Text = "➕ Thêm bàn";
            this.btnThemBan.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnThemBan.Click += new System.EventHandler(this.btnThemBan_Click);

            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnRefresh.Location = new System.Drawing.Point(645, 20);
            this.btnRefresh.Size = new System.Drawing.Size(100, 30);
            this.btnRefresh.Text = "🔄 Làm mới";
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(240, 240, 240);
            this.btnRefresh.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);

            this.pnlTop.Controls.Add(this.lblTitle);
            this.pnlTop.Controls.Add(this.lblKhuVuc);
            this.pnlTop.Controls.Add(this.cboKhuVuc);
            this.pnlTop.Controls.Add(this.btnThemBan);
            this.pnlTop.Controls.Add(this.btnRefresh);

            // ===================== pnlLegend (chú giải màu sắc) =====================
            this.pnlLegend.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlLegend.Height = 40;
            this.pnlLegend.BackColor = System.Drawing.Color.White;
            BuildLegend();

            // ===================== pnlDanhSachDatBan (danh sách đặt bàn đang chờ) =====================
            this.pnlDanhSachDatBan.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlDanhSachDatBan.Height = 220;
            this.pnlDanhSachDatBan.BackColor = System.Drawing.Color.White;
            this.pnlDanhSachDatBan.Padding = new System.Windows.Forms.Padding(15, 10, 15, 10);

            this.lblTieuDeDatBan.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblTieuDeDatBan.ForeColor = System.Drawing.ColorTranslator.FromHtml("#3E2723");
            this.lblTieuDeDatBan.Location = new System.Drawing.Point(15, 10);
            this.lblTieuDeDatBan.Size = new System.Drawing.Size(260, 25);
            this.lblTieuDeDatBan.Text = "📅 Danh sách đặt bàn đang chờ";

            this.lblSoLuongDatBan.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Italic);
            this.lblSoLuongDatBan.ForeColor = System.Drawing.Color.Gray;
            this.lblSoLuongDatBan.Location = new System.Drawing.Point(280, 13);
            this.lblSoLuongDatBan.Size = new System.Drawing.Size(150, 20);

            this.btnRefreshDatBan.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnRefreshDatBan.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnRefreshDatBan.Location = new System.Drawing.Point(870, 8);
            this.btnRefreshDatBan.Size = new System.Drawing.Size(90, 28);
            this.btnRefreshDatBan.Text = "🔄 Làm mới";
            this.btnRefreshDatBan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefreshDatBan.BackColor = System.Drawing.Color.FromArgb(240, 240, 240);
            this.btnRefreshDatBan.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRefreshDatBan.Click += new System.EventHandler(this.btnRefreshDatBan_Click);

            this.dgvDatBan.Location = new System.Drawing.Point(15, 42);
            this.dgvDatBan.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom
                | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.dgvDatBan.Size = new System.Drawing.Size(945, 155);
            this.dgvDatBan.AllowUserToAddRows = false;
            this.dgvDatBan.ReadOnly = true;
            this.dgvDatBan.RowHeadersVisible = false;
            this.dgvDatBan.BackgroundColor = System.Drawing.Color.White;
            this.dgvDatBan.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDatBan.MultiSelect = false;
            this.dgvDatBan.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.dgvDatBan.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.dgvDatBan.RowTemplate.Height = 30;
            this.dgvDatBan.AutoGenerateColumns = false;
            this.dgvDatBan.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDatBan_CellDoubleClick);

            this.dgvDatBan.Columns.Add(new System.Windows.Forms.DataGridViewTextBoxColumn { Name = "MaDatBan", HeaderText = "Mã", Width = 50 });
            this.dgvDatBan.Columns.Add(new System.Windows.Forms.DataGridViewTextBoxColumn { Name = "TenBan", HeaderText = "Bàn", Width = 90 });
            this.dgvDatBan.Columns.Add(new System.Windows.Forms.DataGridViewTextBoxColumn { Name = "TenKhach", HeaderText = "Tên khách", Width = 180 });
            this.dgvDatBan.Columns.Add(new System.Windows.Forms.DataGridViewTextBoxColumn { Name = "SoDienThoai", HeaderText = "Số điện thoại", Width = 120 });
            this.dgvDatBan.Columns.Add(new System.Windows.Forms.DataGridViewTextBoxColumn { Name = "SoNguoi", HeaderText = "Số khách", Width = 80 });
            this.dgvDatBan.Columns.Add(new System.Windows.Forms.DataGridViewTextBoxColumn { Name = "ThoiGianDat", HeaderText = "Giờ đến", Width = 110 });
            this.dgvDatBan.Columns.Add(new System.Windows.Forms.DataGridViewTextBoxColumn { Name = "TrangThai", HeaderText = "Trạng thái", Width = 140 });

            this.pnlDanhSachDatBan.Controls.Add(this.lblTieuDeDatBan);
            this.pnlDanhSachDatBan.Controls.Add(this.lblSoLuongDatBan);
            this.pnlDanhSachDatBan.Controls.Add(this.btnRefreshDatBan);
            this.pnlDanhSachDatBan.Controls.Add(this.dgvDatBan);

            // ===================== flpBan (vùng chứa các ô bàn dạng lưới) =====================
            this.flpBan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpBan.AutoScroll = true;
            this.flpBan.BackColor = System.Drawing.Color.FromArgb(245, 242, 238);
            this.flpBan.Padding = new System.Windows.Forms.Padding(10);

            this.timerAutoRefresh.Interval = 15000;
            this.timerAutoRefresh.Tick += new System.EventHandler(this.timerAutoRefresh_Tick);

            // ===================== pnlBan (form thêm/sửa bàn - hiện bên phải) =====================
            this.pnlBan.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlBan.Width = 340;
            this.pnlBan.BackColor = System.Drawing.Color.White;
            this.pnlBan.Visible = false;
            this.pnlBan.Padding = new System.Windows.Forms.Padding(20);

            this.lblFormBanTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblFormBanTitle.ForeColor = System.Drawing.ColorTranslator.FromHtml("#3E2723");
            this.lblFormBanTitle.Location = new System.Drawing.Point(20, 20);
            this.lblFormBanTitle.Size = new System.Drawing.Size(290, 30);
            this.lblFormBanTitle.Text = "Thêm bàn mới";

            this.lblTenBanForm.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTenBanForm.Location = new System.Drawing.Point(20, 65);
            this.lblTenBanForm.Size = new System.Drawing.Size(200, 23);
            this.lblTenBanForm.Text = "Tên bàn";

            this.txtTenBan.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtTenBan.Location = new System.Drawing.Point(20, 90);
            this.txtTenBan.Size = new System.Drawing.Size(290, 30);

            this.lblKhuVucForm.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblKhuVucForm.Location = new System.Drawing.Point(20, 130);
            this.lblKhuVucForm.Size = new System.Drawing.Size(200, 23);
            this.lblKhuVucForm.Text = "Khu vực";

            this.cboKhuVucForm.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.cboKhuVucForm.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboKhuVucForm.Location = new System.Drawing.Point(20, 155);
            this.cboKhuVucForm.Size = new System.Drawing.Size(290, 30);

            this.lblSoGheForm.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblSoGheForm.Location = new System.Drawing.Point(20, 195);
            this.lblSoGheForm.Size = new System.Drawing.Size(200, 23);
            this.lblSoGheForm.Text = "Số ghế";

            this.numSoGhe.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.numSoGhe.Location = new System.Drawing.Point(20, 220);
            this.numSoGhe.Size = new System.Drawing.Size(140, 30);
            this.numSoGhe.Minimum = 1;
            this.numSoGhe.Maximum = 50;
            this.numSoGhe.Value = 4;

            this.btnLuuBan.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnLuuBan.BackColor = System.Drawing.Color.FromArgb(33, 150, 243);
            this.btnLuuBan.ForeColor = System.Drawing.Color.White;
            this.btnLuuBan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLuuBan.FlatAppearance.BorderSize = 0;
            this.btnLuuBan.Location = new System.Drawing.Point(20, 280);
            this.btnLuuBan.Size = new System.Drawing.Size(140, 40);
            this.btnLuuBan.Text = "💾 Lưu";
            this.btnLuuBan.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLuuBan.Click += new System.EventHandler(this.btnLuuBan_Click);

            this.btnHuyFormBan.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.btnHuyFormBan.BackColor = System.Drawing.Color.FromArgb(230, 230, 230);
            this.btnHuyFormBan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHuyFormBan.FlatAppearance.BorderSize = 0;
            this.btnHuyFormBan.Location = new System.Drawing.Point(170, 280);
            this.btnHuyFormBan.Size = new System.Drawing.Size(140, 40);
            this.btnHuyFormBan.Text = "Hủy";
            this.btnHuyFormBan.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHuyFormBan.Click += new System.EventHandler(this.btnHuyFormBan_Click);

            this.btnXoaBan.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnXoaBan.BackColor = System.Drawing.Color.FromArgb(244, 67, 54);
            this.btnXoaBan.ForeColor = System.Drawing.Color.White;
            this.btnXoaBan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXoaBan.FlatAppearance.BorderSize = 0;
            this.btnXoaBan.Location = new System.Drawing.Point(20, 330);
            this.btnXoaBan.Size = new System.Drawing.Size(290, 40);
            this.btnXoaBan.Text = "🗑️ Xóa bàn này";
            this.btnXoaBan.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnXoaBan.Visible = false;
            this.btnXoaBan.Click += new System.EventHandler(this.btnXoaBan_Click);

            this.pnlBan.Controls.Add(this.lblFormBanTitle);
            this.pnlBan.Controls.Add(this.lblTenBanForm);
            this.pnlBan.Controls.Add(this.txtTenBan);
            this.pnlBan.Controls.Add(this.lblKhuVucForm);
            this.pnlBan.Controls.Add(this.cboKhuVucForm);
            this.pnlBan.Controls.Add(this.lblSoGheForm);
            this.pnlBan.Controls.Add(this.numSoGhe);
            this.pnlBan.Controls.Add(this.btnLuuBan);
            this.pnlBan.Controls.Add(this.btnHuyFormBan);
            this.pnlBan.Controls.Add(this.btnXoaBan);

            // ===================== pnlDatBan (form đặt bàn trước - hiện bên phải) =====================
            this.pnlDatBan.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlDatBan.Width = 340;
            this.pnlDatBan.BackColor = System.Drawing.Color.White;
            this.pnlDatBan.Visible = false;
            this.pnlDatBan.AutoScroll = true;
            this.pnlDatBan.Padding = new System.Windows.Forms.Padding(20);

            this.lblFormDatBanTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblFormDatBanTitle.ForeColor = System.Drawing.ColorTranslator.FromHtml("#3E2723");
            this.lblFormDatBanTitle.Location = new System.Drawing.Point(20, 20);
            this.lblFormDatBanTitle.Size = new System.Drawing.Size(290, 30);
            this.lblFormDatBanTitle.Text = "Đặt bàn trước";

            this.lblBanDaChon.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Italic);
            this.lblBanDaChon.ForeColor = System.Drawing.Color.FromArgb(255, 152, 0);
            this.lblBanDaChon.Location = new System.Drawing.Point(20, 55);
            this.lblBanDaChon.Size = new System.Drawing.Size(290, 23);

            this.lblTenKhachForm.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTenKhachForm.Location = new System.Drawing.Point(20, 90);
            this.lblTenKhachForm.Size = new System.Drawing.Size(200, 23);
            this.lblTenKhachForm.Text = "Tên khách";

            this.txtTenKhach.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtTenKhach.Location = new System.Drawing.Point(20, 115);
            this.txtTenKhach.Size = new System.Drawing.Size(290, 30);

            this.lblSdtKhachForm.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblSdtKhachForm.Location = new System.Drawing.Point(20, 155);
            this.lblSdtKhachForm.Size = new System.Drawing.Size(200, 23);
            this.lblSdtKhachForm.Text = "Số điện thoại";

            this.txtSdtKhach.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtSdtKhach.Location = new System.Drawing.Point(20, 180);
            this.txtSdtKhach.Size = new System.Drawing.Size(290, 30);

            this.lblSoNguoiForm.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblSoNguoiForm.Location = new System.Drawing.Point(20, 220);
            this.lblSoNguoiForm.Size = new System.Drawing.Size(140, 23);
            this.lblSoNguoiForm.Text = "Số khách";

            this.numSoNguoiDat.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.numSoNguoiDat.Location = new System.Drawing.Point(20, 245);
            this.numSoNguoiDat.Size = new System.Drawing.Size(140, 30);
            this.numSoNguoiDat.Minimum = 1;
            this.numSoNguoiDat.Maximum = 50;
            this.numSoNguoiDat.Value = 2;

            this.lblThoiGianDatForm.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblThoiGianDatForm.Location = new System.Drawing.Point(170, 220);
            this.lblThoiGianDatForm.Size = new System.Drawing.Size(140, 23);
            this.lblThoiGianDatForm.Text = "Giờ đến";

            this.dtpThoiGianDat.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.dtpThoiGianDat.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpThoiGianDat.CustomFormat = "HH:mm dd/MM/yyyy";
            this.dtpThoiGianDat.Location = new System.Drawing.Point(170, 245);
            this.dtpThoiGianDat.Size = new System.Drawing.Size(140, 30);

            this.lblGhiChuDatForm.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblGhiChuDatForm.Location = new System.Drawing.Point(20, 285);
            this.lblGhiChuDatForm.Size = new System.Drawing.Size(200, 23);
            this.lblGhiChuDatForm.Text = "Ghi chú (tùy chọn)";

            this.txtGhiChuDat.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtGhiChuDat.Location = new System.Drawing.Point(20, 310);
            this.txtGhiChuDat.Size = new System.Drawing.Size(290, 70);
            this.txtGhiChuDat.Multiline = true;

            this.btnLuuDatBan.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnLuuDatBan.BackColor = System.Drawing.Color.FromArgb(255, 152, 0);
            this.btnLuuDatBan.ForeColor = System.Drawing.Color.White;
            this.btnLuuDatBan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLuuDatBan.FlatAppearance.BorderSize = 0;
            this.btnLuuDatBan.Location = new System.Drawing.Point(20, 395);
            this.btnLuuDatBan.Size = new System.Drawing.Size(140, 40);
            this.btnLuuDatBan.Text = "💾 Lưu";
            this.btnLuuDatBan.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLuuDatBan.Click += new System.EventHandler(this.btnLuuDatBan_Click);

            this.btnHuyFormDatBan.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.btnHuyFormDatBan.BackColor = System.Drawing.Color.FromArgb(230, 230, 230);
            this.btnHuyFormDatBan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHuyFormDatBan.FlatAppearance.BorderSize = 0;
            this.btnHuyFormDatBan.Location = new System.Drawing.Point(170, 395);
            this.btnHuyFormDatBan.Size = new System.Drawing.Size(140, 40);
            this.btnHuyFormDatBan.Text = "Hủy";
            this.btnHuyFormDatBan.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHuyFormDatBan.Click += new System.EventHandler(this.btnHuyFormDatBan_Click);

            this.btnHuyDatBan.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnHuyDatBan.BackColor = System.Drawing.Color.FromArgb(244, 67, 54);
            this.btnHuyDatBan.ForeColor = System.Drawing.Color.White;
            this.btnHuyDatBan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHuyDatBan.FlatAppearance.BorderSize = 0;
            this.btnHuyDatBan.Location = new System.Drawing.Point(20, 445);
            this.btnHuyDatBan.Size = new System.Drawing.Size(290, 40);
            this.btnHuyDatBan.Text = "❌ Hủy lượt đặt bàn này";
            this.btnHuyDatBan.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHuyDatBan.Visible = false;
            this.btnHuyDatBan.Click += new System.EventHandler(this.btnHuyDatBan_Click);

            this.pnlDatBan.Controls.Add(this.lblFormDatBanTitle);
            this.pnlDatBan.Controls.Add(this.lblBanDaChon);
            this.pnlDatBan.Controls.Add(this.lblTenKhachForm);
            this.pnlDatBan.Controls.Add(this.txtTenKhach);
            this.pnlDatBan.Controls.Add(this.lblSdtKhachForm);
            this.pnlDatBan.Controls.Add(this.txtSdtKhach);
            this.pnlDatBan.Controls.Add(this.lblSoNguoiForm);
            this.pnlDatBan.Controls.Add(this.numSoNguoiDat);
            this.pnlDatBan.Controls.Add(this.lblThoiGianDatForm);
            this.pnlDatBan.Controls.Add(this.dtpThoiGianDat);
            this.pnlDatBan.Controls.Add(this.lblGhiChuDatForm);
            this.pnlDatBan.Controls.Add(this.txtGhiChuDat);
            this.pnlDatBan.Controls.Add(this.btnLuuDatBan);
            this.pnlDatBan.Controls.Add(this.btnHuyFormDatBan);
            this.pnlDatBan.Controls.Add(this.btnHuyDatBan);

            // ===================== UCQuanLyBan =====================
            this.Controls.Add(this.flpBan);
            this.Controls.Add(this.pnlDatBan);
            this.Controls.Add(this.pnlBan);
            this.Controls.Add(this.pnlDanhSachDatBan);
            this.Controls.Add(this.pnlLegend);
            this.Controls.Add(this.pnlTop);
            this.Name = "UCQuanLyBan";
            this.Size = new System.Drawing.Size(1000, 800);
            this.Load += new System.EventHandler(this.UCQuanLyBan_Load);

            ((System.ComponentModel.ISupportInitialize)(this.numSoGhe)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSoNguoiDat)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDatBan)).EndInit();
            this.ResumeLayout(false);
        }

        private void BuildLegend()
        {
            var items = new[]
            {
                ("Bàn trống", System.Drawing.Color.FromArgb(76, 175, 80)),
                ("Đang sử dụng", System.Drawing.Color.FromArgb(244, 67, 54)),
                ("Đã đặt trước", System.Drawing.Color.FromArgb(255, 152, 0))
            };

            int x = 15;
            foreach (var (text, color) in items)
            {
                var box = new System.Windows.Forms.Panel
                {
                    BackColor = color,
                    Location = new System.Drawing.Point(x, 12),
                    Size = new System.Drawing.Size(16, 16)
                };
                var lbl = new System.Windows.Forms.Label
                {
                    Text = text,
                    Location = new System.Drawing.Point(x + 22, 10),
                    Size = new System.Drawing.Size(120, 20),
                    Font = new System.Drawing.Font("Segoe UI", 9F)
                };
                this.pnlLegend.Controls.Add(box);
                this.pnlLegend.Controls.Add(lbl);
                x += 150;
            }

            var hint = new System.Windows.Forms.Label
            {
                Text = "💡 Bấm nút ⋮ trên mỗi bàn để xem các tùy chọn (đặt trước / sửa / xóa)",
                Location = new System.Drawing.Point(x + 10, 10),
                Size = new System.Drawing.Size(420, 20),
                Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic),
                ForeColor = System.Drawing.Color.Gray
            };
            this.pnlLegend.Controls.Add(hint);
        }
    }
}
