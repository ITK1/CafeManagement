📋 Hệ Thống Quản Lý Quán Cafe - CafeManagement
📌 Tổng Quan
CafeManagement là phần mềm quản lý quán cà phê được xây dựng bằng C# WinForms theo kiến trúc 3 lớp (3-Tier Architecture). Hệ thống hỗ trợ quản lý bàn, gọi món, thanh toán, in hóa đơn và báo cáo doanh thu.

--------------------------------------------------------------------------------------------------------------------------------------------
🏗️ Kiến Trúc Phần Mềm 3 Lớp
Dự án được tổ chức theo mô hình 3-Tier Architecture:

text
┌─────────────────────────────────────────────────────────┐
│              PRESENTATION LAYER (GUI)                   │
│  ┌──────────┐  ┌───────────┐  ┌──────────────────┐    │
│  │FrmDangNhap│  │ FrmOrder  │  │  FrmThanhToan   │    │
│  └──────────┘  └───────────┘  └──────────────────┘    │
│  ┌─────────────────────────────────────────────────┐    │
│  │    UCQuanLyBan, UCQuanLyMenu, UCQuanLyNhanVien  │    │
│  └─────────────────────────────────────────────────┘    │
└──────────────────────┬──────────────────────────────────┘
                       │ Gọi
                       ▼
┌─────────────────────────────────────────────────────────┐
│              BUSINESS LOGIC LAYER (BUS)                 │
│  ┌────────────┐  ┌──────────────────┐  ┌────────────┐ │
│  │ OrderBUS   │  │  ThanhToanBUS    │  │NhanVienBUS │ │
│  └────────────┘  └──────────────────┘  └────────────┘ │
│  ┌─────────────────────────────────────────────────┐    │
│  │  Xử lý nghiệp vụ: Tính tiền, giảm giá, kiểm tra │    │
│  └─────────────────────────────────────────────────┘    │
└──────────────────────┬──────────────────────────────────┘
                       │ Gọi
                       ▼
┌─────────────────────────────────────────────────────────┐
│              DATA ACCESS LAYER (DAL)                    │
│  ┌────────────┐  ┌────────────┐  ┌──────────────────┐ │
│  │HoaDonDAL   │  │SanPhamDAL  │  │  NhanVienDAL    │ │
│  └────────────┘  └────────────┘  └──────────────────┘ │
│  ┌─────────────────────────────────────────────────┐    │
│  │  DatabaseHelper - Thực thi câu lệnh SQL thuần   │    │
│  └─────────────────────────────────────────────────┘    │
└──────────────────────┬──────────────────────────────────┘
                       │ Kết nối
                       ▼
┌─────────────────────────────────────────────────────────┐
│              DATABASE (MySQL / SQL Server)              │
│  ┌─────────────────────────────────────────────────┐    │
│  │  Tables: HoaDon, ChiTietHoaDon, SanPham, Ban... │    │
│  └─────────────────────────────────────────────────┘    │
└─────────────────────────────────────────────────────────┘

--------------------------------------------------------------------------------------------------------------------------------------------
Vai Trò Các Lớp:
Lớp	Vai Trò	Ví dụ trong dự án
Presentation (GUI)	Hiển thị giao diện, bắt sự kiện người dùng, KHÔNG chứa logic nghiệp vụ	FrmOrder, FrmThanhToan, FrmDangNhap
Business Logic (BUS)	Xử lý nghiệp vụ: tính tiền, kiểm tra tồn kho, giảm giá, in hóa đơn	OrderBUS, ThanhToanBUS, NhanVienBUS
Data Access (DAL)	Kết nối CSDL, thực thi câu lệnh SQL (CRUD), KHÔNG chứa logic tính toán	HoaDonDAL, SanPhamDAL, DatabaseHelper
Models	Định nghĩa cấu trúc dữ liệu, là "xe tải" vận chuyển dữ liệu giữa các tầng	SanPham, HoaDon, ChiTietHoaDon
🛠️ Công Nghệ Sử Dụng
Thành Phần	Công Nghệ
Ngôn ngữ lập trình	C# (.NET Framework / .NET Core)
Giao diện	Windows Forms (WinForms)
Cơ sở dữ liệu	MySQL / SQL Server
Kiến trúc	3-Tier Architecture (Presentation - Business - Data Access)
Thư viện kết nối	MySql.Data (MySQL Connector) hoặc System.Data.SqlClient
Bảo mật	Hash mật khẩu dùng SHA256 (SecurityHelper)
In ấn	HoaDonPrinter (in hóa đơn / phiếu tạm tính)

--------------------------------------------------------------------------------------------------------------------------------------------
📂 Cấu Trúc Thư Mục Dự Án
text
CafeManagement/
│
├── BUS/                                # Business Logic Layer
│   ├── OrderBUS.cs                     # Xử lý nghiệp vụ gọi món, quản lý đơn hàng
│   ├── ThanhToanBUS.cs                 # Xử lý thanh toán, giảm giá, in hóa đơn
│   └── NhanVienBUS.cs                  # Xử lý đăng nhập, phân quyền
│
├── DAL/                                # Data Access Layer
│   ├── DatabaseHelper.cs               # Kết nối và thực thi SQL
│   ├── HoaDonDAL.cs                    # CRUD hóa đơn, chi tiết hóa đơn
│   ├── SanPhamDAL.cs                   # CRUD sản phẩm, loại sản phẩm
│   ├── NhanVienDAL.cs                  # CRUD nhân viên, đăng nhập
│   └── BanDAL.cs                       # CRUD bàn, cập nhật trạng thái
│
├── Forms/                              # Presentation Layer (GUI)
│   ├── FrmDangNhap.cs                  # Màn hình đăng nhập
│   ├── FrmMain.cs                      # Màn hình chính (MDI Container)
│   ├── FrmOrder.cs                     # Màn hình gọi món theo bàn
│   ├── FrmThanhToan.cs                 # Màn hình thanh toán
│   ├── UCQuanLyBan.cs                  # UserControl quản lý bàn
│   ├── UCQuanLyMenu.cs                 # UserControl quản lý thực đơn
│   └── UCQuanLyNhanVien.cs             # UserControl quản lý nhân viên
│
├── Models/                             # Đối tượng dùng chung (Entities)
│   └── Models.cs                       # SanPham, LoaiSanPham, HoaDon, ChiTietHoaDon, NhanVien, Ban
│
├── Utils/                              # Tiện ích hỗ trợ
│   ├── SecurityHelper.cs               # Hash mật khẩu (SHA256)
│   └── UserSession.cs                  # Lưu thông tin người dùng hiện tại
│
├── SQL/                                # Scripts cơ sở dữ liệu
│   └── Script_Database.sql             # Tạo bảng, dữ liệu mẫu
│
├── HoaDonPrinter.cs                    # In hóa đơn / phiếu tạm tính
├── App.config                          # Cấu hình kết nối Database
└── README.md                           # Tài liệu tổng quan (file này)

--------------------------------------------------------------------------------------------------------------------------------------------
🚀 Tính Năng Chính
1. Đăng Nhập & Phân Quyền (FrmDangNhap)
Nhập tên đăng nhập và mật khẩu (hash SHA256).

Phân biệt vai trò: Admin (quản lý) và Nhân viên (bán hàng).

Lưu thông tin người dùng hiện tại vào UserSession.

2. Quản Lý Bàn (UCQuanLyBan)
Hiển thị danh sách bàn theo sơ đồ.

Đổi trạng thái bàn: Trống ↔ Đang sử dụng.

Nhấn vào bàn đang sử dụng để mở FrmOrder.

3. Gọi Món (FrmOrder)
Lọc món theo loại và tìm kiếm.

Nhấn vào món để thêm vào đơn hàng (tự động tạo hóa đơn mới).

Sửa số lượng trực tiếp trên lưới (dgvChiTiet).

Xóa món khỏi đơn hàng.

Hiển thị tổng tiền tức thời.

In phiếu tạm tính (HoaDonPrinter.InPhieuTamTinh).

Hủy bàn (xóa toàn bộ đơn hàng).

4. Thanh Toán (FrmThanhToan)
Hiển thị danh sách món đã gọi.

Áp dụng giảm giá theo phần trăm (%).

Chọn hình thức thanh toán: Tiền mặt hoặc Chuyển khoản.

In hóa đơn sau khi thanh toán thành công (HoaDonPrinter.InHoaDon).

Cập nhật trạng thái bàn thành Trống.

5. Quản Lý Thực Đơn (UCQuanLyMenu)
Thêm, sửa, xóa sản phẩm.

Quản lý loại sản phẩm (đồ uống, thức ăn...).

Tìm kiếm sản phẩm theo tên hoặc loại.

6. Quản Lý Nhân Viên (UCQuanLyNhanVien)
Thêm, sửa, xóa nhân viên.

Phân quyền (Admin / Staff).

7. Báo Cáo Doanh Thu (UCBaoCaoDoanhThu)
Xem doanh thu theo ngày, tháng, năm.

In báo cáo.

8. Lịch Sử Hóa Đơn (UCLichSuHoaDon)
Xem danh sách hóa đơn đã thanh toán.

Tìm kiếm theo mã hóa đơn, ngày, nhân viên.


--------------------------------------------------------------------------------------------------------------------------------------------
🔑 Đoạn Code Cốt Lõi
Kết nối Database (App.config + DatabaseHelper)
App.config:

xml
<connectionStrings>
    <add name="CafeDB" 
         connectionString="server=localhost;database=cafe;uid=root;pwd=;" 
         providerName="MySql.Data.MySqlClient" />
</connectionStrings>
DatabaseHelper.cs:

csharp
public static DataTable ExecuteQuery(string sql, MySqlParameter[]? parameters = null)
{
    using var conn = new MySqlConnection(GetConnectionString());
    using var cmd = new MySqlCommand(sql, conn);
    if (parameters != null) cmd.Parameters.AddRange(parameters);
    using var da = new MySqlDataAdapter(cmd);
    var dt = new DataTable();
    da.Fill(dt);
    return dt;
}
Xử lý nghiệp vụ trong BUS (OrderBUS.cs)
csharp
public List<ChiTietHoaDon> GetChiTietChuaHuy(int maHD)
{
    var all = _hdDAL.GetChiTiet(maHD);
    return all.Where(c => c.TrangThaiMon != "DaHuy").ToList();
}

public void ThemMonVaoHoaDon(int maHD, int maSP, decimal donGia)
{
    // DAL sẽ tự động tăng số lượng nếu món đã tồn tại
    _hdDAL.ThemMonVaoHoaDon(maHD, maSP, 1, donGia, null);
}
Gọi BUS từ Form (FrmOrder.cs)
csharp
private void ThemMonVaoOrder(SanPham sp)
{
    if (_maHD == 0)
        _maHD = _orderBUS.TaoHoaDonMoi(_maBan, UserSession.CurrentUser!.MaNV);
    
    _orderBUS.ThemMonVaoHoaDon(_maHD, sp.MaSP, sp.DonGia);
    LoadChiTietHoaDon(); // Refresh giao diện
}

--------------------------------------------------------------------------------------------------------------------------------------------
🗄️ Cơ Sở Dữ Liệu (Quick Schema)
Các Bảng Chính:
Bảng	Mô Tả
NhanVien	Nhân viên (MaNV, TenDN, MatKhau, HoTen, VaiTro)
Ban	Bàn (MaBan, TenBan, TrangThai)
LoaiSanPham	Loại sản phẩm (MaLoai, TenLoai)
SanPham	Sản phẩm (MaSP, TenSP, MaLoai, DonGia, TrangThai)
HoaDon	Hóa đơn (MaHD, MaBan, MaNV, TongTien, TrangThai)
ChiTietHoaDon	Chi tiết hóa đơn (MaCTHD, MaHD, MaSP, SoLuong, ThanhTien)
Sơ Đồ ERD (Minh Họa)
text
NhanVien (1) ──────── (N) HoaDon
Ban (1) ───────────── (N) HoaDon
HoaDon (1) ────────── (N) ChiTietHoaDon
SanPham (1) ───────── (N) ChiTietHoaDon
LoaiSanPham (1) ───── (N) SanPham
🔧 Cài Đặt & Chạy Dự Án
1. Yêu Cầu Hệ Thống
Visual Studio 2022/2019 (hoặc bất kỳ IDE hỗ trợ C#)

MySQL Server (hoặc SQL Server)

MySQL Workbench (tùy chọn)

2. Cấu Hình Database
sql
-- Tạo Database
CREATE DATABASE cafe;
USE cafe;

-- Chạy script từ file SQL/Script_Database.sql
SOURCE SQL/Script_Database.sql;
3. Cấu Hình App.config
xml
<connectionStrings>
    <add name="CafeDB" 
         connectionString="server=localhost;database=cafe;uid=root;pwd=your_password;" />
</connectionStrings>
4. Build & Run
bash
# Mở Solution trong Visual Studio
# Chọn CafeManagement.sln
# Nhấn F5 (Debug) hoặc Ctrl + F5 (Run without Debug)
5. Tài Khoản Mặc Định (Seed Data)
Username	Password	VaiTrò
admin	admin123	Admin
staff1	staff123	Nhân viên
📝 Hướng Dẫn Viết Báo Cáo Theo Cấu Trúc
✅ Phần 1.3 – Kiến trúc phần mềm 3 lớp

--------------------------------------------------------------------------------------------------------------------------------------------
Mô tả chi tiết kiến trúc 3 lớp, kèm sơ đồ như trên. Nhấn mạnh:

Presentation (GUI): Forms/

Business (BUS): BUS/

Data Access (DAL): DAL/

Models: Models/ (dùng chung)

✅ Phần 3.1 – Cấu trúc thư mục Source Code
Chụp ảnh Solution Explorer hiển thị 3 thư mục BUS, DAL, Forms.

✅ Phần 3.2 – Thiết kế giao diện
Chụp ảnh các màn hình chính:

FrmDangNhap – Đăng nhập

FrmMain + UCQuanLyBan – Sơ đồ bàn

FrmOrder – Gọi món

FrmThanhToan – Thanh toán

✅ Phần 3.3 – Các đoạn code cốt lõi
Trích dẫn 3 đoạn code quan trọng:

DatabaseHelper.cs – Kết nối và thực thi SQL

OrderBUS.ThemMonVaoHoaDon – Nghiệp vụ thêm món

FrmOrder.dgvChiTiet_CellEndEdit – Sửa số lượng món

--------------------------------------------------------------------------------------------------------------------------------------------

📊 Luồng Nghiệp Vụ Chính
Quy trình Bán Hàng:
text
1. Nhân viên đăng nhập (FrmDangNhap)
   ↓
2. Chọn bàn đang trống → Đổi trạng thái "Đang sử dụng" (UCQuanLyBan)
   ↓
3. Mở FrmOrder → Gọi món (thêm vào đơn hàng)
   ↓
4. Sửa số lượng / Xóa món (nếu cần)
   ↓
5. Nhấn "Thanh toán" → Mở FrmThanhToan
   ↓
6. Nhập % giảm giá (nếu có) → Chọn hình thức TT
   ↓
7. Xác nhận → In hóa đơn → Cập nhật trạng thái bàn "Trống"
💡 Lợi Ích Của Kiến Trúc 3 Lớp
Lợi Ích	Mô Tả
Dễ bảo trì	Mỗi lớp có trách nhiệm riêng, dễ sửa lỗi
Tái sử dụng	BUS và DAL có thể dùng lại cho nhiều UI khác nhau
Phân tách rõ ràng	Giao diện không phụ thuộc vào CSDL
Dễ dàng Unit Test	Có thể test BUS và DAL độc lập
Mở rộng dễ dàng	Có thể chuyển từ WinForms sang WPF/Web mà không cần sửa DAL
🚧 Hạn Chế & Hướng Phát Triển
Hạn Chế
Chưa hỗ trợ in hóa đơn ra máy in POS (hiện tại in sang file/PDF).

Chưa có báo cáo biểu đồ trực quan.

Bảo mật: chưa mã hóa kết nối Database.

Chưa hỗ trợ multi-thread (xử lý đồng thời khi nhiều nhân viên dùng).

Hướng Phát Triển
Nâng cấp lên Entity Framework để thay thế ADO.NET.

Chuyển giao diện sang WPF với MVVM.

Xây dựng API backend (ASP.NET Core) và frontend React/Vue.

Triển khai lên Cloud (Azure/AWS) với Docker.

Thêm module tích hợp thanh toán QR Code.

📚 Tài Liệu Tham Khảo
Microsoft Docs – C# Guide
https://docs.microsoft.com/en-us/dotnet/csharp/

Windows Forms Documentation
https://docs.microsoft.com/en-us/dotnet/desktop/winforms/

MySQL Connector/NET
https://dev.mysql.com/doc/connector-net/en/

3-Tier Architecture in C#
https://www.c-sharpcorner.com/article/3-tier-architecture-in-c-sharp/

👨‍💻 Tác Giả
Dự án: CafeManagement
Xây dựng bởi: [Your Name]
Email: [your.email@example.com]
Ngày hoàn thành: [Date]

