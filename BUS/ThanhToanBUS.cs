using CafeManagement.DAL;
using CafeManagement.Forms;
using CafeManagement.Models;
using System;
using System.Collections.Generic;

namespace CafeManagement.BUS
{
    public class ThanhToanBUS
    {
        private readonly HoaDonDAL _hdDAL = new HoaDonDAL();

        /// <summary>
        /// Tính tiền giảm và số tiền thực thanh toán
        /// </summary>
        public (decimal TienGiam, decimal ThanhToanThucTe) TinhToanThanhToan(decimal tongTienHang, decimal phanTramGiam)
        {
            decimal tienGiam = tongTienHang * phanTramGiam / 100;
            decimal thucTe = tongTienHang - tienGiam;
            return (tienGiam, thucTe);
        }

        /// <summary>
        /// Thực hiện thanh toán
        /// </summary>
        public bool ThanhToan(int maHD, decimal tienGiam, decimal thanhToanThucTe, string hinhThuc)
        {
            return _hdDAL.ThanhToan(maHD, tienGiam, thanhToanThucTe, hinhThuc);
        }

        /// <summary>
        /// Lấy thông tin hóa đơn (có thể null nếu không tìm thấy)
        /// </summary>
        public HoaDon? GetHoaDon(int maHD)   // thêm ? để báo có thể null
        {
            return _hdDAL.GetById(maHD);
        }

        /// <summary>
        /// In hóa đơn
        /// </summary>
        public void InHoaDon(HoaDon hd, string tenBan, List<ChiTietHoaDon> chiTiet, decimal tienGiam, decimal thanhToanThucTe, string hinhThuc)
        {
            HoaDonPrinter.InHoaDon(hd, tenBan, chiTiet, tienGiam, thanhToanThucTe, hinhThuc);
        }
    }
}