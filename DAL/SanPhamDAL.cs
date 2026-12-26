using System;
using System.Collections.Generic;
using System.Data;
using CafeManagement.Models;
using MySql.Data.MySqlClient;

namespace CafeManagement.DAL
{
    public class SanPhamDAL
    {
        public List<SanPham> GetAll(bool chiLayDangBan = false)
        {
            string sql = @"SELECT sp.*, lsp.TenLoai 
                           FROM SanPham sp
                           JOIN LoaiSanPham lsp ON sp.MaLoai = lsp.MaLoai";
            if (chiLayDangBan) sql += " WHERE sp.TrangThai = 1";
            sql += " ORDER BY lsp.MaLoai, sp.TenSP";

            DataTable dt = DatabaseHelper.ExecuteQuery(sql);
            var list = new List<SanPham>();
            foreach (DataRow row in dt.Rows)
                list.Add(MapRow(row));
            return list;
        }

        public List<SanPham> TimKiem(string tuKhoa, int maLoai = 0)
        {
            string sql = @"SELECT sp.*, lsp.TenLoai 
                           FROM SanPham sp
                           JOIN LoaiSanPham lsp ON sp.MaLoai = lsp.MaLoai
                           WHERE sp.TrangThai = 1 AND sp.TenSP LIKE @tuKhoa";
            if (maLoai > 0) sql += " AND sp.MaLoai = @maLoai";
            sql += " ORDER BY sp.TenSP";

            var parList = new List<MySqlParameter> { new MySqlParameter("@tuKhoa", $"%{tuKhoa}%") };
            if (maLoai > 0) parList.Add(new MySqlParameter("@maLoai", maLoai));

            DataTable dt = DatabaseHelper.ExecuteQuery(sql, parList.ToArray());
            var list = new List<SanPham>();
            foreach (DataRow row in dt.Rows)
                list.Add(MapRow(row));
            return list;
        }

        public List<LoaiSanPham> GetAllLoai()
        {
            string sql = "SELECT * FROM LoaiSanPham ORDER BY MaLoai";
            DataTable dt = DatabaseHelper.ExecuteQuery(sql);
            var list = new List<LoaiSanPham>();
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new LoaiSanPham
                {
                    MaLoai = Convert.ToInt32(row["MaLoai"]),
                    TenLoai = row["TenLoai"].ToString() ?? string.Empty,
                    GhiChu = row["GhiChu"]?.ToString()
                });
            }
            return list;
        }

        public long ThemSanPham(SanPham sp)
        {
            string sql = @"INSERT INTO SanPham (TenSP, MaLoai, DonGia, DonViTinh, HinhAnh, MoTa, TrangThai)
                            VALUES (@ten, @maLoai, @gia, @dvt, @hinh, @moTa, @trangThai)";
            var pars = new[]
            {
                new MySqlParameter("@ten", sp.TenSP),
                new MySqlParameter("@maLoai", sp.MaLoai),
                new MySqlParameter("@gia", sp.DonGia),
                new MySqlParameter("@dvt", sp.DonViTinh),
                new MySqlParameter("@hinh", sp.HinhAnh ?? string.Empty),
                new MySqlParameter("@moTa", sp.MoTa ?? string.Empty),
                new MySqlParameter("@trangThai", sp.TrangThai)
            };
            return DatabaseHelper.ExecuteInsertReturnId(sql, pars);
        }

        public bool CapNhatSanPham(SanPham sp)
        {
            string sql = @"UPDATE SanPham SET 
                TenSP=@ten, MaLoai=@maLoai, DonGia=@gia, DonViTinh=@dvt, 
                HinhAnh=@hinh, MoTa=@moTa, TrangThai=@trangThai
                WHERE MaSP=@maSP";
            var pars = new[]
            {
                new MySqlParameter("@ten", sp.TenSP),
                new MySqlParameter("@maLoai", sp.MaLoai),
                new MySqlParameter("@gia", sp.DonGia),
                new MySqlParameter("@dvt", sp.DonViTinh),
                new MySqlParameter("@hinh", sp.HinhAnh ?? string.Empty),
                new MySqlParameter("@moTa", sp.MoTa ?? string.Empty),
                new MySqlParameter("@trangThai", sp.TrangThai),
                new MySqlParameter("@maSP", sp.MaSP)
            };
            return DatabaseHelper.ExecuteNonQuery(sql, pars) > 0;
        }

        public bool XoaSanPham(int maSP)
        {
            string sqlCheck = "SELECT COUNT(*) FROM ChiTietHoaDon WHERE MaSP = @maSP";
            object? count = DatabaseHelper.ExecuteScalar(sqlCheck, new[] { new MySqlParameter("@maSP", maSP) });

            if (Convert.ToInt32(count) > 0)
            {
                string sqlUpdate = "UPDATE SanPham SET TrangThai = 0 WHERE MaSP = @maSP";
                return DatabaseHelper.ExecuteNonQuery(sqlUpdate, new[] { new MySqlParameter("@maSP", maSP) }) > 0;
            }
            else
            {
                string sqlDelete = "DELETE FROM SanPham WHERE MaSP = @maSP";
                return DatabaseHelper.ExecuteNonQuery(sqlDelete, new[] { new MySqlParameter("@maSP", maSP) }) > 0;
            }
        }

        private SanPham MapRow(DataRow row)
        {
            return new SanPham
            {
                MaSP = Convert.ToInt32(row["MaSP"]),
                TenSP = row["TenSP"].ToString() ?? string.Empty,
                MaLoai = Convert.ToInt32(row["MaLoai"]),
                TenLoai = row["TenLoai"]?.ToString(),
                DonGia = Convert.ToDecimal(row["DonGia"]),
                DonViTinh = row["DonViTinh"]?.ToString() ?? "Ly",
                HinhAnh = row["HinhAnh"]?.ToString(),
                MoTa = row["MoTa"]?.ToString(),
                TrangThai = Convert.ToBoolean(Convert.ToInt32(row["TrangThai"]))
            };
        }
    }
}
