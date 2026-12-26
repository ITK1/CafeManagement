using System;
using System.Linq;
using System.Windows.Forms;
using CafeManagement.DAL;

namespace CafeManagement.Forms
{
    public partial class UCLichSuHoaDon : UserControl
    {
        private readonly HoaDonDAL _hdDAL = new();

        public UCLichSuHoaDon()
        {
            InitializeComponent();
        }

        private void UCLichSuHoaDon_Load(object? sender, EventArgs e)
        {
            SetupGridColumns();

            dtpTuNgay.Value = DateTime.Now.AddDays(-7);
            dtpDenNgay.Value = DateTime.Now;

            LoadDanhSach();
        }

        private void SetupGridColumns()
        {
            dgvHoaDon.Columns.Clear();
            dgvHoaDon.Columns.Add(new DataGridViewTextBoxColumn { Name = "MaHD", HeaderText = "Mã HĐ", Width = 80 });
            dgvHoaDon.Columns.Add(new DataGridViewTextBoxColumn { Name = "TenBan", HeaderText = "Bàn", Width = 100 });
            dgvHoaDon.Columns.Add(new DataGridViewTextBoxColumn { Name = "TenNV", HeaderText = "Nhân viên", Width = 150 });
            dgvHoaDon.Columns.Add(new DataGridViewTextBoxColumn { Name = "NgayThanhToan", HeaderText = "Thời gian thanh toán", Width = 160 });
            dgvHoaDon.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "TongTien", HeaderText = "Tổng tiền hàng", Width = 130,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight }
            });
            dgvHoaDon.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "GiamGia", HeaderText = "Giảm giá", Width = 100,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight }
            });
            dgvHoaDon.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "ThanhToanThucTe", HeaderText = "Thực thu", Width = 130,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight, Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold) }
            });
            dgvHoaDon.Columns.Add(new DataGridViewTextBoxColumn { Name = "HinhThucTT", HeaderText = "Hình thức TT", Width = 110 });
        }

        private void LoadDanhSach()
        {
            try
            {
                var list = _hdDAL.GetDanhSachTheoNgay(dtpTuNgay.Value, dtpDenNgay.Value);

                dgvHoaDon.Rows.Clear();
                decimal tongDoanhThu = 0;

                foreach (var hd in list)
                {
                    string httt = hd.HinhThucTT == "TienMat" ? "Tiền mặt" : "Chuyển khoản";
                    dgvHoaDon.Rows.Add(hd.MaHD, hd.TenBan, hd.TenNV,
                        hd.NgayThanhToan?.ToString("dd/MM/yyyy HH:mm"), hd.TongTien, hd.GiamGia, hd.ThanhToanThucTe, httt);
                    tongDoanhThu += hd.ThanhToanThucTe;
                }

                lblTongSoHD.Text = $"Tổng số hóa đơn: {list.Count}";
                lblTongDoanhThu.Text = $"Tổng doanh thu: {tongDoanhThu:N0} đ";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải lịch sử hóa đơn: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnTimKiem_Click(object? sender, EventArgs e)
        {
            if (dtpTuNgay.Value > dtpDenNgay.Value)
            {
                MessageBox.Show("Từ ngày không thể lớn hơn Đến ngày.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            LoadDanhSach();
        }

        private void dgvHoaDon_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            XemChiTietHoaDon();
        }

        private void btnXemChiTiet_Click(object? sender, EventArgs e)
        {
            if (dgvHoaDon.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn 1 hóa đơn để xem chi tiết.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            XemChiTietHoaDon();
        }

        private void XemChiTietHoaDon()
        {
            if (dgvHoaDon.SelectedRows.Count == 0) return;

            int maHD = Convert.ToInt32(dgvHoaDon.SelectedRows[0].Cells["MaHD"].Value);
            var chiTiet = _hdDAL.GetChiTiet(maHD);

            string noiDung = $"HÓA ĐƠN: HD{maHD:D6}\n";
            noiDung += new string('-', 40) + "\n";
            foreach (var ct in chiTiet)
            {
                string trangThai = ct.TrangThaiMon == "DaHuy" ? " (Đã hủy)" : "";
                noiDung += $"{ct.TenSP,-25} x{ct.SoLuong,-3} {ct.ThanhTien:N0}đ{trangThai}\n";
            }
            noiDung += new string('-', 40) + "\n";

            decimal tong = chiTiet.Where(c => c.TrangThaiMon != "DaHuy").Sum(c => c.ThanhTien);
            noiDung += $"Tổng cộng: {tong:N0} đ";

            MessageBox.Show(noiDung, "Chi tiết hóa đơn", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
