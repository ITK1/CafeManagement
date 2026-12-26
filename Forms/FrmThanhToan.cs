using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using CafeManagement.BUS;
using CafeManagement.Models;

namespace CafeManagement.Forms
{
    public partial class FrmThanhToan : Form
    {
        private readonly int _maHD;
        private readonly string _tenBan;
        private readonly decimal _tongTienHang;
        private readonly List<ChiTietHoaDon> _chiTietList;
        private readonly ThanhToanBUS _ttBUS = new ThanhToanBUS();

        public FrmThanhToan(int maHD, string tenBan, decimal tongTienHang, List<ChiTietHoaDon> chiTietList)
        {
            InitializeComponent();
            _maHD = maHD;
            _tenBan = tenBan;
            _tongTienHang = tongTienHang;
            _chiTietList = chiTietList;
            this.Load += FrmThanhToan_Load;
        }

        private void FrmThanhToan_Load(object? sender, EventArgs e)
        {
            lblTenBan2.Text = $"Bàn: {_tenBan}  |  Mã HĐ: HD{_maHD:D6}";

            lstMonAn.Items.Clear();
            foreach (var ct in _chiTietList)
            {
                lstMonAn.Items.Add($"{ct.TenSP,-25} x{ct.SoLuong,-3}  {ct.ThanhTien:N0} đ");
            }

            lblTongTienGiaTri.Text = $"{_tongTienHang:N0} đ";
            CapNhatThanhToan();
        }

        private void numGiamGia_ValueChanged(object? sender, EventArgs e) => CapNhatThanhToan();

        private void CapNhatThanhToan()
        {
            decimal phanTramGiam = numGiamGia.Value;
            var (soTienGiam, thanhToanThucTe) = _ttBUS.TinhToanThanhToan(_tongTienHang, phanTramGiam);
            lblThanhToanGiaTri.Text = $"{thanhToanThucTe:N0} đ";
        }

        private void btnXacNhan_Click(object? sender, EventArgs e)
        {
            try
            {
                decimal phanTramGiam = numGiamGia.Value;
                var (soTienGiam, thanhToanThucTe) = _ttBUS.TinhToanThanhToan(_tongTienHang, phanTramGiam);
                string hinhThucTT = rdoTienMat.Checked ? "TienMat" : "ChuyenKhoan";

                bool ketQua = _ttBUS.ThanhToan(_maHD, soTienGiam, thanhToanThucTe, hinhThucTT);

                if (ketQua)
                {
                    var hd = _ttBUS.GetHoaDon(_maHD);
                    if (hd != null)  // xử lý null
                        HoaDonPrinter.InHoaDon(hd, _tenBan, _chiTietList, soTienGiam, thanhToanThucTe, hinhThucTT);

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Thanh toán không thành công. Vui lòng thử lại.", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thanh toán: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnHuy_Click(object? sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}