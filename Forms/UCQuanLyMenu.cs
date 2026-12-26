using System;
using System.Linq;
using System.Windows.Forms;
using CafeManagement.DAL;
using CafeManagement.Models;

namespace CafeManagement.Forms
{
    public partial class UCQuanLyMenu : UserControl
    {
        private readonly SanPhamDAL _spDAL = new();
        private int _maSPDangSua = 0;

        public UCQuanLyMenu()
        {
            InitializeComponent();
        }

        private void UCQuanLyMenu_Load(object? sender, EventArgs e)
        {
            SetupGridColumns();
            LoadLoaiSanPham();
            LoadDanhSach();
        }

        private void SetupGridColumns()
        {
            dgvSanPham.Columns.Clear();
            dgvSanPham.Columns.Add(new DataGridViewTextBoxColumn { Name = "MaSP", HeaderText = "Mã", Width = 50 });
            dgvSanPham.Columns.Add(new DataGridViewTextBoxColumn { Name = "TenSP", HeaderText = "Tên sản phẩm", Width = 220 });
            dgvSanPham.Columns.Add(new DataGridViewTextBoxColumn { Name = "TenLoai", HeaderText = "Loại", Width = 150 });
            dgvSanPham.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "DonGia", HeaderText = "Đơn giá", Width = 110,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight }
            });
            dgvSanPham.Columns.Add(new DataGridViewTextBoxColumn { Name = "DonViTinh", HeaderText = "ĐVT", Width = 70 });
            dgvSanPham.Columns.Add(new DataGridViewTextBoxColumn { Name = "TrangThai", HeaderText = "Trạng thái", Width = 110 });
        }

        private void LoadLoaiSanPham()
        {
            var loaiList = _spDAL.GetAllLoai();

            cboLoaiFilter.Items.Clear();
            cboLoaiFilter.Items.Add("Tất cả loại");
            cboLoaiSP.Items.Clear();

            foreach (var loai in loaiList)
            {
                cboLoaiFilter.Items.Add(loai.TenLoai);
                cboLoaiSP.Items.Add(loai.TenLoai);
            }
            cboLoaiFilter.SelectedIndex = 0;
            if (cboLoaiSP.Items.Count > 0) cboLoaiSP.SelectedIndex = 0;
        }

        private void LoadDanhSach()
        {
            try
            {
                var list = _spDAL.GetAll();
                ApplyFilterAndBind(list);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách sản phẩm: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ApplyFilterAndBind(System.Collections.Generic.List<SanPham> source)
        {
            string tuKhoa = txtTimKiem.Text.Trim().ToLower();
            string loaiChon = cboLoaiFilter.SelectedItem?.ToString() ?? "Tất cả loại";

            var ketQua = source.Where(sp =>
                (loaiChon == "Tất cả loại" || sp.TenLoai == loaiChon) &&
                (string.IsNullOrEmpty(tuKhoa) || sp.TenSP.ToLower().Contains(tuKhoa))
            ).ToList();

            dgvSanPham.Rows.Clear();
            foreach (var sp in ketQua)
            {
                int idx = dgvSanPham.Rows.Add(sp.MaSP, sp.TenSP, sp.TenLoai, sp.DonGia, sp.DonViTinh,
                    sp.TrangThai ? "✅ Đang bán" : "⛔ Ngừng bán");

                if (!sp.TrangThai)
                    dgvSanPham.Rows[idx].DefaultCellStyle.ForeColor = System.Drawing.Color.Gray;
            }
        }

        private void txtTimKiem_TextChanged(object? sender, EventArgs e) => LoadDanhSach();

        private void cboLoaiFilter_SelectedIndexChanged(object? sender, EventArgs e) => LoadDanhSach();

        private void btnThem_Click(object? sender, EventArgs e)
        {
            _maSPDangSua = 0;
            lblFormTitle.Text = "Thêm sản phẩm mới";
            txtTenSP.Text = string.Empty;
            if (cboLoaiSP.Items.Count > 0) cboLoaiSP.SelectedIndex = 0;
            numDonGia.Value = 0;
            txtDvt.Text = "Ly";
            txtMoTa.Text = string.Empty;
            chkTrangThai.Checked = true;
            btnXoa.Visible = false;

            pnlForm.Visible = true;
            txtTenSP.Focus();
        }

        private void dgvSanPham_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            int maSP = Convert.ToInt32(dgvSanPham.Rows[e.RowIndex].Cells["MaSP"].Value);
            var sp = _spDAL.GetAll().FirstOrDefault(s => s.MaSP == maSP);
            if (sp == null) return;

            _maSPDangSua = sp.MaSP;
            lblFormTitle.Text = "Sửa sản phẩm";
            txtTenSP.Text = sp.TenSP;
            cboLoaiSP.SelectedItem = sp.TenLoai;
            numDonGia.Value = sp.DonGia;
            txtDvt.Text = sp.DonViTinh;
            txtMoTa.Text = sp.MoTa;
            chkTrangThai.Checked = sp.TrangThai;
            btnXoa.Visible = true;

            pnlForm.Visible = true;
        }

        private void btnLuu_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenSP.Text))
            {
                MessageBox.Show("Vui lòng nhập tên sản phẩm.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenSP.Focus();
                return;
            }

            if (cboLoaiSP.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn loại sản phẩm.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (numDonGia.Value <= 0)
            {
                MessageBox.Show("Đơn giá phải lớn hơn 0.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                numDonGia.Focus();
                return;
            }

            try
            {
                var loaiList = _spDAL.GetAllLoai();
                var loaiChon = loaiList.First(l => l.TenLoai == cboLoaiSP.SelectedItem!.ToString());

                var sp = new SanPham
                {
                    MaSP = _maSPDangSua,
                    TenSP = txtTenSP.Text.Trim(),
                    MaLoai = loaiChon.MaLoai,
                    DonGia = numDonGia.Value,
                    DonViTinh = string.IsNullOrWhiteSpace(txtDvt.Text) ? "Ly" : txtDvt.Text.Trim(),
                    MoTa = txtMoTa.Text.Trim(),
                    TrangThai = chkTrangThai.Checked
                };

                if (_maSPDangSua == 0)
                {
                    _spDAL.ThemSanPham(sp);
                    MessageBox.Show("Đã thêm sản phẩm mới thành công!", "Thành công",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    _spDAL.CapNhatSanPham(sp);
                    MessageBox.Show("Đã cập nhật sản phẩm thành công!", "Thành công",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                pnlForm.Visible = false;
                LoadDanhSach();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu sản phẩm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoa_Click(object? sender, EventArgs e)
        {
            if (_maSPDangSua == 0) return;

            var result = MessageBox.Show(
                "Bạn có chắc muốn xóa sản phẩm này?\n(Nếu đã có trong hóa đơn cũ, sản phẩm sẽ chỉ bị ẩn khỏi Menu)",
                "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                try
                {
                    _spDAL.XoaSanPham(_maSPDangSua);
                    MessageBox.Show("Đã xóa/ẩn sản phẩm thành công.", "Thành công",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    pnlForm.Visible = false;
                    LoadDanhSach();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xóa sản phẩm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnHuyForm_Click(object? sender, EventArgs e) => pnlForm.Visible = false;
    }
}
