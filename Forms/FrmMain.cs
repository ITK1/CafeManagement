using System;
using System.Windows.Forms;
using CafeManagement.Utils;

namespace CafeManagement.Forms
{
    public partial class FrmMain : Form
    {
        public FrmMain()
        {
            InitializeComponent();
            this.Load += FrmMain_Load;
        }

        private void FrmMain_Load(object? sender, EventArgs e)
        {
            try
            {
                if (UserSession.CurrentUser == null)
                {
                    MessageBox.Show("Phiên đăng nhập không hợp lệ. Vui lòng đăng nhập lại.",
                        "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    this.Close();
                    return;
                }

                lblUserInfo.Text = $"Xin chào, {UserSession.CurrentUser.HoTen}  |  Chức vụ: {UserSession.CurrentUser.TenChucVu}";
                timerClock.Start();
                UpdateClock();

                if (!UserSession.IsManagerOrAbove)
                {
                    btnNhanVien.Visible = false;
                    btnBaoCao.Visible = false;
                }

                MoModule(new UCQuanLyBan());
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi khi tải màn hình chính:\n\n" + ex.Message +
                    "\n\nChi tiết: " + ex.StackTrace,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void timerClock_Tick(object? sender, EventArgs e) => UpdateClock();

        private void UpdateClock()
        {
            lblClock.Text = DateTime.Now.ToString("HH:mm:ss  -  dddd, dd/MM/yyyy");
        }

        private void MoModule(UserControl ucModule)
        {
            try
            {
                pnlContent.Controls.Clear();
                ucModule.Dock = DockStyle.Fill;
                pnlContent.Controls.Add(ucModule);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi mở màn hình: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBan_Click(object? sender, EventArgs e) => MoModule(new UCQuanLyBan());

        private void btnMenu_Click(object? sender, EventArgs e) => MoModule(new UCQuanLyMenu());

        private void btnLichSu_Click(object? sender, EventArgs e) => MoModule(new UCLichSuHoaDon());

        private void btnBaoCao_Click(object? sender, EventArgs e)
        {
            if (!UserSession.IsManagerOrAbove)
            {
                MessageBox.Show("Bạn không có quyền truy cập chức năng này.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            MoModule(new UCBaoCaoDoanhThu());
        }

        private void btnNhanVien_Click(object? sender, EventArgs e)
        {
            if (!UserSession.IsManagerOrAbove)
            {
                MessageBox.Show("Bạn không có quyền truy cập chức năng này.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            MoModule(new UCQuanLyNhanVien());
        }

        private void btnDangXuat_Click(object? sender, EventArgs e)
        {
            var result = MessageBox.Show("Bạn có chắc muốn đăng xuất?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                UserSession.Logout();
                this.Hide();
                var frmLogin = new FrmDangNhap();
                frmLogin.FormClosed += (s, args) => this.Close();
                frmLogin.Show();
            }
        }
    }
}
