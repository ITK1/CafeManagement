using System;
using System.Linq;
using System.Windows.Forms;
using CafeManagement.DAL;
using CafeManagement.Models;
using CafeManagement.Utils;

namespace CafeManagement.Forms
{
    public partial class UCQuanLyNhanVien : UserControl
    {
        private readonly NhanVienDAL _nvDAL = new();
        private int _maNVDangSua = 0;

        
        private readonly (int Ma, string Ten)[] _chucVuList = { (1, "Admin"), (2, "QuanLy"), (3, "NhanVien") };

        public UCQuanLyNhanVien()
        {
            InitializeComponent();
        }

        private void UCQuanLyNhanVien_Load(object? sender, EventArgs e)
        {
            SetupGridColumns();
            LoadChucVu();
            LoadDanhSach();
        }

        private void SetupGridColumns()
        {
            dgvNhanVien.Columns.Clear();
            dgvNhanVien.Columns.Add(new DataGridViewTextBoxColumn { Name = "MaNV", HeaderText = "Mã", Width = 50 });
            dgvNhanVien.Columns.Add(new DataGridViewTextBoxColumn { Name = "HoTen", HeaderText = "Họ tên", Width = 180 });
            dgvNhanVien.Columns.Add(new DataGridViewTextBoxColumn { Name = "TenDangNhap", HeaderText = "Tên đăng nhập", Width = 130 });
            dgvNhanVien.Columns.Add(new DataGridViewTextBoxColumn { Name = "TenChucVu", HeaderText = "Chức vụ", Width = 100 });
            dgvNhanVien.Columns.Add(new DataGridViewTextBoxColumn { Name = "SoDienThoai", HeaderText = "SĐT", Width = 110 });
            dgvNhanVien.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Luong", HeaderText = "Lương", Width = 110,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight }
            });
            dgvNhanVien.Columns.Add(new DataGridViewTextBoxColumn { Name = "TrangThai", HeaderText = "Trạng thái", Width = 110 });
        }

        private void LoadChucVu()
        {
            cboChucVu.Items.Clear();
            foreach (var (_, ten) in _chucVuList)
                cboChucVu.Items.Add(ten);
        }

        private void LoadDanhSach()
        {
            try
            {
                var list = _nvDAL.GetAll();
                dgvNhanVien.Rows.Clear();
                foreach (var nv in list)
                {
                    int idx = dgvNhanVien.Rows.Add(nv.MaNV, nv.HoTen, nv.TenDangNhap, nv.TenChucVu,
                        nv.SoDienThoai, nv.Luong, nv.TrangThai ? "✅ Đang làm" : "⛔ Đã nghỉ");

                    if (!nv.TrangThai)
                        dgvNhanVien.Rows[idx].DefaultCellStyle.ForeColor = System.Drawing.Color.Gray;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách nhân viên: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThem_Click(object? sender, EventArgs e)
        {
            _maNVDangSua = 0;
            lblFormTitle.Text = "Thêm nhân viên mới";
            txtHoTen.Text = string.Empty;
            txtTenDangNhap.Text = string.Empty;
            txtTenDangNhap.Enabled = true;
            txtMatKhau.Text = string.Empty;
            lblGhiChuMK.Text = "* Bắt buộc nhập khi thêm mới";
            cboChucVu.SelectedIndex = 2;
            txtSdt.Text = string.Empty;
            numLuong.Value = 0;
            chkTrangThai.Checked = true;

            pnlForm.Visible = true;
            txtHoTen.Focus();
        }

        private void dgvNhanVien_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            int maNV = Convert.ToInt32(dgvNhanVien.Rows[e.RowIndex].Cells["MaNV"].Value);
            var nv = _nvDAL.GetAll().FirstOrDefault(n => n.MaNV == maNV);
            if (nv == null) return;

            _maNVDangSua = nv.MaNV;
            lblFormTitle.Text = "Sửa thông tin nhân viên";
            txtHoTen.Text = nv.HoTen;
            txtTenDangNhap.Text = nv.TenDangNhap;
            txtTenDangNhap.Enabled = false; 
            txtMatKhau.Text = string.Empty;
            lblGhiChuMK.Text = "* Để trống nếu không muốn đổi mật khẩu";
            cboChucVu.SelectedItem = nv.TenChucVu;
            txtSdt.Text = nv.SoDienThoai;
            numLuong.Value = nv.Luong;
            chkTrangThai.Checked = nv.TrangThai;

            pnlForm.Visible = true;
        }

        private void btnLuu_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtHoTen.Text))
            {
                MessageBox.Show("Vui lòng nhập họ tên.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtTenDangNhap.Text))
            {
                MessageBox.Show("Vui lòng nhập tên đăng nhập.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_maNVDangSua == 0 && string.IsNullOrWhiteSpace(txtMatKhau.Text))
            {
                MessageBox.Show("Vui lòng nhập mật khẩu cho nhân viên mới.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_maNVDangSua == 0 && _nvDAL.KiemTraTrungTenDangNhap(txtTenDangNhap.Text.Trim()))
            {
                MessageBox.Show("Tên đăng nhập đã tồn tại. Vui lòng chọn tên khác.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var chucVuChon = _chucVuList.First(c => c.Ten == cboChucVu.SelectedItem!.ToString());

                var nv = new NhanVien
                {
                    MaNV = _maNVDangSua,
                    HoTen = txtHoTen.Text.Trim(),
                    TenDangNhap = txtTenDangNhap.Text.Trim(),
                    MaChucVu = chucVuChon.Ma,
                    SoDienThoai = txtSdt.Text.Trim(),
                    Luong = numLuong.Value,
                    TrangThai = chkTrangThai.Checked,
                    NgayVaoLam = DateTime.Now
                };

                if (_maNVDangSua == 0)
                {
                    nv.MatKhau = SecurityHelper.HashPassword(txtMatKhau.Text);
                    _nvDAL.ThemNhanVien(nv);
                    MessageBox.Show("Đã thêm nhân viên mới thành công!", "Thành công",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    _nvDAL.CapNhatNhanVien(nv);

                    if (!string.IsNullOrWhiteSpace(txtMatKhau.Text))
                    {
                        string matKhauHashMoi = SecurityHelper.HashPassword(txtMatKhau.Text);
                        _nvDAL.DoiMatKhau(_maNVDangSua, matKhauHashMoi);
                    }

                    MessageBox.Show("Đã cập nhật thông tin nhân viên thành công!", "Thành công",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                pnlForm.Visible = false;
                LoadDanhSach();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu thông tin nhân viên: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnHuyForm_Click(object? sender, EventArgs e) => pnlForm.Visible = false;
    }
}
