using System;
using System.Collections.Generic;
using System.Data;
using CafeManagement.Models;
using MySql.Data.MySqlClient;

namespace CafeManagement.DAL
{
    public class BanDAL
    {
        public List<Ban> GetAll()
        {
            string sql = @"
                SELECT b.*, kv.TenKhuVuc,
                       hd.MaHD AS MaHDHienTai, hd.TongTien AS TongTienHienTai, hd.NgayLap AS GioVaoHienTai
                FROM Ban b
                JOIN KhuVuc kv ON b.MaKhuVuc = kv.MaKhuVuc
                LEFT JOIN HoaDon hd ON b.MaBan = hd.MaBan AND hd.TrangThai = 'DangPhucVu'
                ORDER BY b.MaKhuVuc, b.MaBan";

            DataTable dt = DatabaseHelper.ExecuteQuery(sql);
            var list = new List<Ban>();
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new Ban
                {
                    MaBan = Convert.ToInt32(row["MaBan"]),
                    TenBan = row["TenBan"].ToString() ?? string.Empty,
                    MaKhuVuc = Convert.ToInt32(row["MaKhuVuc"]),
                    TenKhuVuc = row["TenKhuVuc"].ToString(),
                    SoGhe = Convert.ToInt32(row["SoGhe"]),
                    TrangThai = row["TrangThai"].ToString() ?? "Trong",
                    ViTriX = Convert.ToInt32(row["ViTriX"]),
                    ViTriY = Convert.ToInt32(row["ViTriY"]),
                    MaHDHienTai = row["MaHDHienTai"] != DBNull.Value ? Convert.ToInt32(row["MaHDHienTai"]) : null,
                    TongTienHienTai = row["TongTienHienTai"] != DBNull.Value ? Convert.ToDecimal(row["TongTienHienTai"]) : 0,
                    GioVaoHienTai = row["GioVaoHienTai"] != DBNull.Value ? Convert.ToDateTime(row["GioVaoHienTai"]) : null
                });
            }
            return list;
        }

        public List<KhuVuc> GetAllKhuVuc()
        {
            string sql = "SELECT * FROM KhuVuc ORDER BY MaKhuVuc";
            DataTable dt = DatabaseHelper.ExecuteQuery(sql);
            var list = new List<KhuVuc>();
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new KhuVuc
                {
                    MaKhuVuc = Convert.ToInt32(row["MaKhuVuc"]),
                    TenKhuVuc = row["TenKhuVuc"].ToString() ?? string.Empty,
                    GhiChu = row["GhiChu"]?.ToString()
                });
            }
            return list;
        }

        public bool CapNhatTrangThaiBan(int maBan, string trangThaiMoi)
        {
            string sql = "UPDATE Ban SET TrangThai = @tt WHERE MaBan = @maBan";
            var pars = new[]
            {
                new MySqlParameter("@tt", trangThaiMoi),
                new MySqlParameter("@maBan", maBan)
            };
            return DatabaseHelper.ExecuteNonQuery(sql, pars) > 0;
        }

        public long ThemBan(Ban ban)
        {
            string sql = @"INSERT INTO Ban (TenBan, MaKhuVuc, SoGhe, TrangThai, ViTriX, ViTriY)
                            VALUES (@ten, @maKV, @soGhe, 'Trong', @x, @y)";
            var pars = new[]
            {
                new MySqlParameter("@ten", ban.TenBan),
                new MySqlParameter("@maKV", ban.MaKhuVuc),
                new MySqlParameter("@soGhe", ban.SoGhe),
                new MySqlParameter("@x", ban.ViTriX),
                new MySqlParameter("@y", ban.ViTriY)
            };
            return DatabaseHelper.ExecuteInsertReturnId(sql, pars);
        }

        public bool CapNhatBan(Ban ban)
        {
            string sql = @"UPDATE Ban SET TenBan=@ten, MaKhuVuc=@maKV, SoGhe=@soGhe WHERE MaBan=@maBan";
            var pars = new[]
            {
                new MySqlParameter("@ten", ban.TenBan),
                new MySqlParameter("@maKV", ban.MaKhuVuc),
                new MySqlParameter("@soGhe", ban.SoGhe),
                new MySqlParameter("@maBan", ban.MaBan)
            };
            return DatabaseHelper.ExecuteNonQuery(sql, pars) > 0;
        }

        public bool XoaBan(int maBan)
        {
            string sql = "DELETE FROM Ban WHERE MaBan = @maBan";
            var pars = new[] { new MySqlParameter("@maBan", maBan) };
            return DatabaseHelper.ExecuteNonQuery(sql, pars) > 0;
        }

        public bool CapNhatViTri(int maBan, int x, int y)
        {
            string sql = "UPDATE Ban SET ViTriX=@x, ViTriY=@y WHERE MaBan=@maBan";
            var pars = new[]
            {
                new MySqlParameter("@x", x),
                new MySqlParameter("@y", y),
                new MySqlParameter("@maBan", maBan)
            };
            return DatabaseHelper.ExecuteNonQuery(sql, pars) > 0;
        }
    }
}
