using System;
using System.Collections.Generic;
using System.Data;
using CafeManagement.Models;
using MySql.Data.MySqlClient;

namespace CafeManagement.DAL
{
    public class HoaDonDAL
    {
        public HoaDon? GetHoaDonDangPhucVuTheoBan(int maBan)
        {
            string sql = @"SELECT hd.*, b.TenBan, nv.HoTen AS TenNV
                           FROM HoaDon hd
                           JOIN Ban b ON hd.MaBan = b.MaBan
                           JOIN NhanVien nv ON hd.MaNV = nv.MaNV
                           WHERE hd.MaBan = @maBan AND hd.TrangThai = 'DangPhucVu'
                           LIMIT 1";
            var pars = new[] { new MySqlParameter("@maBan", maBan) };
            DataTable dt = DatabaseHelper.ExecuteQuery(sql, pars);
            if (dt.Rows.Count == 0) return null;
            return MapRow(dt.Rows[0]);
        }

        public HoaDon? GetById(int maHD)
        {
            string sql = @"SELECT hd.*, b.TenBan, nv.HoTen AS TenNV
                           FROM HoaDon hd
                           JOIN Ban b ON hd.MaBan = b.MaBan
                           JOIN NhanVien nv ON hd.MaNV = nv.MaNV
                           WHERE hd.MaHD = @maHD";
            var pars = new[] { new MySqlParameter("@maHD", maHD) };
            DataTable dt = DatabaseHelper.ExecuteQuery(sql, pars);
            if (dt.Rows.Count == 0) return null;
            return MapRow(dt.Rows[0]);
        }

        public long TaoHoaDonMoi(int maBan, int maNV)
        {
            string sql = @"INSERT INTO HoaDon (MaBan, MaNV, NgayLap, TongTien, TrangThai)
                            VALUES (@maBan, @maNV, NOW(), 0, 'DangPhucVu')";
            var pars = new[]
            {
                new MySqlParameter("@maBan", maBan),
                new MySqlParameter("@maNV", maNV)
            };
            long maHD = DatabaseHelper.ExecuteInsertReturnId(sql, pars);

            new BanDAL().CapNhatTrangThaiBan(maBan, "DangSuDung");

            return maHD;
        }

        public List<ChiTietHoaDon> GetChiTiet(int maHD)
        {
            string sql = @"SELECT ct.*, sp.TenSP
                           FROM ChiTietHoaDon ct
                           JOIN SanPham sp ON ct.MaSP = sp.MaSP
                           WHERE ct.MaHD = @maHD
                           ORDER BY ct.MaCTHD";
            var pars = new[] { new MySqlParameter("@maHD", maHD) };
            DataTable dt = DatabaseHelper.ExecuteQuery(sql, pars);

            var list = new List<ChiTietHoaDon>();
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new ChiTietHoaDon
                {
                    MaCTHD = Convert.ToInt32(row["MaCTHD"]),
                    MaHD = Convert.ToInt32(row["MaHD"]),
                    MaSP = Convert.ToInt32(row["MaSP"]),
                    TenSP = row["TenSP"].ToString(),
                    SoLuong = Convert.ToInt32(row["SoLuong"]),
                    DonGia = Convert.ToDecimal(row["DonGia"]),
                    ThanhTien = Convert.ToDecimal(row["ThanhTien"]),
                    GhiChu = row["GhiChu"]?.ToString(),
                    TrangThaiMon = row["TrangThaiMon"].ToString() ?? "ChoCheBien"
                });
            }
            return list;
        }

        public void ThemMonVaoHoaDon(int maHD, int maSP, int soLuong, decimal donGia, string? ghiChu)
        {
            string sqlCheck = @"SELECT MaCTHD, SoLuong FROM ChiTietHoaDon 
                                 WHERE MaHD=@maHD AND MaSP=@maSP AND IFNULL(GhiChu,'') = @ghiChu
                                 AND TrangThaiMon <> 'DaHuy'";
            var parsCheck = new[]
            {
                new MySqlParameter("@maHD", maHD),
                new MySqlParameter("@maSP", maSP),
                new MySqlParameter("@ghiChu", ghiChu ?? string.Empty)
            };
            DataTable dt = DatabaseHelper.ExecuteQuery(sqlCheck, parsCheck);

            if (dt.Rows.Count > 0)
            {
                int maCTHD = Convert.ToInt32(dt.Rows[0]["MaCTHD"]);
                int soLuongCu = Convert.ToInt32(dt.Rows[0]["SoLuong"]);
                int soLuongMoi = soLuongCu + soLuong;
                decimal thanhTienMoi = soLuongMoi * donGia;

                string sqlUpdate = "UPDATE ChiTietHoaDon SET SoLuong=@sl, ThanhTien=@tt WHERE MaCTHD=@maCTHD";
                DatabaseHelper.ExecuteNonQuery(sqlUpdate, new[]
                {
                    new MySqlParameter("@sl", soLuongMoi),
                    new MySqlParameter("@tt", thanhTienMoi),
                    new MySqlParameter("@maCTHD", maCTHD)
                });
            }
            else
            {
                string sqlInsert = @"INSERT INTO ChiTietHoaDon (MaHD, MaSP, SoLuong, DonGia, ThanhTien, GhiChu, TrangThaiMon)
                                      VALUES (@maHD, @maSP, @sl, @gia, @tt, @ghiChu, 'ChoCheBien')";
                DatabaseHelper.ExecuteNonQuery(sqlInsert, new[]
                {
                    new MySqlParameter("@maHD", maHD),
                    new MySqlParameter("@maSP", maSP),
                    new MySqlParameter("@sl", soLuong),
                    new MySqlParameter("@gia", donGia),
                    new MySqlParameter("@tt", soLuong * donGia),
                    new MySqlParameter("@ghiChu", ghiChu ?? string.Empty)
                });
            }

            CapNhatTongTienHoaDon(maHD);
        }

        public void CapNhatSoLuongMon(int maCTHD, int soLuongMoi)
        {
            string sql = @"UPDATE ChiTietHoaDon SET SoLuong=@sl, ThanhTien = @sl * DonGia WHERE MaCTHD=@maCTHD";
            int maHD = LayMaHDTuChiTiet(maCTHD);
            DatabaseHelper.ExecuteNonQuery(sql, new[]
            {
                new MySqlParameter("@sl", soLuongMoi),
                new MySqlParameter("@maCTHD", maCTHD)
            });
            CapNhatTongTienHoaDon(maHD);
        }

        public void XoaMonKhoiHoaDon(int maCTHD)
        {
            int maHD = LayMaHDTuChiTiet(maCTHD);
            string sql = "DELETE FROM ChiTietHoaDon WHERE MaCTHD=@maCTHD";
            DatabaseHelper.ExecuteNonQuery(sql, new[] { new MySqlParameter("@maCTHD", maCTHD) });
            CapNhatTongTienHoaDon(maHD);
        }

        public void CapNhatTrangThaiMon(int maCTHD, string trangThaiMoi)
        {
            string sql = "UPDATE ChiTietHoaDon SET TrangThaiMon=@tt WHERE MaCTHD=@maCTHD";
            DatabaseHelper.ExecuteNonQuery(sql, new[]
            {
                new MySqlParameter("@tt", trangThaiMoi),
                new MySqlParameter("@maCTHD", maCTHD)
            });
        }

        private int LayMaHDTuChiTiet(int maCTHD)
        {
            string sql = "SELECT MaHD FROM ChiTietHoaDon WHERE MaCTHD=@maCTHD";
            object? result = DatabaseHelper.ExecuteScalar(sql, new[] { new MySqlParameter("@maCTHD", maCTHD) });
            return Convert.ToInt32(result);
        }

        private void CapNhatTongTienHoaDon(int maHD)
        {
            string sql = @"UPDATE HoaDon SET TongTien = (
                            SELECT IFNULL(SUM(ThanhTien),0) FROM ChiTietHoaDon 
                            WHERE MaHD=@maHD AND TrangThaiMon <> 'DaHuy')
                            WHERE MaHD=@maHD";
            DatabaseHelper.ExecuteNonQuery(sql, new[] { new MySqlParameter("@maHD", maHD) });
        }

        public bool ThanhToan(int maHD, decimal giamGia, decimal thanhToanThucTe, string hinhThucTT)
        {
            string sql = @"UPDATE HoaDon SET 
                NgayThanhToan = NOW(), GiamGia=@giamGia, ThanhToanThucTe=@thucTe,
                HinhThucTT=@httt, TrangThai='DaThanhToan'
                WHERE MaHD=@maHD";

            var pars = new[]
            {
                new MySqlParameter("@giamGia", giamGia),
                new MySqlParameter("@thucTe", thanhToanThucTe),
                new MySqlParameter("@httt", hinhThucTT),
                new MySqlParameter("@maHD", maHD)
            };

            int rows = DatabaseHelper.ExecuteNonQuery(sql, pars);

            if (rows > 0)
            {
                var hd = GetById(maHD);
                if (hd != null)
                    new BanDAL().CapNhatTrangThaiBan(hd.MaBan, "Trong");
                return true;
            }
            return false;
        }

        public bool HuyHoaDon(int maHD)
        {
            string sql = "UPDATE HoaDon SET TrangThai='DaHuy' WHERE MaHD=@maHD";
            int rows = DatabaseHelper.ExecuteNonQuery(sql, new[] { new MySqlParameter("@maHD", maHD) });
            if (rows > 0)
            {
                var hd = GetById(maHD);
                if (hd != null)
                    new BanDAL().CapNhatTrangThaiBan(hd.MaBan, "Trong");
                return true;
            }
            return false;
        }
        public List<HoaDon> GetDanhSachTheoNgay(DateTime tuNgay, DateTime denNgay)
        {
            string sql = @"SELECT hd.*, b.TenBan, nv.HoTen AS TenNV
                           FROM HoaDon hd
                           JOIN Ban b ON hd.MaBan = b.MaBan
                           JOIN NhanVien nv ON hd.MaNV = nv.MaNV
                           WHERE hd.TrangThai = 'DaThanhToan'
                           AND hd.NgayThanhToan BETWEEN @tuNgay AND @denNgay
                           ORDER BY hd.NgayThanhToan DESC";

            var pars = new[]
            {
                new MySqlParameter("@tuNgay", tuNgay.Date),
                new MySqlParameter("@denNgay", denNgay.Date.AddDays(1).AddSeconds(-1))
            };

            DataTable dt = DatabaseHelper.ExecuteQuery(sql, pars);
            var list = new List<HoaDon>();
            foreach (DataRow row in dt.Rows)
                list.Add(MapRow(row));
            return list;
        }

        private HoaDon MapRow(DataRow row)
        {
            return new HoaDon
            {
                MaHD = Convert.ToInt32(row["MaHD"]),
                MaBan = Convert.ToInt32(row["MaBan"]),
                TenBan = row["TenBan"]?.ToString(),
                MaNV = Convert.ToInt32(row["MaNV"]),
                TenNV = row["TenNV"]?.ToString(),
                NgayLap = Convert.ToDateTime(row["NgayLap"]),
                NgayThanhToan = row["NgayThanhToan"] != DBNull.Value ? Convert.ToDateTime(row["NgayThanhToan"]) : null,
                TongTien = Convert.ToDecimal(row["TongTien"]),
                GiamGia = Convert.ToDecimal(row["GiamGia"]),
                ThanhToanThucTe = Convert.ToDecimal(row["ThanhToanThucTe"]),
                TrangThai = row["TrangThai"].ToString() ?? "DangPhucVu",
                HinhThucTT = row["HinhThucTT"]?.ToString() ?? "TienMat",
                GhiChu = row["GhiChu"]?.ToString()
            };
        }
    }
}
