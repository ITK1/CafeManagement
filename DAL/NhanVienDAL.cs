using System;
using System.Collections.Generic;
using System.Data;
using CafeManagement.Models;
using MySql.Data.MySqlClient;

namespace CafeManagement.DAL
{
    public class NhanVienDAL
    {
        public NhanVien? DangNhap(string tenDangNhap, string matKhauHash)
        {
            string sql = @"SELECT nv.*, cv.TenChucVu 
                           FROM NhanVien nv
                           JOIN ChucVu cv ON nv.MaChucVu = cv.MaChucVu
                           WHERE nv.TenDangNhap = @tdn AND nv.MatKhau = @mk AND nv.TrangThai = 1";

            var pars = new[]
            {
                new MySqlParameter("@tdn", tenDangNhap),
                new MySqlParameter("@mk", matKhauHash)
            };

            DataTable dt = DatabaseHelper.ExecuteQuery(sql, pars);
            if (dt.Rows.Count == 0) return null;

            return MapRow(dt.Rows[0]);
        }

        public List<NhanVien> GetAll()
        {
            string sql = @"SELECT nv.*, cv.TenChucVu 
                           FROM NhanVien nv
                           JOIN ChucVu cv ON nv.MaChucVu = cv.MaChucVu
                           ORDER BY nv.MaNV";
            DataTable dt = DatabaseHelper.ExecuteQuery(sql);

            var list = new List<NhanVien>();
            foreach (DataRow row in dt.Rows)
                list.Add(MapRow(row));
            return list;
        }

        public bool KiemTraTrungTenDangNhap(string tenDangNhap, int maNVBoQua = 0)
        {
            string sql = "SELECT COUNT(*) FROM NhanVien WHERE TenDangNhap = @tdn AND MaNV <> @maNV";
            var pars = new[]
            {
                new MySqlParameter("@tdn", tenDangNhap),
                new MySqlParameter("@maNV", maNVBoQua)
            };
            object? result = DatabaseHelper.ExecuteScalar(sql, pars);
            return Convert.ToInt32(result) > 0;
        }

        public long ThemNhanVien(NhanVien nv)
        {
            string sql = @"INSERT INTO NhanVien 
                (HoTen, TenDangNhap, MatKhau, MaChucVu, SoDienThoai, DiaChi, NgaySinh, GioiTinh, Luong, NgayVaoLam, TrangThai)
                VALUES (@hoTen, @tdn, @mk, @maCV, @sdt, @diaChi, @ngaySinh, @gioiTinh, @luong, @ngayVaoLam, @trangThai)";

            var pars = new[]
            {
                new MySqlParameter("@hoTen", nv.HoTen),
                new MySqlParameter("@tdn", nv.TenDangNhap),
                new MySqlParameter("@mk", nv.MatKhau),
                new MySqlParameter("@maCV", nv.MaChucVu),
                new MySqlParameter("@sdt", nv.SoDienThoai ?? string.Empty),
                new MySqlParameter("@diaChi", nv.DiaChi ?? string.Empty),
                new MySqlParameter("@ngaySinh", nv.NgaySinh ?? (object)DBNull.Value),
                new MySqlParameter("@gioiTinh", nv.GioiTinh ?? string.Empty),
                new MySqlParameter("@luong", nv.Luong),
                new MySqlParameter("@ngayVaoLam", nv.NgayVaoLam ?? (object)DateTime.Now),
                new MySqlParameter("@trangThai", nv.TrangThai)
            };

            return DatabaseHelper.ExecuteInsertReturnId(sql, pars);
        }

        public bool CapNhatNhanVien(NhanVien nv)
        {
            string sql = @"UPDATE NhanVien SET 
                HoTen=@hoTen, MaChucVu=@maCV, SoDienThoai=@sdt, DiaChi=@diaChi,
                NgaySinh=@ngaySinh, GioiTinh=@gioiTinh, Luong=@luong, TrangThai=@trangThai
                WHERE MaNV=@maNV";

            var pars = new[]
            {
                new MySqlParameter("@hoTen", nv.HoTen),
                new MySqlParameter("@maCV", nv.MaChucVu),
                new MySqlParameter("@sdt", nv.SoDienThoai ?? string.Empty),
                new MySqlParameter("@diaChi", nv.DiaChi ?? string.Empty),
                new MySqlParameter("@ngaySinh", nv.NgaySinh ?? (object)DBNull.Value),
                new MySqlParameter("@gioiTinh", nv.GioiTinh ?? string.Empty),
                new MySqlParameter("@luong", nv.Luong),
                new MySqlParameter("@trangThai", nv.TrangThai),
                new MySqlParameter("@maNV", nv.MaNV)
            };

            return DatabaseHelper.ExecuteNonQuery(sql, pars) > 0;
        }

        public bool DoiMatKhau(int maNV, string matKhauHashMoi)
        {
            string sql = "UPDATE NhanVien SET MatKhau=@mk WHERE MaNV=@maNV";
            var pars = new[]
            {
                new MySqlParameter("@mk", matKhauHashMoi),
                new MySqlParameter("@maNV", maNV)
            };
            return DatabaseHelper.ExecuteNonQuery(sql, pars) > 0;
        }

        public bool XoaNhanVien(int maNV)
        {
            string sql = "UPDATE NhanVien SET TrangThai = 0 WHERE MaNV = @maNV";
            var pars = new[] { new MySqlParameter("@maNV", maNV) };
            return DatabaseHelper.ExecuteNonQuery(sql, pars) > 0;
        }

        private NhanVien MapRow(DataRow row)
        {
            return new NhanVien
            {
                MaNV = Convert.ToInt32(row["MaNV"]),
                HoTen = row["HoTen"].ToString() ?? string.Empty,
                TenDangNhap = row["TenDangNhap"].ToString() ?? string.Empty,
                MatKhau = row["MatKhau"].ToString() ?? string.Empty,
                MaChucVu = Convert.ToInt32(row["MaChucVu"]),
                TenChucVu = row["TenChucVu"].ToString(),
                SoDienThoai = row["SoDienThoai"]?.ToString(),
                DiaChi = row["DiaChi"]?.ToString(),
                NgaySinh = row["NgaySinh"] != DBNull.Value ? Convert.ToDateTime(row["NgaySinh"]) : null,
                GioiTinh = row["GioiTinh"]?.ToString(),
                Luong = Convert.ToDecimal(row["Luong"]),
                NgayVaoLam = row["NgayVaoLam"] != DBNull.Value ? Convert.ToDateTime(row["NgayVaoLam"]) : null,
                TrangThai = Convert.ToBoolean(Convert.ToInt32(row["TrangThai"])),
                HinhAnh = row["HinhAnh"]?.ToString()
            };
        }
    }
}
