using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using CafeManagement.DAL;
using CafeManagement.Models;
using CafeManagement.Utils;

namespace CafeManagement.Forms
{
    public partial class UCQuanLyBan : UserControl
    {
        private readonly BanDAL _banDAL = new();
        private readonly DatBanDAL _datBanDAL = new();
        private List<Ban> _danhSachBan = new();
        private List<KhuVuc> _danhSachKhuVuc = new();

        private int _maBanDangSua = 0;       // 0 = đang thêm mới bàn
        private Ban? _banDuocChon;            // bàn đang được chọn để đặt trước / sửa / xóa
        private int _maDatBanDangSua = 0;     // 0 = đang đặt mới, khác 0 = đang sửa lượt đặt

        public UCQuanLyBan()
        {
            InitializeComponent();
        }

        private void UCQuanLyBan_Load(object? sender, EventArgs e)
        {
            LoadKhuVuc();
            LoadDanhSachBan();
            timerAutoRefresh.Start();
        }

        // ============================== LOAD DỮ LIỆU ==============================

        private void LoadKhuVuc()
        {
            try
            {
                _danhSachKhuVuc = _banDAL.GetAllKhuVuc();

                cboKhuVuc.Items.Clear();
                cboKhuVuc.Items.Add("Tất cả khu vực");
                cboKhuVucForm.Items.Clear();

                foreach (var kv in _danhSachKhuVuc)
                {
                    cboKhuVuc.Items.Add(kv.TenKhuVuc);
                    cboKhuVucForm.Items.Add(kv.TenKhuVuc);
                }
                cboKhuVuc.SelectedIndex = 0;
                if (cboKhuVucForm.Items.Count > 0) cboKhuVucForm.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải khu vực: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadDanhSachBan()
        {
            try
            {
                _danhSachBan = _banDAL.GetAll();
                VeSoDoBan();
                LoadDanhSachDatBan();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải sơ đồ bàn: " + ex.Message + "\n\nKiểm tra XAMPP MySQL đã chạy chưa.",
                    "Lỗi kết nối", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadDanhSachDatBan()
        {
            try
            {
                var list = _datBanDAL.GetDangCho();
                dgvDatBan.Rows.Clear();
                foreach (var db in list)
                {
                    int idx = dgvDatBan.Rows.Add(
                        db.MaDatBan, db.TenBan, db.TenKhach, db.SoDienThoai, db.SoNguoi,
                        db.ThoiGianDat.ToString("HH:mm dd/MM"), TrangThaiDatBanText(db.TrangThai));

                    if (db.ThoiGianDat < DateTime.Now && db.TrangThai == "ChoXacNhan")
                        dgvDatBan.Rows[idx].DefaultCellStyle.ForeColor = Color.FromArgb(211, 47, 47);
                }
                lblSoLuongDatBan.Text = list.Count > 0 ? $"({list.Count} lượt đang chờ)" : "";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách đặt bàn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static string TrangThaiDatBanText(string trangThai) => trangThai switch
        {
            "DaXacNhan" => "✅ Đã xác nhận",
            "DaNhanBan" => "🪑 Đã nhận bàn",
            "DaHuy" => "❌ Đã hủy",
            _ => "⏳ Chờ xác nhận"
        };

        // ============================== SƠ ĐỒ BÀN ==============================

        private void VeSoDoBan()
        {
            flpBan.Controls.Clear();

            string khuVucLoc = cboKhuVuc.SelectedItem?.ToString() ?? "Tất cả khu vực";
            var listHienThi = khuVucLoc == "Tất cả khu vực"
                ? _danhSachBan
                : _danhSachBan.Where(b => b.TenKhuVuc == khuVucLoc).ToList();

            foreach (var ban in listHienThi)
            {
                flpBan.Controls.Add(TaoOBan(ban));
            }
        }

        private Panel TaoOBan(Ban ban)
        {
            Color mauNen = ban.TrangThai switch
            {
                "DangSuDung" => Color.FromArgb(244, 67, 54),
                "DaDat" => Color.FromArgb(255, 152, 0),
                _ => Color.FromArgb(76, 175, 80)
            };

            var panel = new Panel
            {
                Size = new Size(170, 150),
                Margin = new Padding(10),
                BackColor = mauNen,
                Cursor = Cursors.Hand,
                Tag = ban
            };

            var lblTen = new Label
            {
                Text = ban.TenBan,
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(10, 10),
                Size = new Size(150, 28),
                BackColor = Color.Transparent
            };

            var lblSoGhe = new Label
            {
                Text = $"👥 {ban.SoGhe} ghế",
                Font = new Font("Segoe UI", 9F),
                ForeColor = Color.White,
                Location = new Point(10, 42),
                Size = new Size(150, 20),
                BackColor = Color.Transparent
            };

            var lblTrangThai = new Label
            {
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(10, 64),
                Size = new Size(150, 20),
                BackColor = Color.Transparent
            };

            var lblThongTin = new Label
            {
                Font = new Font("Segoe UI", 8.5F),
                ForeColor = Color.White,
                Location = new Point(10, 86),
                Size = new Size(150, 40),
                BackColor = Color.Transparent
            };

            var btnTuyChon = new Button
            {
                Text = "⋮",
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(60, 50, 45),
                FlatStyle = FlatStyle.Flat,
                Location = new Point(132, 6),
                Size = new Size(30, 28),
                Cursor = Cursors.Hand,
                TabStop = false,
                TextAlign = ContentAlignment.MiddleCenter
            };
            btnTuyChon.FlatAppearance.BorderSize = 1;
            btnTuyChon.FlatAppearance.BorderColor = Color.White;
            btnTuyChon.FlatAppearance.MouseOverBackColor = Color.FromArgb(90, 75, 65);

            switch (ban.TrangThai)
            {
                case "DangSuDung":
                    lblTrangThai.Text = "🔴 Đang sử dụng";
                    if (ban.GioVaoHienTai.HasValue)
                    {
                        var thoiGian = DateTime.Now - ban.GioVaoHienTai.Value;
                        lblThongTin.Text = $"Vào: {ban.GioVaoHienTai:HH:mm}  ({(int)thoiGian.TotalMinutes} phút)\nTạm tính: {ban.TongTienHienTai:N0}đ";
                    }
                    break;
                case "DaDat":
                    lblTrangThai.Text = "🟠 Đã đặt trước";
                    var dat = _datBanDAL.GetDatBanHienTaiCuaBan(ban.MaBan);
                    if (dat != null)
                        lblThongTin.Text = $"{dat.TenKhach} - {dat.SoDienThoai}\nGiờ đến: {dat.ThoiGianDat:HH:mm dd/MM}";
                    break;
                default:
                    lblTrangThai.Text = "🟢 Bàn trống";
                    break;
            }

            panel.Controls.Add(lblTen);
            panel.Controls.Add(lblSoGhe);
            panel.Controls.Add(lblTrangThai);
            panel.Controls.Add(lblThongTin);
            panel.Controls.Add(btnTuyChon);

            // Click trái (trên panel hoặc các label con, trừ nút ⋮) -> mở order
            panel.Click += (s, e) => MoBan(ban);
            foreach (Control c in panel.Controls)
            {
                if (c != btnTuyChon)
                    c.Click += (s, e) => MoBan(ban);
            }

            // Click phải (chuột phải) ở bất kỳ đâu trên ô bàn -> mở menu tùy chọn ngay tại vị trí trỏ chuột
            void XuLyChuotPhai(object? s, MouseEventArgs e)
            {
                if (e.Button == MouseButtons.Right)
                    HienThiMenuTuyChon(ban, (Control)s!, new Point(e.X, e.Y));
            }
            panel.MouseUp += XuLyChuotPhai;
            foreach (Control c in panel.Controls)
            {
                if (c != btnTuyChon)
                    c.MouseUp += XuLyChuotPhai;
            }

            // Nút ⋮ -> luôn mở menu tùy chọn (click trái thông thường), hiện ngay dưới nút
            btnTuyChon.Click += (s, e) => HienThiMenuTuyChon(ban, btnTuyChon, new Point(0, btnTuyChon.Height));

            return panel;
        }

        private void HienThiMenuTuyChon(Ban ban, Control diemNeo, Point viTri)
        {
            var menu = new ContextMenuStrip { Font = new Font("Segoe UI", 10F) };

            menu.Items.Add("🛒 Mở order / Vào bàn", null, (s, e) => MoBan(ban));

            if (ban.TrangThai == "DaDat")
            {
                menu.Items.Add("❌ Hủy đặt bàn", null, (s, e) => HuyDatBanCuaBan(ban));
            }
            else if (ban.TrangThai == "Trong")
            {
                menu.Items.Add("📅 Đặt bàn trước", null, (s, e) => MoFormDatBan(ban));
            }

            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add("✏️ Sửa thông tin bàn", null, (s, e) => MoFormSuaBan(ban));
            menu.Items.Add("🗑️ Xóa bàn", null, (s, e) => XoaBan(ban));

            menu.Show(diemNeo, viTri);
        }

        private void MoBan(Ban ban)
        {
            // Nếu bàn đã được đặt trước và khách đến nhận bàn -> đánh dấu lượt đặt đã hoàn tất
            if (ban.TrangThai == "DaDat")
            {
                var dat = _datBanDAL.GetDatBanHienTaiCuaBan(ban.MaBan);
                if (dat != null)
                    _datBanDAL.XacNhanNhanBan(dat.MaDatBan);
            }

            using var frmOrder = new FrmOrder(ban.MaBan, ban.TenBan);
            frmOrder.ShowDialog();

            LoadDanhSachBan();
        }

        private void cboKhuVuc_SelectedIndexChanged(object? sender, EventArgs e) => VeSoDoBan();

        private void btnRefresh_Click(object? sender, EventArgs e) => LoadDanhSachBan();

        private void timerAutoRefresh_Tick(object? sender, EventArgs e) => LoadDanhSachBan();

        // ============================== THÊM / SỬA / XÓA BÀN ==============================

        private void btnThemBan_Click(object? sender, EventArgs e)
        {
            pnlDatBan.Visible = false;

            _maBanDangSua = 0;
            lblFormBanTitle.Text = "Thêm bàn mới";
            txtTenBan.Text = string.Empty;
            if (cboKhuVucForm.Items.Count > 0) cboKhuVucForm.SelectedIndex = 0;
            numSoGhe.Value = 4;
            btnXoaBan.Visible = false;

            pnlBan.Visible = true;
            txtTenBan.Focus();
        }

        private void MoFormSuaBan(Ban ban)
        {
            pnlDatBan.Visible = false;

            _maBanDangSua = ban.MaBan;
            lblFormBanTitle.Text = $"Sửa thông tin: {ban.TenBan}";
            txtTenBan.Text = ban.TenBan;
            cboKhuVucForm.SelectedItem = ban.TenKhuVuc;
            numSoGhe.Value = ban.SoGhe;
            btnXoaBan.Visible = true;

            pnlBan.Visible = true;
            txtTenBan.Focus();
        }

        private void btnLuuBan_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenBan.Text))
            {
                MessageBox.Show("Vui lòng nhập tên bàn.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenBan.Focus();
                return;
            }

            if (cboKhuVucForm.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn khu vực.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var khuVucChon = _danhSachKhuVuc.First(k => k.TenKhuVuc == cboKhuVucForm.SelectedItem!.ToString());

                var ban = new Ban
                {
                    MaBan = _maBanDangSua,
                    TenBan = txtTenBan.Text.Trim(),
                    MaKhuVuc = khuVucChon.MaKhuVuc,
                    SoGhe = (int)numSoGhe.Value
                };

                if (_maBanDangSua == 0)
                {
                    _banDAL.ThemBan(ban);
                    MessageBox.Show("Đã thêm bàn mới thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    _banDAL.CapNhatBan(ban);
                    MessageBox.Show("Đã cập nhật thông tin bàn thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                pnlBan.Visible = false;
                LoadDanhSachBan();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu bàn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoaBan_Click(object? sender, EventArgs e)
        {
            if (_maBanDangSua == 0) return;
            var ban = _danhSachBan.FirstOrDefault(b => b.MaBan == _maBanDangSua);
            if (ban == null) return;
            XoaBan(ban, dongFormSauKhiXoa: true);
        }

        private void XoaBan(Ban ban, bool dongFormSauKhiXoa = false)
        {
            if (ban.TrangThai == "DangSuDung")
            {
                MessageBox.Show("Không thể xóa bàn đang có khách sử dụng.\nVui lòng thanh toán hoặc hủy hóa đơn của bàn trước.",
                    "Không thể xóa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show(
                $"Bạn có chắc muốn xóa \"{ban.TenBan}\"?\nMọi lượt đặt bàn liên quan cũng sẽ bị xóa.",
                "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result != DialogResult.Yes) return;

            try
            {
                _banDAL.XoaBan(ban.MaBan);
                MessageBox.Show("Đã xóa bàn thành công.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                if (dongFormSauKhiXoa) pnlBan.Visible = false;
                LoadDanhSachBan();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi khi xóa bàn: " + ex.Message +
                    "\n\nLưu ý: bàn đã từng có hóa đơn (lịch sử) thường không thể xóa do ràng buộc dữ liệu.",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnHuyFormBan_Click(object? sender, EventArgs e) => pnlBan.Visible = false;

        // ============================== ĐẶT BÀN TRƯỚC ==============================

        private void MoFormDatBan(Ban ban)
        {
            pnlBan.Visible = false;

            _banDuocChon = ban;
            _maDatBanDangSua = 0;
            lblFormDatBanTitle.Text = $"Đặt trước - {ban.TenBan}";
            lblBanDaChon.Text = $"🪑 Bàn: {ban.TenBan}  ({ban.TenKhuVuc})";
            txtTenKhach.Text = string.Empty;
            txtSdtKhach.Text = string.Empty;
            decimal soNguoiGoiY = Math.Min(Math.Max((decimal)ban.SoGhe, 1), numSoNguoiDat.Maximum);
            numSoNguoiDat.Value = soNguoiGoiY;
            dtpThoiGianDat.Value = DateTime.Now.AddMinutes(30);
            txtGhiChuDat.Text = string.Empty;
            btnHuyDatBan.Visible = false;

            pnlDatBan.Visible = true;
            txtTenKhach.Focus();
        }

        private void btnLuuDatBan_Click(object? sender, EventArgs e)
        {
            if (_banDuocChon == null) return;

            if (string.IsNullOrWhiteSpace(txtTenKhach.Text))
            {
                MessageBox.Show("Vui lòng nhập tên khách đặt bàn.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenKhach.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtSdtKhach.Text))
            {
                MessageBox.Show("Vui lòng nhập số điện thoại khách.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSdtKhach.Focus();
                return;
            }

            try
            {
                var datBan = new DatBan
                {
                    MaDatBan = _maDatBanDangSua,
                    MaBan = _banDuocChon.MaBan,
                    TenKhach = txtTenKhach.Text.Trim(),
                    SoDienThoai = txtSdtKhach.Text.Trim(),
                    SoNguoi = (int)numSoNguoiDat.Value,
                    ThoiGianDat = dtpThoiGianDat.Value,
                    GhiChu = txtGhiChuDat.Text.Trim(),
                    MaNV = UserSession.CurrentUser?.MaNV
                };

                if (_maDatBanDangSua == 0)
                {
                    _datBanDAL.ThemDatBan(datBan);
                    MessageBox.Show("Đã đặt bàn trước thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    _datBanDAL.CapNhatDatBan(datBan);
                    MessageBox.Show("Đã cập nhật thông tin đặt bàn!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                pnlDatBan.Visible = false;
                LoadDanhSachBan();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu đặt bàn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnHuyDatBan_Click(object? sender, EventArgs e)
        {
            if (_maDatBanDangSua == 0 || _banDuocChon == null) return;

            var result = MessageBox.Show("Bạn có chắc muốn hủy lượt đặt bàn này?\nBàn sẽ được trả về trạng thái Trống.",
                "Xác nhận hủy", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result != DialogResult.Yes) return;

            try
            {
                _datBanDAL.HuyDatBan(_maDatBanDangSua, _banDuocChon.MaBan);
                MessageBox.Show("Đã hủy đặt bàn.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                pnlDatBan.Visible = false;
                LoadDanhSachBan();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi hủy đặt bàn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void HuyDatBanCuaBan(Ban ban)
        {
            var dat = _datBanDAL.GetDatBanHienTaiCuaBan(ban.MaBan);
            if (dat == null)
            {
                MessageBox.Show("Không tìm thấy lượt đặt bàn hiện tại của bàn này.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show(
                $"Hủy lượt đặt bàn của khách \"{dat.TenKhach}\" ({dat.SoDienThoai})?\nBàn sẽ được trả về trạng thái Trống.",
                "Xác nhận hủy", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result != DialogResult.Yes) return;

            try
            {
                _datBanDAL.HuyDatBan(dat.MaDatBan, ban.MaBan);
                LoadDanhSachBan();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi hủy đặt bàn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnHuyFormDatBan_Click(object? sender, EventArgs e) => pnlDatBan.Visible = false;

        // ============================== DANH SÁCH ĐẶT BÀN (panel dưới) ==============================

        private void dgvDatBan_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            int maDatBan = Convert.ToInt32(dgvDatBan.Rows[e.RowIndex].Cells["MaDatBan"].Value);
            var list = _datBanDAL.GetDangCho();
            var dat = list.FirstOrDefault(d => d.MaDatBan == maDatBan);
            if (dat == null) return;

            var ban = _danhSachBan.FirstOrDefault(b => b.MaBan == dat.MaBan);
            if (ban == null) return;

            pnlBan.Visible = false;

            _banDuocChon = ban;
            _maDatBanDangSua = dat.MaDatBan;
            lblFormDatBanTitle.Text = $"Sửa lượt đặt - {ban.TenBan}";
            lblBanDaChon.Text = $"🪑 Bàn: {ban.TenBan}  ({ban.TenKhuVuc})";
            txtTenKhach.Text = dat.TenKhach;
            txtSdtKhach.Text = dat.SoDienThoai;
            decimal soNguoiHienTai = Math.Min(Math.Max((decimal)dat.SoNguoi, 1), numSoNguoiDat.Maximum);
            numSoNguoiDat.Value = soNguoiHienTai;
            dtpThoiGianDat.Value = dat.ThoiGianDat;
            txtGhiChuDat.Text = dat.GhiChu ?? string.Empty;
            btnHuyDatBan.Visible = true;

            pnlDatBan.Visible = true;
        }

        private void btnRefreshDatBan_Click(object? sender, EventArgs e) => LoadDanhSachDatBan();
    }
}
