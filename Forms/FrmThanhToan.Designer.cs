namespace CafeManagement.Forms
{
    partial class FrmThanhToan
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblTenBan2;
        private System.Windows.Forms.ListBox lstMonAn;
        private System.Windows.Forms.Label lblTongTienText;
        private System.Windows.Forms.Label lblTongTienGiaTri;
        private System.Windows.Forms.Label lblGiamGiaText;
        private System.Windows.Forms.NumericUpDown numGiamGia;
        private System.Windows.Forms.Label lblPhanTramText;
        private System.Windows.Forms.Label lblThanhToanText;
        private System.Windows.Forms.Label lblThanhToanGiaTri;
        private System.Windows.Forms.Label lblHinhThucText;
        private System.Windows.Forms.RadioButton rdoTienMat;
        private System.Windows.Forms.RadioButton rdoChuyenKhoan;
        private System.Windows.Forms.Button btnXacNhan;
        private System.Windows.Forms.Button btnHuy;

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblTenBan2 = new System.Windows.Forms.Label();
            this.lstMonAn = new System.Windows.Forms.ListBox();
            this.lblTongTienText = new System.Windows.Forms.Label();
            this.lblTongTienGiaTri = new System.Windows.Forms.Label();
            this.lblGiamGiaText = new System.Windows.Forms.Label();
            this.numGiamGia = new System.Windows.Forms.NumericUpDown();
            this.lblPhanTramText = new System.Windows.Forms.Label();
            this.lblThanhToanText = new System.Windows.Forms.Label();
            this.lblThanhToanGiaTri = new System.Windows.Forms.Label();
            this.lblHinhThucText = new System.Windows.Forms.Label();
            this.rdoTienMat = new System.Windows.Forms.RadioButton();
            this.rdoChuyenKhoan = new System.Windows.Forms.RadioButton();
            this.btnXacNhan = new System.Windows.Forms.Button();
            this.btnHuy = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.numGiamGia)).BeginInit();
            this.SuspendLayout();

            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.ColorTranslator.FromHtml("#3E2723");
            this.lblTitle.Location = new System.Drawing.Point(25, 20);
            this.lblTitle.Size = new System.Drawing.Size(300, 35);
            this.lblTitle.Text = "💰 THANH TOÁN";

            this.lblTenBan2.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblTenBan2.ForeColor = System.Drawing.Color.Gray;
            this.lblTenBan2.Location = new System.Drawing.Point(27, 60);
            this.lblTenBan2.Size = new System.Drawing.Size(300, 25);

            this.lstMonAn.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lstMonAn.Location = new System.Drawing.Point(25, 95);
            this.lstMonAn.Size = new System.Drawing.Size(430, 180);
            this.lstMonAn.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;

            this.lblTongTienText.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblTongTienText.Location = new System.Drawing.Point(25, 295);
            this.lblTongTienText.Size = new System.Drawing.Size(150, 28);
            this.lblTongTienText.Text = "Tổng tiền hàng:";

            this.lblTongTienGiaTri.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTongTienGiaTri.Location = new System.Drawing.Point(280, 295);
            this.lblTongTienGiaTri.Size = new System.Drawing.Size(175, 28);
            this.lblTongTienGiaTri.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            this.lblGiamGiaText.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblGiamGiaText.Location = new System.Drawing.Point(25, 333);
            this.lblGiamGiaText.Size = new System.Drawing.Size(150, 28);
            this.lblGiamGiaText.Text = "Giảm giá (%):";

            this.numGiamGia.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.numGiamGia.Location = new System.Drawing.Point(180, 330);
            this.numGiamGia.Size = new System.Drawing.Size(80, 30);
            this.numGiamGia.Maximum = 100;
            this.numGiamGia.Minimum = 0;
            this.numGiamGia.ValueChanged += new System.EventHandler(this.numGiamGia_ValueChanged);

            this.lblPhanTramText.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblPhanTramText.Location = new System.Drawing.Point(265, 333);
            this.lblPhanTramText.Size = new System.Drawing.Size(20, 28);
            this.lblPhanTramText.Text = "%";

            this.lblThanhToanText.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblThanhToanText.ForeColor = System.Drawing.ColorTranslator.FromHtml("#3E2723");
            this.lblThanhToanText.Location = new System.Drawing.Point(25, 375);
            this.lblThanhToanText.Size = new System.Drawing.Size(180, 35);
            this.lblThanhToanText.Text = "KHÁCH TRẢ:";

            this.lblThanhToanGiaTri.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblThanhToanGiaTri.ForeColor = System.Drawing.Color.FromArgb(211, 47, 47);
            this.lblThanhToanGiaTri.Location = new System.Drawing.Point(200, 372);
            this.lblThanhToanGiaTri.Size = new System.Drawing.Size(255, 40);
            this.lblThanhToanGiaTri.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            this.lblHinhThucText.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.lblHinhThucText.Location = new System.Drawing.Point(25, 425);
            this.lblHinhThucText.Size = new System.Drawing.Size(150, 25);
            this.lblHinhThucText.Text = "Hình thức TT:";

            this.rdoTienMat.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.rdoTienMat.Location = new System.Drawing.Point(160, 423);
            this.rdoTienMat.Size = new System.Drawing.Size(100, 28);
            this.rdoTienMat.Text = "Tiền mặt";
            this.rdoTienMat.Checked = true;

            this.rdoChuyenKhoan.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.rdoChuyenKhoan.Location = new System.Drawing.Point(270, 423);
            this.rdoChuyenKhoan.Size = new System.Drawing.Size(130, 28);
            this.rdoChuyenKhoan.Text = "Chuyển khoản";

            this.btnHuy.Text = "Hủy";
            this.btnHuy.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnHuy.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHuy.BackColor = System.Drawing.Color.FromArgb(230, 230, 230);
            this.btnHuy.Location = new System.Drawing.Point(25, 470);
            this.btnHuy.Size = new System.Drawing.Size(140, 42);
            this.btnHuy.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHuy.Click += new System.EventHandler(this.btnHuy_Click);

            this.btnXacNhan.Text = "✅ XÁC NHẬN & IN HÓA ĐƠN";
            this.btnXacNhan.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnXacNhan.ForeColor = System.Drawing.Color.White;
            this.btnXacNhan.BackColor = System.Drawing.Color.FromArgb(76, 175, 80);
            this.btnXacNhan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXacNhan.FlatAppearance.BorderSize = 0;
            this.btnXacNhan.Location = new System.Drawing.Point(175, 470);
            this.btnXacNhan.Size = new System.Drawing.Size(280, 42);
            this.btnXacNhan.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnXacNhan.Click += new System.EventHandler(this.btnXacNhan_Click);

            // FrmThanhToan
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(480, 535);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblTenBan2);
            this.Controls.Add(this.lstMonAn);
            this.Controls.Add(this.lblTongTienText);
            this.Controls.Add(this.lblTongTienGiaTri);
            this.Controls.Add(this.lblGiamGiaText);
            this.Controls.Add(this.numGiamGia);
            this.Controls.Add(this.lblPhanTramText);
            this.Controls.Add(this.lblThanhToanText);
            this.Controls.Add(this.lblThanhToanGiaTri);
            this.Controls.Add(this.lblHinhThucText);
            this.Controls.Add(this.rdoTienMat);
            this.Controls.Add(this.rdoChuyenKhoan);
            this.Controls.Add(this.btnHuy);
            this.Controls.Add(this.btnXacNhan);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Name = "FrmThanhToan";
            this.Text = "Thanh toán hóa đơn";
            ((System.ComponentModel.ISupportInitialize)(this.numGiamGia)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
