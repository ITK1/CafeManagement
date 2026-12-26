using CafeManagement.Models;

namespace CafeManagement.Utils
{
    
    public static class UserSession
    {
        public static NhanVien? CurrentUser { get; set; }

        public static bool IsLoggedIn => CurrentUser != null;

        public static bool IsAdmin => CurrentUser?.TenChucVu == "Admin";

        public static bool IsManagerOrAbove =>
            CurrentUser?.TenChucVu == "Admin" || CurrentUser?.TenChucVu == "QuanLy";

        public static void Logout()
        {
            CurrentUser = null;
        }
    }
}
