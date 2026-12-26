using CafeManagement.DAL;
using CafeManagement.Forms;
using CafeManagement.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace CafeManagement.BUS
{
    public class OrderBUS
    {
        private readonly HoaDonDAL _hdDAL = new HoaDonDAL();
        private readonly SanPhamDAL _spDAL = new SanPhamDAL();

        /// <summary>
        /// Lấy danh sách sản phẩm đang bán
        /// </summary>
        public List<SanPham> GetSanPhamDangBan() => _spDAL.GetAll(chiLayDangBan: true);

        /// <summary>
        /// Lấy danh sách loại sản phẩm
        /// </summary>
        public List<LoaiSanPham> GetLoaiSanPham() => _spDAL.GetAllLoai();

        /// <summary>
        /// Lấy mã hóa đơn đang phục vụ của bàn (0 nếu không có)
        /// </summary>
        public int GetHoaDonDangPhucVu(int maBan)
        {
            var hd = _hdDAL.GetHoaDonDangPhucVuTheoBan(maBan);
            return hd?.MaHD ?? 0;
        }

        /// <summary>
        /// Tạo hóa đơn mới
        /// </summary>
        public int TaoHoaDonMoi(int maBan, int maNV)
        {
            return (int)_hdDAL.TaoHoaDonMoi(maBan, maNV);
        }

        /// <summary>
        /// Lấy chi tiết hóa đơn (tất cả) và tổng tiền (chỉ tính món chưa hủy)
        /// </summary>
        public (List<ChiTietHoaDon> ChiTiet, decimal TongTien) GetChiTietVaTong(int maHD)
        {
            var list = _hdDAL.GetChiTiet(maHD);
            var chuaHuy = list.Where(c => c.TrangThaiMon != "DaHuy").ToList();
            decimal tong = chuaHuy.Sum(c => c.ThanhTien);
            return (list, tong);
        }

        /// <summary>
        /// Lấy danh sách chi tiết các món chưa hủy (dùng để in và thanh toán)
        /// </summary>
        public List<ChiTietHoaDon> GetChiTietChuaHuy(int maHD)
        {
            var all = _hdDAL.GetChiTiet(maHD);
            return all.Where(c => c.TrangThaiMon != "DaHuy").ToList();
        }

        /// <summary>
        /// Thêm món vào hóa đơn (số lượng mặc định = 1)
        /// </summary>
        public void ThemMonVaoHoaDon(int maHD, int maSP, decimal donGia)
        {
            _hdDAL.ThemMonVaoHoaDon(maHD, maSP, 1, donGia, null);
        }

        /// <summary>
        /// Xóa món khỏi hóa đơn (chuyển trạng thái DaHuy)
        /// </summary>
        public void XoaMonKhoiHoaDon(int maCTHD)
        {
            _hdDAL.XoaMonKhoiHoaDon(maCTHD);
        }

        /// <summary>
        /// Cập nhật số lượng món
        /// </summary>
        public void CapNhatSoLuongMon(int maCTHD, int soLuongMoi)
        {
            _hdDAL.CapNhatSoLuongMon(maCTHD, soLuongMoi);
        }

        /// <summary>
        /// Hủy toàn bộ hóa đơn
        /// </summary>
        public void HuyHoaDon(int maHD)
        {
            _hdDAL.HuyHoaDon(maHD);
        }

        /// <summary>
        /// In phiếu tạm tính
        /// </summary>
        public void InPhieuTamTinh(string tenBan, List<ChiTietHoaDon> chiTiet, decimal tongTien)
        {
            HoaDonPrinter.InPhieuTamTinh(tenBan, chiTiet, tongTien);
        }
    }
}