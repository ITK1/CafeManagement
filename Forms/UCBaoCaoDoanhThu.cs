using System;
using System.Windows.Forms;
using CafeManagement.DAL;

namespace CafeManagement.Forms
{
    public partial class UCBaoCaoDoanhThu : UserControl
    {
        private readonly BaoCaoDAL _bcDAL = new();

        public UCBaoCaoDoanhThu()
        {
            InitializeComponent();
        }

        private void UCBaoCaoDoanhThu_Load(object? sender, EventArgs e)
        {
            SetupGridColumns();

            dtpTuNgay.Value = DateTime.Now.AddDays(-30);
            dtpDenNgay.Value = DateTime.Now;

            LoadTongQuanNhanh();
            LoadBaoCao();
        }

        private void SetupGridColumns()
        {
            dgvDoanhThuNgay.Columns.Clear();
            dgvDoanhThuNgay.Columns.Add(new DataGridViewTextBoxColumn { Name = "Ngay", HeaderText = "Ngày", Width = 150 });
            dgvDoanhThuNgay.Columns.Add(new DataGridViewTextBoxColumn { Name = "SoHoaDon", HeaderText = "Số hóa đơn", Width = 150 });
            dgvDoanhThuNgay.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "TongDoanhThu", HeaderText = "Tổng doanh thu", Width = 200,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight }
            });

            dgvSanPhamBanChay.Columns.Clear();
            dgvSanPhamBanChay.Columns.Add(new DataGridViewTextBoxColumn { Name = "TenSP", HeaderText = "Tên sản phẩm", Width = 250 });
            dgvSanPhamBanChay.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "DonGia", HeaderText = "Đơn giá", Width = 120,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight }
            });
            dgvSanPhamBanChay.Columns.Add(new DataGridViewTextBoxColumn { Name = "TongSoLuongBan", HeaderText = "SL đã bán", Width = 120 });
            dgvSanPhamBanChay.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "TongTienThu", HeaderText = "Tổng tiền thu", Width = 180,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight }
            });
        }

        private void LoadTongQuanNhanh()
        {
            try
            {
                var (doanhThuHomNay, soDonHomNay, doanhThuThangNay) = _bcDAL.GetTongQuanNhanh();
                lblCard1Value.Text = $"{doanhThuHomNay:N0} đ";
                lblCard2Value.Text = $"{soDonHomNay}";
                lblCard3Value.Text = $"{doanhThuThangNay:N0} đ";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải tổng quan: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadBaoCao()
        {
            try
            {
                // Tab 1: Doanh thu theo ngày
                var dsDoanhThu = _bcDAL.GetDoanhThuTheoNgay(dtpTuNgay.Value, dtpDenNgay.Value);
                dgvDoanhThuNgay.Rows.Clear();
                foreach (var dt in dsDoanhThu)
                    dgvDoanhThuNgay.Rows.Add(dt.Ngay.ToString("dd/MM/yyyy"), dt.SoHoaDon, dt.TongDoanhThu);

                // Tab 2: Sản phẩm bán chạy
                var dsSanPham = _bcDAL.GetSanPhamBanChay(dtpTuNgay.Value, dtpDenNgay.Value, 20);
                dgvSanPhamBanChay.Rows.Clear();
                foreach (var sp in dsSanPham)
                    dgvSanPhamBanChay.Rows.Add(sp.TenSP, sp.DonGia, sp.TongSoLuongBan, sp.TongTienThu);

                // Tab 3: Doanh thu theo nhân viên
                var dtNhanVien = _bcDAL.GetDoanhThuTheoNhanVien(dtpTuNgay.Value, dtpDenNgay.Value);
                dgvNhanVien.DataSource = dtNhanVien;
                if (dgvNhanVien.Columns.Count > 0)
                {
                    dgvNhanVien.Columns["HoTen"].HeaderText = "Họ tên nhân viên";
                    dgvNhanVien.Columns["SoHoaDon"].HeaderText = "Số hóa đơn";
                    dgvNhanVien.Columns["TongDoanhThu"].HeaderText = "Tổng doanh thu";
                    dgvNhanVien.Columns["TongDoanhThu"].DefaultCellStyle.Format = "N0";
                    dgvNhanVien.Columns["TongDoanhThu"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải báo cáo: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXemBaoCao_Click(object? sender, EventArgs e)
        {
            if (dtpTuNgay.Value > dtpDenNgay.Value)
            {
                MessageBox.Show("Từ ngày không thể lớn hơn Đến ngày.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            LoadTongQuanNhanh();
            LoadBaoCao();
        }
    }
}
