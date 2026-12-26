using System;
using System.Windows.Forms;
using CafeManagement.BUS;
using CafeManagement.Utils;

namespace CafeManagement.Forms
{
    public partial class FrmDangNhap : Form
    {
        private readonly NhanVienBUS _nvBUS = new NhanVienBUS();

        public FrmDangNhap()
        {
            InitializeComponent();
            this.KeyPreview = true;
            this.KeyDown += FrmDangNhap_KeyDown;
            this.AcceptButton = btnDangNhap;
        }

        private void FrmDangNhap_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
                Application.Exit();
        }

        private void chkShowPassword_CheckedChanged(object? sender, EventArgs e)
        {
            txtMatKhau.UseSystemPasswordChar = !chkShowPassword.Checked;
        }

        private void btnDangNhap_Click(object? sender, EventArgs e)
        {
            lblError.Text = string.Empty;

            string tenDangNhap = txtTenDangNhap.Text.Trim();
            string matKhau = txtMatKhau.Text;

            if (string.IsNullOrEmpty(tenDangNhap) || string.IsNullOrEmpty(matKhau))
            {
                lblError.Text = "Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu.";
                return;
            }

            try
            {
                btnDangNhap.Enabled = false;
                btnDangNhap.Text = "Đang kiểm tra...";
                Application.DoEvents();

                var nv = _nvBUS.DangNhap(tenDangNhap, matKhau);

                if (nv == null)
                {
                    lblError.Text = "Tên đăng nhập hoặc mật khẩu không đúng,\nhoặc tài khoản đã bị khóa.";
                    txtMatKhau.Clear();
                    txtMatKhau.Focus();
                    return;
                }

                UserSession.CurrentUser = nv;

                var frmMain = new FrmMain();
                frmMain.FormClosed += (s, args) => this.Close();

                this.Hide();
                frmMain.Show();
            }
            catch (Exception ex)
            {
                lblError.Text = "Lỗi kết nối Database!\nKiểm tra XAMPP/MySQL đã chạy chưa.";
                MessageBox.Show(
                    "Chi tiết lỗi:\n" + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnDangNhap.Enabled = true;
                btnDangNhap.Text = "ĐĂNG NHẬP";
            }
        }
    }
}