using System;

namespace CafeManagement.Models
{
    public class ChucVu
    {
        public int MaChucVu { get; set; }
        public string TenChucVu { get; set; } = string.Empty;
        public string? GhiChu { get; set; }
    }

    public class NhanVien
    {
        public int MaNV { get; set; }
        public string HoTen { get; set; } = string.Empty;
        public string TenDangNhap { get; set; } = string.Empty;
        public string MatKhau { get; set; } = string.Empty;
        public int MaChucVu { get; set; }
        public string? TenChucVu { get; set; }     
        public string? SoDienThoai { get; set; }
        public string? DiaChi { get; set; }
        public DateTime? NgaySinh { get; set; }
        public string? GioiTinh { get; set; }
        public decimal Luong { get; set; }
        public DateTime? NgayVaoLam { get; set; }
        public bool TrangThai { get; set; } = true;
        public string? HinhAnh { get; set; }
    }

    public class KhuVuc
    {
        public int MaKhuVuc { get; set; }
        public string TenKhuVuc { get; set; } = string.Empty;
        public string? GhiChu { get; set; }
    }

    public class Ban
    {
        public int MaBan { get; set; }
        public string TenBan { get; set; } = string.Empty;
        public int MaKhuVuc { get; set; }
        public string? TenKhuVuc { get; set; }
        public int SoGhe { get; set; } = 4;
        public string TrangThai { get; set; } = "Trong"; // Trong, DangSuDung, DaDat
        public int ViTriX { get; set; }
        public int ViTriY { get; set; }

        // Thông tin bổ sung khi đang sử dụng (load kèm theo khi hiển thị sơ đồ)
        public int? MaHDHienTai { get; set; }
        public decimal TongTienHienTai { get; set; }
        public DateTime? GioVaoHienTai { get; set; }
    }

    public class LoaiSanPham
    {
        public int MaLoai { get; set; }
        public string TenLoai { get; set; } = string.Empty;
        public string? GhiChu { get; set; }
    }

    public class DatBan
    {
        public int MaDatBan { get; set; }
        public int MaBan { get; set; }
        public string? TenBan { get; set; }
        public string TenKhach { get; set; } = string.Empty;
        public string SoDienThoai { get; set; } = string.Empty;
        public int SoNguoi { get; set; } = 1;
        public DateTime ThoiGianDat { get; set; }
        public string? GhiChu { get; set; }
        public string TrangThai { get; set; } = "ChoXacNhan"; // ChoXacNhan, DaXacNhan, DaNhanBan, DaHuy
        public int? MaNV { get; set; }
        public string? TenNV { get; set; }
        public DateTime? NgayTao { get; set; }
    }

    public class SanPham
    {
        public int MaSP { get; set; }
        public string TenSP { get; set; } = string.Empty;
        public int MaLoai { get; set; }
        public string? TenLoai { get; set; }
        public decimal DonGia { get; set; }
        public string DonViTinh { get; set; } = "Ly";
        public string? HinhAnh { get; set; }
        public string? MoTa { get; set; }
        public bool TrangThai { get; set; } = true;
    }

    public class HoaDon
    {
        public int MaHD { get; set; }
        public int MaBan { get; set; }
        public string? TenBan { get; set; }
        public int MaNV { get; set; }
        public string? TenNV { get; set; }
        public DateTime NgayLap { get; set; }
        public DateTime? NgayThanhToan { get; set; }
        public decimal TongTien { get; set; }
        public decimal GiamGia { get; set; }
        public decimal ThanhToanThucTe { get; set; }
        public string TrangThai { get; set; } = "DangPhucVu";
        public string HinhThucTT { get; set; } = "TienMat";
        public string? GhiChu { get; set; }
    }

    public class ChiTietHoaDon
    {
        public int MaCTHD { get; set; }
        public int MaHD { get; set; }
        public int MaSP { get; set; }
        public string? TenSP { get; set; }
        public int SoLuong { get; set; } = 1;
        public decimal DonGia { get; set; }
        public decimal ThanhTien { get; set; }
        public string? GhiChu { get; set; }
        public string TrangThaiMon { get; set; } = "ChoCheBien";
    }

    public class DoanhThuNgay
    {
        public DateTime Ngay { get; set; }
        public int SoHoaDon { get; set; }
        public decimal TongDoanhThu { get; set; }
    }

    public class SanPhamBanChay
    {
        public int MaSP { get; set; }
        public string TenSP { get; set; } = string.Empty;
        public decimal DonGia { get; set; }
        public int TongSoLuongBan { get; set; }
        public decimal TongTienThu { get; set; }
    }
}
