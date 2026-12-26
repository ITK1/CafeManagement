using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using CafeManagement.BUS;
using CafeManagement.Models;
using CafeManagement.Utils;

namespace CafeManagement.Forms
{
    public partial class FrmOrder : Form
    {
        private readonly int _maBan;
        private readonly string _tenBan;
        private readonly OrderBUS _orderBUS = new OrderBUS();
        private int _maHD;
        private List<SanPham> _danhSachSanPham = new();

        public FrmOrder(int maBan, string tenBan)
        {
            InitializeComponent();
            _maBan = maBan;
            _tenBan = tenBan;
            this.Load += FrmOrder_Load;
            this.KeyDown += (s, e) => { if (e.KeyCode == Keys.Escape) this.Close(); };
        }

        private void FrmOrder_Load(object? sender, EventArgs e)
        {
            lblTenBan.Text = $"🪑 {_tenBan}";

            var screen = Screen.FromControl(this).WorkingArea;
            int formW = Math.Min(1200, (int)(screen.Width * 0.95));
            int formH = Math.Min(750, (int)(screen.Height * 0.92));
            this.ClientSize = new Size(formW, formH);
            this.Location = new Point(
                screen.Left + (screen.Width - formW) / 2,
                screen.Top + (screen.Height - formH) / 2);

            pnlMenuArea.Width = Math.Min(620, (int)(formW * 0.52));

            pnlBottom.SizeChanged += (s2, e2) =>
            {
                btnThanhToan.Location = new Point(
                    pnlBottom.ClientSize.Width - btnThanhToan.Width - 10,
                    pnlBottom.ClientSize.Height - btnThanhToan.Height - 8);
            };

            try
            {
                LoadLoaiSanPham();
                LoadMenu();
                KiemTraHoaDonHienTai();
                SetupGridColumns();
                LoadChiTietHoaDon();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void KiemTraHoaDonHienTai()
        {
            _maHD = _orderBUS.GetHoaDonDangPhucVu(_maBan);
        }

        private void LoadLoaiSanPham()
        {
            var loaiList = _orderBUS.GetLoaiSanPham();
            cboLoaiMon.Items.Clear();
            cboLoaiMon.Items.Add("Tất cả");
            foreach (var loai in loaiList)
                cboLoaiMon.Items.Add(loai.TenLoai);
            cboLoaiMon.SelectedIndex = 0;
        }

        private void LoadMenu()
        {
            _danhSachSanPham = _orderBUS.GetSanPhamDangBan();
            VeMenu(_danhSachSanPham);
        }

        private void VeMenu(List<SanPham> list)
        {
            flpMenu.Controls.Clear();
            foreach (var sp in list)
            {
                flpMenu.Controls.Add(TaoTheSanPham(sp));
            }
        }

        private Panel TaoTheSanPham(SanPham sp)
        {
            var panel = new Panel
            {
                Size = new Size(170, 110),
                Margin = new Padding(8),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Cursor = Cursors.Hand,
                Tag = sp
            };

            var lblTen = new Label
            {
                Text = sp.TenSP,
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(62, 39, 35),
                Location = new Point(10, 10),
                Size = new Size(150, 45),
                BackColor = Color.Transparent
            };

            var lblGia = new Label
            {
                Text = $"{sp.DonGia:N0} đ",
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = Color.FromArgb(211, 47, 47),
                Location = new Point(10, 60),
                Size = new Size(150, 25),
                BackColor = Color.Transparent
            };

            var lblDvt = new Label
            {
                Text = $"/ {sp.DonViTinh}",
                Font = new Font("Segoe UI", 8.5F),
                ForeColor = Color.Gray,
                Location = new Point(10, 85),
                Size = new Size(150, 18),
                BackColor = Color.Transparent
            };

            panel.Controls.Add(lblTen);
            panel.Controls.Add(lblGia);
            panel.Controls.Add(lblDvt);

            panel.Click += (s, e) => ThemMonVaoOrder(sp);
            foreach (Control c in panel.Controls)
                c.Click += (s, e) => ThemMonVaoOrder(sp);

            return panel;
        }

        private void SetupGridColumns()
        {
            dgvChiTiet.Columns.Clear();
            dgvChiTiet.AutoGenerateColumns = false;

            dgvChiTiet.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "MaCTHD",
                HeaderText = "ID",
                Visible = false
            });
            dgvChiTiet.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "TenSP",
                HeaderText = "Tên món",
                Width = 200,
                ReadOnly = true
            });
            dgvChiTiet.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "SoLuong",
                HeaderText = "SL",
                Width = 60,
                ReadOnly = false
            });
            dgvChiTiet.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "DonGia",
                HeaderText = "Đơn giá",
                Width = 100,
                ReadOnly = true,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight }
            });
            dgvChiTiet.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "ThanhTien",
                HeaderText = "Thành tiền",
                Width = 110,
                ReadOnly = true,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight }
            });
            dgvChiTiet.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "TrangThaiMon",
                HeaderText = "Trạng thái",
                Width = 100,
                ReadOnly = true
            });
            dgvChiTiet.Columns.Add(new DataGridViewButtonColumn
            {
                Name = "Xoa",
                HeaderText = "",
                Text = "🗑️ Xóa",
                UseColumnTextForButtonValue = true,
                Width = 70
            });
        }

        private void LoadChiTietHoaDon()
        {
            if (_maHD == 0)
            {
                dgvChiTiet.Rows.Clear();
                lblTongTien.Text = "0 đ";
                return;
            }

            var (chiTietAll, tongTien) = _orderBUS.GetChiTietVaTong(_maHD);
            dgvChiTiet.Rows.Clear();
            foreach (var ct in chiTietAll)
            {
                string trangThaiHienThi = ct.TrangThaiMon switch
                {
                    "ChoCheBien" => "⏳ Chờ pha chế",
                    "DaXong" => "✅ Đã xong",
                    "DaHuy" => "❌ Đã hủy",
                    _ => ct.TrangThaiMon
                };

                int rowIndex = dgvChiTiet.Rows.Add(ct.MaCTHD, ct.TenSP, ct.SoLuong, ct.DonGia, ct.ThanhTien, trangThaiHienThi);
                if (ct.TrangThaiMon == "DaHuy")
                    dgvChiTiet.Rows[rowIndex].DefaultCellStyle.ForeColor = Color.Gray;
            }
            lblTongTien.Text = $"{tongTien:N0} đ";
        }

        private void ThemMonVaoOrder(SanPham sp)
        {
            try
            {
                if (_maHD == 0)
                    _maHD = _orderBUS.TaoHoaDonMoi(_maBan, UserSession.CurrentUser!.MaNV);

                _orderBUS.ThemMonVaoHoaDon(_maHD, sp.MaSP, sp.DonGia);
                LoadChiTietHoaDon();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm món: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvChiTiet_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            if (dgvChiTiet.Columns[e.ColumnIndex].Name == "Xoa")
            {
                var maCTHD = Convert.ToInt32(dgvChiTiet.Rows[e.RowIndex].Cells["MaCTHD"].Value);
                var result = MessageBox.Show("Xóa món này khỏi đơn?", "Xác nhận",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        _orderBUS.XoaMonKhoiHoaDon(maCTHD);
                        LoadChiTietHoaDon();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi khi xóa món: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void dgvChiTiet_CellEndEdit(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (dgvChiTiet.Columns[e.ColumnIndex].Name != "SoLuong") return;

            try
            {
                var maCTHD = Convert.ToInt32(dgvChiTiet.Rows[e.RowIndex].Cells["MaCTHD"].Value);
                var giaTriMoi = dgvChiTiet.Rows[e.RowIndex].Cells["SoLuong"].Value?.ToString();

                if (!int.TryParse(giaTriMoi, out int soLuongMoi) || soLuongMoi <= 0)
                {
                    MessageBox.Show("Số lượng phải là số nguyên lớn hơn 0.", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    LoadChiTietHoaDon();
                    return;
                }

                _orderBUS.CapNhatSoLuongMon(maCTHD, soLuongMoi);
                LoadChiTietHoaDon();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật số lượng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                LoadChiTietHoaDon();
            }
        }

        private void cboLoaiMon_SelectedIndexChanged(object? sender, EventArgs e) => ApplyFilter();

        private void txtTimKiem_TextChanged(object? sender, EventArgs e) => ApplyFilter();

        private void ApplyFilter()
        {
            string tuKhoa = txtTimKiem.Text.Trim().ToLower();
            string loaiChon = cboLoaiMon.SelectedItem?.ToString() ?? "Tất cả";

            var ketQua = _danhSachSanPham.Where(sp =>
                (loaiChon == "Tất cả" || sp.TenLoai == loaiChon) &&
                (string.IsNullOrEmpty(tuKhoa) || sp.TenSP.ToLower().Contains(tuKhoa))
            ).ToList();

            VeMenu(ketQua);
        }

        private void btnThanhToan_Click(object? sender, EventArgs e)
        {
            if (_maHD == 0)
            {
                MessageBox.Show("Bàn chưa có món nào để thanh toán.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var chiTietList = _orderBUS.GetChiTietChuaHuy(_maHD);
            if (chiTietList.Count == 0)
            {
                MessageBox.Show("Đơn hàng không có món nào hợp lệ để thanh toán.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal tongTien = chiTietList.Sum(c => c.ThanhTien);

            using var frmThanhToan = new FrmThanhToan(_maHD, _tenBan, tongTien, chiTietList);
            if (frmThanhToan.ShowDialog() == DialogResult.OK)
            {
                MessageBox.Show("Thanh toán thành công! Cảm ơn quý khách.", "Hoàn tất",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
        }

        private void btnInTamTinh_Click(object? sender, EventArgs e)
        {
            if (_maHD == 0)
            {
                MessageBox.Show("Bàn chưa có món nào.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var chiTietList = _orderBUS.GetChiTietChuaHuy(_maHD);
            if (chiTietList.Count == 0)
            {
                MessageBox.Show("Không có món nào để in.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal tongTien = chiTietList.Sum(c => c.ThanhTien);
            _orderBUS.InPhieuTamTinh(_tenBan, chiTietList, tongTien);
        }

        private void btnHuyBan_Click(object? sender, EventArgs e)
        {
            if (_maHD == 0)
            {
                this.Close();
                return;
            }

            var result = MessageBox.Show(
                "Bạn có chắc muốn HỦY toàn bộ đơn hàng của bàn này?\nHành động này không thể hoàn tác.",
                "Xác nhận hủy bàn", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                try
                {
                    _orderBUS.HuyHoaDon(_maHD);
                    this.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi hủy bàn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnClose_Click(object? sender, EventArgs e) => this.Close();
    }
}