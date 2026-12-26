using CafeManagement.DAL;
using CafeManagement.Models;
using CafeManagement.Utils;

namespace CafeManagement.BUS
{
    public class NhanVienBUS
    {
        private readonly NhanVienDAL _nvDAL = new NhanVienDAL();

        /// <summary>
        /// Đăng nhập: trả về đối tượng NhanVien hoặc null
        /// </summary>
        public NhanVien? DangNhap(string tenDangNhap, string matKhau)  // thêm ? 
        {
            string matKhauHash = SecurityHelper.HashPassword(matKhau);
            return _nvDAL.DangNhap(tenDangNhap, matKhauHash);
        }
    }
}