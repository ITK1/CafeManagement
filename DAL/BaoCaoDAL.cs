using System;
using System.Collections.Generic;
using System.Data;
using CafeManagement.Models;
using MySql.Data.MySqlClient;

namespace CafeManagement.DAL
{
    public class BaoCaoDAL
    {
        public List<DoanhThuNgay> GetDoanhThuTheoNgay(DateTime tuNgay, DateTime denNgay)
        {
            string sql = @"SELECT DATE(NgayThanhToan) AS Ngay, 
                                  COUNT(MaHD) AS SoHoaDon, 
                                  SUM(ThanhToanThucTe) AS TongDoanhThu
                           FROM HoaDon
                           WHERE TrangThai = 'DaThanhToan'
                           AND NgayThanhToan BETWEEN @tuNgay AND @denNgay
                           GROUP BY DATE(NgayThanhToan)
                           ORDER BY Ngay";

            var pars = new[]
            {
                new MySqlParameter("@tuNgay", tuNgay.Date),
                new MySqlParameter("@denNgay", denNgay.Date.AddDays(1).AddSeconds(-1))
            };

            DataTable dt = DatabaseHelper.ExecuteQuery(sql, pars);
            var list = new List<DoanhThuNgay>();
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new DoanhThuNgay
                {
                    Ngay = Convert.ToDateTime(row["Ngay"]),
                    SoHoaDon = Convert.ToInt32(row["SoHoaDon"]),
                    TongDoanhThu = row["TongDoanhThu"] != DBNull.Value ? Convert.ToDecimal(row["TongDoanhThu"]) : 0
                });
            }
            return list;
        }

        /// <summary>Top sản phẩm bán chạy nhất trong khoảng thời gian</summary>
        public List<SanPhamBanChay> GetSanPhamBanChay(DateTime tuNgay, DateTime denNgay, int top = 10)
        {
            string sql = @"SELECT sp.MaSP, sp.TenSP, sp.DonGia,
                                  SUM(ct.SoLuong) AS TongSoLuongBan,
                                  SUM(ct.ThanhTien) AS TongTienThu
                           FROM ChiTietHoaDon ct
                           JOIN SanPham sp ON ct.MaSP = sp.MaSP
                           JOIN HoaDon hd ON ct.MaHD = hd.MaHD
                           WHERE hd.TrangThai = 'DaThanhToan'
                           AND hd.NgayThanhToan BETWEEN @tuNgay AND @denNgay
                           AND ct.TrangThaiMon <> 'DaHuy'
                           GROUP BY sp.MaSP, sp.TenSP, sp.DonGia
                           ORDER BY TongSoLuongBan DESC
                           LIMIT @top";

            var pars = new[]
            {
                new MySqlParameter("@tuNgay", tuNgay.Date),
                new MySqlParameter("@denNgay", denNgay.Date.AddDays(1).AddSeconds(-1)),
                new MySqlParameter("@top", top)
            };

            DataTable dt = DatabaseHelper.ExecuteQuery(sql, pars);
            var list = new List<SanPhamBanChay>();
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new SanPhamBanChay
                {
                    MaSP = Convert.ToInt32(row["MaSP"]),
                    TenSP = row["TenSP"].ToString() ?? string.Empty,
                    DonGia = Convert.ToDecimal(row["DonGia"]),
                    TongSoLuongBan = Convert.ToInt32(row["TongSoLuongBan"]),
                    TongTienThu = Convert.ToDecimal(row["TongTienThu"])
                });
            }
            return list;
        }

        /// <summary>Tổng quan nhanh: doanh thu hôm nay, số đơn hôm nay, doanh thu tháng này</summary>
        public (decimal doanhThuHomNay, int soDonHomNay, decimal doanhThuThangNay) GetTongQuanNhanh()
        {
            string sql = @"SELECT 
                (SELECT IFNULL(SUM(ThanhToanThucTe),0) FROM HoaDon WHERE TrangThai='DaThanhToan' AND DATE(NgayThanhToan)=CURDATE()) AS DoanhThuHomNay,
                (SELECT COUNT(*) FROM HoaDon WHERE TrangThai='DaThanhToan' AND DATE(NgayThanhToan)=CURDATE()) AS SoDonHomNay,
                (SELECT IFNULL(SUM(ThanhToanThucTe),0) FROM HoaDon WHERE TrangThai='DaThanhToan' AND YEAR(NgayThanhToan)=YEAR(CURDATE()) AND MONTH(NgayThanhToan)=MONTH(CURDATE())) AS DoanhThuThangNay";

            DataTable dt = DatabaseHelper.ExecuteQuery(sql);
            if (dt.Rows.Count == 0) return (0, 0, 0);

            var row = dt.Rows[0];
            return (
                Convert.ToDecimal(row["DoanhThuHomNay"]),
                Convert.ToInt32(row["SoDonHomNay"]),
                Convert.ToDecimal(row["DoanhThuThangNay"])
            );
        }

        /// <summary>Doanh thu theo từng nhân viên (đánh giá hiệu suất)</summary>
        public DataTable GetDoanhThuTheoNhanVien(DateTime tuNgay, DateTime denNgay)
        {
            string sql = @"SELECT nv.HoTen, COUNT(hd.MaHD) AS SoHoaDon, SUM(hd.ThanhToanThucTe) AS TongDoanhThu
                           FROM HoaDon hd
                           JOIN NhanVien nv ON hd.MaNV = nv.MaNV
                           WHERE hd.TrangThai = 'DaThanhToan'
                           AND hd.NgayThanhToan BETWEEN @tuNgay AND @denNgay
                           GROUP BY nv.MaNV, nv.HoTen
                           ORDER BY TongDoanhThu DESC";

            var pars = new[]
            {
                new MySqlParameter("@tuNgay", tuNgay.Date),
                new MySqlParameter("@denNgay", denNgay.Date.AddDays(1).AddSeconds(-1))
            };

            return DatabaseHelper.ExecuteQuery(sql, pars);
        }
    }
}
