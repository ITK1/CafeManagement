using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Windows.Forms;
using CafeManagement.Models;
using CafeManagement.Utils;

namespace CafeManagement.Forms
{
    
    public static class HoaDonPrinter
    {
        private static List<ChiTietHoaDon> _currentChiTiet = new();
        private static string _currentTenBan = string.Empty;
        private static HoaDon? _currentHoaDon;
        private static decimal _currentGiamGia;
        private static decimal _currentThanhToanThucTe;
        private static string _currentHinhThucTT = "TienMat";
        private static bool _isPhieuTamTinh;

        public static void InHoaDon(HoaDon hoaDon, string tenBan, List<ChiTietHoaDon> chiTietList,
            decimal giamGia, decimal thanhToanThucTe, string hinhThucTT)
        {
            _currentHoaDon = hoaDon;
            _currentTenBan = tenBan;
            _currentChiTiet = chiTietList.Where(c => c.TrangThaiMon != "DaHuy").ToList();
            _currentGiamGia = giamGia;
            _currentThanhToanThucTe = thanhToanThucTe;
            _currentHinhThucTT = hinhThucTT;
            _isPhieuTamTinh = false;

            ThucHienInVaXemTruoc();
        }

        public static void InPhieuTamTinh(string tenBan, List<ChiTietHoaDon> chiTietList, decimal tongTien)
        {
            _currentHoaDon = null;
            _currentTenBan = tenBan;
            _currentChiTiet = chiTietList.Where(c => c.TrangThaiMon != "DaHuy").ToList();
            _currentGiamGia = 0;
            _currentThanhToanThucTe = tongTien;
            _isPhieuTamTinh = true;

            ThucHienInVaXemTruoc();
        }

        private static void ThucHienInVaXemTruoc()
        {
            try
            {
                var printDoc = new PrintDocument();
                printDoc.DefaultPageSettings.PaperSize = new PaperSize("Hoa Don 80mm", 315, 1100); 
                printDoc.PrintPage += PrintDoc_PrintPage;

                using var preview = new PrintPreviewDialog
                {
                    Document = printDoc,
                    Width = 500,
                    Height = 700,
                    StartPosition = FormStartPosition.CenterScreen,
                    Text = _isPhieuTamTinh ? "Xem trước - Phiếu tạm tính" : "Xem trước - Hóa đơn thanh toán"
                };

                preview.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi in hóa đơn: " + ex.Message + "\n\nVui lòng kiểm tra máy in đã kết nối.",
                    "Lỗi in ấn", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static void PrintDoc_PrintPage(object? sender, PrintPageEventArgs e)
        {
            Graphics g = e.Graphics!;
            float y = 10;
            float x = 10;
            float width = 295;

            Font fontTitle = new Font("Consolas", 14, FontStyle.Bold);
            Font fontNormal = new Font("Consolas", 9);
            Font fontBold = new Font("Consolas", 9, FontStyle.Bold);
            Font fontSmall = new Font("Consolas", 8);
            StringFormat centerFormat = new StringFormat { Alignment = StringAlignment.Center };
            StringFormat rightFormat = new StringFormat { Alignment = StringAlignment.Far };

            // ===== HEADER =====
            g.DrawString("CAFE MANAGER", fontTitle, Brushes.Black, x + width / 2, y, centerFormat);
            y += 24;
            g.DrawString("Quán Cà phê / Trà sữa", fontNormal, Brushes.Black, x + width / 2, y, centerFormat);
            y += 16;
            g.DrawString("ĐC: 123 Đường ABC, Quận 1, TP.HCM", fontSmall, Brushes.Black, x + width / 2, y, centerFormat);
            y += 14;
            g.DrawString("SĐT: 0900 000 000", fontSmall, Brushes.Black, x + width / 2, y, centerFormat);
            y += 18;

            DrawDashLine(g, x, y, width);
            y += 10;

            // ===== TITLE =====
            string tieuDe = _isPhieuTamTinh ? "PHIẾU TẠM TÍNH" : "HÓA ĐƠN THANH TOÁN";
            g.DrawString(tieuDe, fontBold, Brushes.Black, x + width / 2, y, centerFormat);
            y += 20;

            // ===== INFO =====
            g.DrawString($"Bàn: {_currentTenBan}", fontNormal, Brushes.Black, x, y);
            y += 14;

            if (!_isPhieuTamTinh && _currentHoaDon != null)
            {
                g.DrawString($"Mã HĐ: HD{_currentHoaDon.MaHD:D6}", fontNormal, Brushes.Black, x, y);
                y += 14;
                g.DrawString($"Nhân viên: {UserSession.CurrentUser?.HoTen}", fontNormal, Brushes.Black, x, y);
                y += 14;
            }

            g.DrawString($"Ngày: {DateTime.Now:dd/MM/yyyy HH:mm:ss}", fontNormal, Brushes.Black, x, y);
            y += 16;

            DrawDashLine(g, x, y, width);
            y += 10;

            // ===== TABLE HEADER =====
            g.DrawString("Tên món", fontBold, Brushes.Black, x, y);
            g.DrawString("SL", fontBold, Brushes.Black, x + 175, y);
            g.DrawString("T.Tiền", fontBold, Brushes.Black, x + width, y, rightFormat);
            y += 16;
            DrawDashLine(g, x, y, width);
            y += 8;

            
            foreach (var ct in _currentChiTiet)
            {
                
                string tenSP = ct.TenSP ?? string.Empty;
                if (tenSP.Length > 20) tenSP = tenSP.Substring(0, 20);

                g.DrawString(tenSP, fontNormal, Brushes.Black, x, y);
                g.DrawString(ct.SoLuong.ToString(), fontNormal, Brushes.Black, x + 175, y);
                g.DrawString($"{ct.ThanhTien:N0}", fontNormal, Brushes.Black, x + width, y, rightFormat);
                y += 14;

                bool tenQuaDai = (ct.TenSP ?? string.Empty).Length > 20;
                if (tenQuaDai || !string.IsNullOrEmpty(ct.GhiChu))
                {
                    string hauTo = tenQuaDai ? "..." : "đv";
                    g.DrawString($"  ({ct.DonGia:N0}đ/{hauTo})", fontSmall, Brushes.Gray, x, y);
                    y += 12;
                }
            }

            y += 4;
            DrawDashLine(g, x, y, width);
            y += 10;

          
            decimal tongTienHang = _currentChiTiet.Sum(c => c.ThanhTien);

            g.DrawString("Tổng tiền hàng:", fontNormal, Brushes.Black, x, y);
            g.DrawString($"{tongTienHang:N0} đ", fontNormal, Brushes.Black, x + width, y, rightFormat);
            y += 16;

            if (!_isPhieuTamTinh && _currentGiamGia > 0)
            {
                g.DrawString("Giảm giá:", fontNormal, Brushes.Black, x, y);
                g.DrawString($"-{_currentGiamGia:N0} đ", fontNormal, Brushes.Black, x + width, y, rightFormat);
                y += 16;
            }

            DrawDashLine(g, x, y, width);
            y += 10;

            string tongLabel = _isPhieuTamTinh ? "TẠM TÍNH:" : "THÀNH TIỀN:";
            g.DrawString(tongLabel, fontTitle, Brushes.Black, x, y);
            g.DrawString($"{_currentThanhToanThucTe:N0} đ", fontTitle, Brushes.Black, x + width, y, rightFormat);
            y += 28;

            if (!_isPhieuTamTinh)
            {
                string httt = _currentHinhThucTT == "TienMat" ? "Tiền mặt" : "Chuyển khoản";
                g.DrawString($"Hình thức TT: {httt}", fontNormal, Brushes.Black, x, y);
                y += 20;
            }

            DrawDashLine(g, x, y, width);
            y += 14;

           
            g.DrawString("Cảm ơn quý khách!", fontBold, Brushes.Black, x + width / 2, y, centerFormat);
            y += 16;
            g.DrawString("Hẹn gặp lại ❤", fontSmall, Brushes.Black, x + width / 2, y, centerFormat);

            e.HasMorePages = false;
        }

        private static void DrawDashLine(Graphics g, float x, float y, float width)
        {
            Pen dashPen = new Pen(Color.Black, 1);
            dashPen.DashStyle = System.Drawing.Drawing2D.DashStyle.Dash;
            g.DrawLine(dashPen, x, y, x + width, y);
        }
    }
}
