using System;
using System.Collections.Generic;
using System.Data;
using CafeManagement.Models;
using MySql.Data.MySqlClient;

namespace CafeManagement.DAL
{
    public class DatBanDAL
    {
        // Lấy danh sách đặt bàn (chỉ những lượt còn hiệu lực: chờ xác nhận / đã xác nhận)
        public List<DatBan> GetDangCho()
        {
            string sql = @"
                SELECT db.*, b.TenBan, nv.HoTen AS TenNV
                FROM DatBan db
                JOIN Ban b ON db.MaBan = b.MaBan
                LEFT JOIN NhanVien nv ON db.MaNV = nv.MaNV
                WHERE db.TrangThai IN ('ChoXacNhan', 'DaXacNhan')
                ORDER BY db.ThoiGianDat ASC";
            return MapList(DatabaseHelper.ExecuteQuery(sql));
        }

        // Lấy toàn bộ lịch sử đặt bàn (kèm đã hủy / đã nhận bàn) để tra cứu
        public List<DatBan> GetAll()
        {
            string sql = @"
                SELECT db.*, b.TenBan, nv.HoTen AS TenNV
                FROM DatBan db
                JOIN Ban b ON db.MaBan = b.MaBan
                LEFT JOIN NhanVien nv ON db.MaNV = nv.MaNV
                ORDER BY db.ThoiGianDat DESC";
            return MapList(DatabaseHelper.ExecuteQuery(sql));
        }

        // Lấy lượt đặt bàn còn hiệu lực của 1 bàn cụ thể (nếu có)
        public DatBan? GetDatBanHienTaiCuaBan(int maBan)
        {
            string sql = @"
                SELECT db.*, b.TenBan, nv.HoTen AS TenNV
                FROM DatBan db
                JOIN Ban b ON db.MaBan = b.MaBan
                LEFT JOIN NhanVien nv ON db.MaNV = nv.MaNV
                WHERE db.MaBan = @maBan AND db.TrangThai IN ('ChoXacNhan', 'DaXacNhan')
                ORDER BY db.ThoiGianDat ASC
                LIMIT 1";
            var pars = new[] { new MySqlParameter("@maBan", maBan) };
            var list = MapList(DatabaseHelper.ExecuteQuery(sql, pars));
            return list.Count > 0 ? list[0] : null;
        }

        public long ThemDatBan(DatBan db)
        {
            string sql = @"
                INSERT INTO DatBan (MaBan, TenKhach, SoDienThoai, SoNguoi, ThoiGianDat, GhiChu, TrangThai, MaNV)
                VALUES (@maBan, @tenKhach, @sdt, @soNguoi, @thoiGian, @ghiChu, @trangThai, @maNV)";
            var pars = new[]
            {
                new MySqlParameter("@maBan", db.MaBan),
                new MySqlParameter("@tenKhach", db.TenKhach),
                new MySqlParameter("@sdt", db.SoDienThoai),
                new MySqlParameter("@soNguoi", db.SoNguoi),
                new MySqlParameter("@thoiGian", db.ThoiGianDat),
                new MySqlParameter("@ghiChu", string.IsNullOrWhiteSpace(db.GhiChu) ? DBNull.Value : db.GhiChu),
                new MySqlParameter("@trangThai", db.TrangThai),
                new MySqlParameter("@maNV", db.MaNV.HasValue ? db.MaNV.Value : DBNull.Value)
            };
            long id = DatabaseHelper.ExecuteInsertReturnId(sql, pars);

            // Đánh dấu bàn sang trạng thái "Đã đặt trước"
            new BanDAL().CapNhatTrangThaiBan(db.MaBan, "DaDat");

            return id;
        }

        public bool CapNhatDatBan(DatBan db)
        {
            string sql = @"
                UPDATE DatBan
                SET TenKhach=@tenKhach, SoDienThoai=@sdt, SoNguoi=@soNguoi,
                    ThoiGianDat=@thoiGian, GhiChu=@ghiChu
                WHERE MaDatBan=@maDatBan";
            var pars = new[]
            {
                new MySqlParameter("@tenKhach", db.TenKhach),
                new MySqlParameter("@sdt", db.SoDienThoai),
                new MySqlParameter("@soNguoi", db.SoNguoi),
                new MySqlParameter("@thoiGian", db.ThoiGianDat),
                new MySqlParameter("@ghiChu", string.IsNullOrWhiteSpace(db.GhiChu) ? DBNull.Value : db.GhiChu),
                new MySqlParameter("@maDatBan", db.MaDatBan)
            };
            return DatabaseHelper.ExecuteNonQuery(sql, pars) > 0;
        }

        public bool CapNhatTrangThai(int maDatBan, string trangThaiMoi)
        {
            string sql = "UPDATE DatBan SET TrangThai=@tt WHERE MaDatBan=@id";
            var pars = new[]
            {
                new MySqlParameter("@tt", trangThaiMoi),
                new MySqlParameter("@id", maDatBan)
            };
            return DatabaseHelper.ExecuteNonQuery(sql, pars) > 0;
        }

        // Hủy đặt bàn -> đồng thời trả bàn về trạng thái Trống (nếu bàn không có hóa đơn đang phục vụ)
        public bool HuyDatBan(int maDatBan, int maBan)
        {
            bool ok = CapNhatTrangThai(maDatBan, "DaHuy");
            if (ok) new BanDAL().CapNhatTrangThaiBan(maBan, "Trong");
            return ok;
        }

        // Khách đã đến nhận bàn -> đánh dấu đã nhận, bàn chuyển sang Đang sử dụng khi mở order
        public bool XacNhanNhanBan(int maDatBan)
        {
            return CapNhatTrangThai(maDatBan, "DaNhanBan");
        }

        public bool XoaDatBan(int maDatBan)
        {
            string sql = "DELETE FROM DatBan WHERE MaDatBan=@id";
            var pars = new[] { new MySqlParameter("@id", maDatBan) };
            return DatabaseHelper.ExecuteNonQuery(sql, pars) > 0;
        }

        private static List<DatBan> MapList(DataTable dt)
        {
            var list = new List<DatBan>();
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new DatBan
                {
                    MaDatBan = Convert.ToInt32(row["MaDatBan"]),
                    MaBan = Convert.ToInt32(row["MaBan"]),
                    TenBan = row["TenBan"]?.ToString(),
                    TenKhach = row["TenKhach"].ToString() ?? string.Empty,
                    SoDienThoai = row["SoDienThoai"].ToString() ?? string.Empty,
                    SoNguoi = row["SoNguoi"] != DBNull.Value ? Convert.ToInt32(row["SoNguoi"]) : 1,
                    ThoiGianDat = Convert.ToDateTime(row["ThoiGianDat"]),
                    GhiChu = row["GhiChu"]?.ToString(),
                    TrangThai = row["TrangThai"].ToString() ?? "ChoXacNhan",
                    MaNV = row["MaNV"] != DBNull.Value ? Convert.ToInt32(row["MaNV"]) : null,
                    TenNV = row["TenNV"]?.ToString(),
                    NgayTao = row["NgayTao"] != DBNull.Value ? Convert.ToDateTime(row["NgayTao"]) : null
                });
            }
            return list;
        }
    }
}
