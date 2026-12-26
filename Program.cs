using System;
using System.Windows.Forms;
using CafeManagement.DAL;
using CafeManagement.Forms;

namespace CafeManagement
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.ThreadException += (s, e) =>
            {
                MessageBox.Show(
                    "Lỗi không xử lý được:\n\n" + e.Exception.Message +
                    "\n\nChi tiết: " + e.Exception.StackTrace,
                    "Lỗi ứng dụng", MessageBoxButtons.OK, MessageBoxIcon.Error);
            };

            AppDomain.CurrentDomain.UnhandledException += (s, e) =>
            {
                MessageBox.Show(
                    "Lỗi nghiêm trọng:\n\n" + e.ExceptionObject?.ToString(),
                    "Lỗi nghiêm trọng", MessageBoxButtons.OK, MessageBoxIcon.Error);
            };

            Application.SetHighDpiMode(HighDpiMode.SystemAware);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Kiểm tra kết nối Database trước khi mở app
            if (!DatabaseHelper.TestConnection(out string error))
            {
                MessageBox.Show(
                    "Không thể kết nối đến MySQL Database!\n\n" +
                    "Vui lòng kiểm tra:\n" +
                    "1. XAMPP đã khởi động MySQL chưa (mở XAMPP Control Panel -> Start MySQL)\n" +
                    "2. Database 'QuanLyCafe' đã được import chưa (qua phpMyAdmin)\n" +
                    "3. Connection string trong App.config có đúng không\n\n" +
                    "Chi tiết lỗi: " + error,
                    "Lỗi kết nối Database",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Application.Run(new FrmDangNhap());
        }
    }
}
