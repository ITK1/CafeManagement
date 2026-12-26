-- phpMyAdmin SQL Dump
-- version 5.2.2
-- https://www.phpmyadmin.net/
--
-- Host: localhost:3306
-- Generation Time: Jun 26, 2026 at 07:17 AM
-- Server version: 8.4.3
-- PHP Version: 8.3.26

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- Database: `quanlycafe`
--

-- --------------------------------------------------------

--
-- Table structure for table `ban`
--

CREATE TABLE `ban` (
  `MaBan` int NOT NULL,
  `TenBan` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `MaKhuVuc` int NOT NULL,
  `SoGhe` int DEFAULT '4',
  `TrangThai` varchar(20) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci DEFAULT 'Trong',
  `ViTriX` int DEFAULT '0',
  `ViTriY` int DEFAULT '0'
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `ban`
--

INSERT INTO `ban` (`MaBan`, `TenBan`, `MaKhuVuc`, `SoGhe`, `TrangThai`, `ViTriX`, `ViTriY`) VALUES
(1, 'Bàn 01', 1, 4, 'Trong', 20, 20),
(2, 'Bàn 02', 1, 4, 'Trong', 150, 20),
(3, 'Bàn 03', 1, 2, 'Trong', 280, 20),
(4, 'Bàn 04', 1, 4, 'Trong', 20, 150),
(5, 'Bàn 05', 1, 6, 'Trong', 150, 150),
(6, 'Bàn 06', 1, 2, 'Trong', 280, 150),
(7, 'Bàn 07', 2, 4, 'Trong', 20, 20),
(8, 'Bàn 08', 2, 4, 'Trong', 150, 20),
(9, 'Bàn 09', 3, 4, 'Trong', 20, 20),
(10, 'Bàn 10', 3, 2, 'Trong', 150, 20);

-- --------------------------------------------------------

--
-- Table structure for table `chitiethoadon`
--

CREATE TABLE `chitiethoadon` (
  `MaCTHD` int NOT NULL,
  `MaHD` int NOT NULL,
  `MaSP` int NOT NULL,
  `SoLuong` int NOT NULL DEFAULT '1',
  `DonGia` decimal(12,2) NOT NULL,
  `ThanhTien` decimal(12,2) NOT NULL,
  `GhiChu` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `TrangThaiMon` varchar(20) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci DEFAULT 'ChoCheBien'
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `chitiethoadon`
--

INSERT INTO `chitiethoadon` (`MaCTHD`, `MaHD`, `MaSP`, `SoLuong`, `DonGia`, `ThanhTien`, `GhiChu`, `TrangThaiMon`) VALUES
(1, 1, 1, 1, 20000.00, 20000.00, '', 'ChoCheBien'),
(2, 1, 2, 1, 25000.00, 25000.00, '', 'ChoCheBien'),
(3, 1, 4, 1, 35000.00, 35000.00, '', 'ChoCheBien'),
(4, 1, 8, 2, 32000.00, 64000.00, '', 'ChoCheBien'),
(5, 1, 9, 1, 30000.00, 30000.00, '', 'ChoCheBien'),
(6, 1, 12, 2, 40000.00, 80000.00, '', 'ChoCheBien'),
(7, 2, 3, 1, 28000.00, 28000.00, '', 'ChoCheBien'),
(8, 3, 1, 1, 20000.00, 20000.00, '', 'ChoCheBien'),
(9, 3, 6, 1, 38000.00, 38000.00, '', 'ChoCheBien'),
(10, 4, 3, 1, 28000.00, 28000.00, '', 'ChoCheBien'),
(11, 5, 4, 1, 35000.00, 35000.00, '', 'ChoCheBien'),
(12, 6, 6, 1, 38000.00, 38000.00, '', 'ChoCheBien'),
(13, 7, 8, 1, 32000.00, 32000.00, '', 'ChoCheBien'),
(14, 7, 6, 1, 38000.00, 38000.00, '', 'ChoCheBien'),
(15, 8, 9, 1, 30000.00, 30000.00, '', 'ChoCheBien'),
(16, 8, 11, 1, 35000.00, 35000.00, '', 'ChoCheBien'),
(17, 9, 9, 1, 30000.00, 30000.00, '', 'ChoCheBien'),
(18, 10, 9, 1, 30000.00, 30000.00, '', 'ChoCheBien'),
(19, 10, 4, 1, 35000.00, 35000.00, '', 'ChoCheBien'),
(20, 11, 1, 1, 20000.00, 20000.00, '', 'ChoCheBien'),
(21, 11, 2, 1, 25000.00, 25000.00, '', 'ChoCheBien');

-- --------------------------------------------------------

--
-- Table structure for table `chucvu`
--

CREATE TABLE `chucvu` (
  `MaChucVu` int NOT NULL,
  `TenChucVu` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `GhiChu` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `chucvu`
--

INSERT INTO `chucvu` (`MaChucVu`, `TenChucVu`, `GhiChu`) VALUES
(1, 'Admin', 'Toàn quyền hệ thống'),
(2, 'QuanLy', 'Quản lý quán - xem báo cáo, quản lý menu'),
(3, 'NhanVien', 'Nhân viên phục vụ - gọi món, in hóa đơn');

-- --------------------------------------------------------

--
-- Table structure for table `datban`
--

CREATE TABLE `datban` (
  `MaDatBan` int NOT NULL,
  `MaBan` int NOT NULL,
  `TenKhach` varchar(100) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `SoDienThoai` varchar(15) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `SoNguoi` int DEFAULT '1',
  `ThoiGianDat` datetime NOT NULL,
  `GhiChu` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `TrangThai` varchar(20) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci DEFAULT 'ChoXacNhan',
  `MaNV` int DEFAULT NULL,
  `NgayTao` datetime DEFAULT CURRENT_TIMESTAMP
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- --------------------------------------------------------

--
-- Table structure for table `hoadon`
--

CREATE TABLE `hoadon` (
  `MaHD` int NOT NULL,
  `MaBan` int NOT NULL,
  `MaNV` int NOT NULL,
  `NgayLap` datetime DEFAULT CURRENT_TIMESTAMP,
  `NgayThanhToan` datetime DEFAULT NULL,
  `TongTien` decimal(12,2) DEFAULT '0.00',
  `GiamGia` decimal(12,2) DEFAULT '0.00',
  `ThanhToanThucTe` decimal(12,2) DEFAULT '0.00',
  `TrangThai` varchar(20) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci DEFAULT 'DangPhucVu',
  `HinhThucTT` varchar(20) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci DEFAULT 'TienMat',
  `GhiChu` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `hoadon`
--

INSERT INTO `hoadon` (`MaHD`, `MaBan`, `MaNV`, `NgayLap`, `NgayThanhToan`, `TongTien`, `GiamGia`, `ThanhToanThucTe`, `TrangThai`, `HinhThucTT`, `GhiChu`) VALUES
(1, 1, 1, '2026-06-24 16:11:30', NULL, 254000.00, 0.00, 0.00, 'DaHuy', 'TienMat', NULL),
(2, 1, 1, '2026-06-24 16:11:39', NULL, 28000.00, 0.00, 0.00, 'DaHuy', 'TienMat', NULL),
(3, 1, 1, '2026-06-24 16:11:59', NULL, 58000.00, 0.00, 0.00, 'DaHuy', 'TienMat', NULL),
(4, 1, 1, '2026-06-24 16:13:26', NULL, 28000.00, 0.00, 0.00, 'DaHuy', 'TienMat', NULL),
(5, 10, 1, '2026-06-24 16:13:37', NULL, 35000.00, 0.00, 0.00, 'DaHuy', 'TienMat', NULL),
(6, 1, 1, '2026-06-24 16:39:08', NULL, 38000.00, 0.00, 0.00, 'DaHuy', 'TienMat', NULL),
(7, 1, 1, '2026-06-24 16:58:10', NULL, 70000.00, 0.00, 0.00, 'DaHuy', 'TienMat', NULL),
(8, 1, 1, '2026-06-24 17:01:53', NULL, 65000.00, 0.00, 0.00, 'DaHuy', 'TienMat', NULL),
(9, 1, 1, '2026-06-26 14:08:58', NULL, 30000.00, 0.00, 0.00, 'DaHuy', 'TienMat', NULL),
(10, 3, 1, '2026-06-26 14:09:24', NULL, 65000.00, 0.00, 0.00, 'DaHuy', 'TienMat', NULL),
(11, 2, 1, '2026-06-26 14:10:10', NULL, 45000.00, 0.00, 0.00, 'DaHuy', 'TienMat', NULL);

-- --------------------------------------------------------

--
-- Table structure for table `khuvuc`
--

CREATE TABLE `khuvuc` (
  `MaKhuVuc` int NOT NULL,
  `TenKhuVuc` varchar(100) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `GhiChu` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `khuvuc`
--

INSERT INTO `khuvuc` (`MaKhuVuc`, `TenKhuVuc`, `GhiChu`) VALUES
(1, 'Tầng 1', NULL),
(2, 'Tầng 2', NULL),
(3, 'Sân vườn', NULL);

-- --------------------------------------------------------

--
-- Table structure for table `loaisanpham`
--

CREATE TABLE `loaisanpham` (
  `MaLoai` int NOT NULL,
  `TenLoai` varchar(100) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `GhiChu` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `loaisanpham`
--

INSERT INTO `loaisanpham` (`MaLoai`, `TenLoai`, `GhiChu`) VALUES
(1, 'Cà phê', NULL),
(2, 'Trà sữa', NULL),
(3, 'Trà trái cây', NULL),
(4, 'Nước ép', NULL),
(5, 'Đá xay / Sinh tố', NULL),
(6, 'Bánh ngọt', NULL),
(7, 'Topping', NULL);

-- --------------------------------------------------------

--
-- Table structure for table `nhanvien`
--

CREATE TABLE `nhanvien` (
  `MaNV` int NOT NULL,
  `HoTen` varchar(100) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `TenDangNhap` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `MatKhau` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `MaChucVu` int NOT NULL,
  `SoDienThoai` varchar(15) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `DiaChi` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `NgaySinh` date DEFAULT NULL,
  `GioiTinh` varchar(10) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `Luong` decimal(12,2) DEFAULT '0.00',
  `NgayVaoLam` date DEFAULT NULL,
  `TrangThai` tinyint DEFAULT '1',
  `HinhAnh` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `NgayTao` datetime DEFAULT CURRENT_TIMESTAMP
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `nhanvien`
--

INSERT INTO `nhanvien` (`MaNV`, `HoTen`, `TenDangNhap`, `MatKhau`, `MaChucVu`, `SoDienThoai`, `DiaChi`, `NgaySinh`, `GioiTinh`, `Luong`, `NgayVaoLam`, `TrangThai`, `HinhAnh`, `NgayTao`) VALUES
(1, 'Quản Trị Viên', 'admin', '240be518fabd2724ddb6f04eeb1da5967448d7e831c08c8fa822809f74c720a9', 1, '0900000000', '', NULL, '', 25000.00, '2026-06-24', 1, NULL, '2026-06-24 07:32:34');

-- --------------------------------------------------------

--
-- Table structure for table `sanpham`
--

CREATE TABLE `sanpham` (
  `MaSP` int NOT NULL,
  `TenSP` varchar(150) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `MaLoai` int NOT NULL,
  `DonGia` decimal(12,2) NOT NULL DEFAULT '0.00',
  `DonViTinh` varchar(20) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci DEFAULT 'Ly',
  `HinhAnh` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `MoTa` varchar(500) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `TrangThai` tinyint DEFAULT '1',
  `NgayTao` datetime DEFAULT CURRENT_TIMESTAMP
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `sanpham`
--

INSERT INTO `sanpham` (`MaSP`, `TenSP`, `MaLoai`, `DonGia`, `DonViTinh`, `HinhAnh`, `MoTa`, `TrangThai`, `NgayTao`) VALUES
(1, 'Cà phê đen', 1, 20000.00, 'Ly', NULL, NULL, 1, '2026-06-24 07:32:35'),
(2, 'Cà phê sữa', 1, 25000.00, 'Ly', NULL, NULL, 1, '2026-06-24 07:32:35'),
(3, 'Bạc xỉu', 1, 28000.00, 'Ly', NULL, NULL, 1, '2026-06-24 07:32:35'),
(4, 'Trà sữa truyền thống', 2, 35000.00, 'Ly', NULL, NULL, 1, '2026-06-24 07:32:35'),
(5, 'Trà sữa matcha', 2, 38000.00, 'Ly', NULL, NULL, 1, '2026-06-24 07:32:35'),
(6, 'Trà sữa socola', 2, 38000.00, 'Ly', NULL, NULL, 1, '2026-06-24 07:32:35'),
(7, 'Trà đào cam sả', 3, 35000.00, 'Ly', NULL, NULL, 1, '2026-06-24 07:32:35'),
(8, 'Trà vải', 3, 32000.00, 'Ly', NULL, NULL, 1, '2026-06-24 07:32:35'),
(9, 'Nước ép cam', 4, 30000.00, 'Ly', NULL, NULL, 1, '2026-06-24 07:32:35'),
(10, 'Nước ép dưa hấu', 4, 28000.00, 'Ly', NULL, NULL, 1, '2026-06-24 07:32:35'),
(11, 'Sinh tố bơ', 5, 35000.00, 'Ly', NULL, NULL, 1, '2026-06-24 07:32:35'),
(12, 'Đá xay caramel', 5, 40000.00, 'Ly', NULL, NULL, 1, '2026-06-24 07:32:35'),
(13, 'Bánh tiramisu', 6, 35000.00, 'Phần', NULL, NULL, 1, '2026-06-24 07:32:35'),
(14, 'Bánh croissant', 6, 25000.00, 'Phần', NULL, NULL, 1, '2026-06-24 07:32:35'),
(15, 'Trân châu đen', 7, 5000.00, 'Phần', NULL, NULL, 1, '2026-06-24 07:32:35'),
(16, 'Pudding trứng', 7, 7000.00, 'Phần', NULL, NULL, 1, '2026-06-24 07:32:35');

-- --------------------------------------------------------

--
-- Stand-in structure for view `vw_doanhthutheongay`
-- (See below for the actual view)
--
CREATE TABLE `vw_doanhthutheongay` (
`Ngay` date
,`SoHoaDon` bigint
,`TongDoanhThu` decimal(34,2)
);

-- --------------------------------------------------------

--
-- Stand-in structure for view `vw_sanphambanchay`
-- (See below for the actual view)
--
CREATE TABLE `vw_sanphambanchay` (
`DonGia` decimal(12,2)
,`MaSP` int
,`TenSP` varchar(150)
,`TongSoLuongBan` decimal(32,0)
,`TongTienThu` decimal(34,2)
);

--
-- Indexes for dumped tables
--

--
-- Indexes for table `ban`
--
ALTER TABLE `ban`
  ADD PRIMARY KEY (`MaBan`),
  ADD KEY `MaKhuVuc` (`MaKhuVuc`),
  ADD KEY `idx_ban_trangthai` (`TrangThai`);

--
-- Indexes for table `chitiethoadon`
--
ALTER TABLE `chitiethoadon`
  ADD PRIMARY KEY (`MaCTHD`),
  ADD KEY `MaHD` (`MaHD`),
  ADD KEY `MaSP` (`MaSP`);

--
-- Indexes for table `chucvu`
--
ALTER TABLE `chucvu`
  ADD PRIMARY KEY (`MaChucVu`);

--
-- Indexes for table `datban`
--
ALTER TABLE `datban`
  ADD PRIMARY KEY (`MaDatBan`),
  ADD KEY `MaBan` (`MaBan`),
  ADD KEY `MaNV` (`MaNV`),
  ADD KEY `idx_datban_trangthai` (`TrangThai`),
  ADD KEY `idx_datban_thoigian` (`ThoiGianDat`);

--
-- Indexes for table `hoadon`
--
ALTER TABLE `hoadon`
  ADD PRIMARY KEY (`MaHD`),
  ADD KEY `MaBan` (`MaBan`),
  ADD KEY `MaNV` (`MaNV`),
  ADD KEY `idx_hoadon_trangthai` (`TrangThai`),
  ADD KEY `idx_hoadon_ngaylap` (`NgayLap`);

--
-- Indexes for table `khuvuc`
--
ALTER TABLE `khuvuc`
  ADD PRIMARY KEY (`MaKhuVuc`);

--
-- Indexes for table `loaisanpham`
--
ALTER TABLE `loaisanpham`
  ADD PRIMARY KEY (`MaLoai`);

--
-- Indexes for table `nhanvien`
--
ALTER TABLE `nhanvien`
  ADD PRIMARY KEY (`MaNV`),
  ADD UNIQUE KEY `TenDangNhap` (`TenDangNhap`),
  ADD KEY `MaChucVu` (`MaChucVu`);

--
-- Indexes for table `sanpham`
--
ALTER TABLE `sanpham`
  ADD PRIMARY KEY (`MaSP`),
  ADD KEY `MaLoai` (`MaLoai`),
  ADD KEY `idx_sanpham_trangthai` (`TrangThai`);

--
-- AUTO_INCREMENT for dumped tables
--

--
-- AUTO_INCREMENT for table `ban`
--
ALTER TABLE `ban`
  MODIFY `MaBan` int NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=11;

--
-- AUTO_INCREMENT for table `chitiethoadon`
--
ALTER TABLE `chitiethoadon`
  MODIFY `MaCTHD` int NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=22;

--
-- AUTO_INCREMENT for table `chucvu`
--
ALTER TABLE `chucvu`
  MODIFY `MaChucVu` int NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=4;

--
-- AUTO_INCREMENT for table `datban`
--
ALTER TABLE `datban`
  MODIFY `MaDatBan` int NOT NULL AUTO_INCREMENT;

--
-- AUTO_INCREMENT for table `hoadon`
--
ALTER TABLE `hoadon`
  MODIFY `MaHD` int NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=12;

--
-- AUTO_INCREMENT for table `khuvuc`
--
ALTER TABLE `khuvuc`
  MODIFY `MaKhuVuc` int NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=4;

--
-- AUTO_INCREMENT for table `loaisanpham`
--
ALTER TABLE `loaisanpham`
  MODIFY `MaLoai` int NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=8;

--
-- AUTO_INCREMENT for table `nhanvien`
--
ALTER TABLE `nhanvien`
  MODIFY `MaNV` int NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=2;

--
-- AUTO_INCREMENT for table `sanpham`
--
ALTER TABLE `sanpham`
  MODIFY `MaSP` int NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=17;

-- --------------------------------------------------------

--
-- Structure for view `vw_doanhthutheongay`
--
DROP TABLE IF EXISTS `vw_doanhthutheongay`;

CREATE ALGORITHM=UNDEFINED DEFINER=`root`@`localhost` SQL SECURITY DEFINER VIEW `vw_doanhthutheongay`  AS SELECT cast(`hoadon`.`NgayThanhToan` as date) AS `Ngay`, count(`hoadon`.`MaHD`) AS `SoHoaDon`, sum(`hoadon`.`ThanhToanThucTe`) AS `TongDoanhThu` FROM `hoadon` WHERE (`hoadon`.`TrangThai` = 'DaThanhToan') GROUP BY cast(`hoadon`.`NgayThanhToan` as date) ;

-- --------------------------------------------------------

--
-- Structure for view `vw_sanphambanchay`
--
DROP TABLE IF EXISTS `vw_sanphambanchay`;

CREATE ALGORITHM=UNDEFINED DEFINER=`root`@`localhost` SQL SECURITY DEFINER VIEW `vw_sanphambanchay`  AS SELECT `sp`.`MaSP` AS `MaSP`, `sp`.`TenSP` AS `TenSP`, `sp`.`DonGia` AS `DonGia`, sum(`ct`.`SoLuong`) AS `TongSoLuongBan`, sum(`ct`.`ThanhTien`) AS `TongTienThu` FROM ((`chitiethoadon` `ct` join `sanpham` `sp` on((`ct`.`MaSP` = `sp`.`MaSP`))) join `hoadon` `hd` on((`ct`.`MaHD` = `hd`.`MaHD`))) WHERE (`hd`.`TrangThai` = 'DaThanhToan') GROUP BY `sp`.`MaSP`, `sp`.`TenSP`, `sp`.`DonGia` ORDER BY sum(`ct`.`SoLuong`) DESC ;

--
-- Constraints for dumped tables
--

--
-- Constraints for table `ban`
--
ALTER TABLE `ban`
  ADD CONSTRAINT `ban_ibfk_1` FOREIGN KEY (`MaKhuVuc`) REFERENCES `khuvuc` (`MaKhuVuc`);

--
-- Constraints for table `chitiethoadon`
--
ALTER TABLE `chitiethoadon`
  ADD CONSTRAINT `chitiethoadon_ibfk_1` FOREIGN KEY (`MaHD`) REFERENCES `hoadon` (`MaHD`) ON DELETE CASCADE,
  ADD CONSTRAINT `chitiethoadon_ibfk_2` FOREIGN KEY (`MaSP`) REFERENCES `sanpham` (`MaSP`);

--
-- Constraints for table `datban`
--
ALTER TABLE `datban`
  ADD CONSTRAINT `datban_ibfk_1` FOREIGN KEY (`MaBan`) REFERENCES `ban` (`MaBan`) ON DELETE CASCADE,
  ADD CONSTRAINT `datban_ibfk_2` FOREIGN KEY (`MaNV`) REFERENCES `nhanvien` (`MaNV`);

--
-- Constraints for table `hoadon`
--
ALTER TABLE `hoadon`
  ADD CONSTRAINT `hoadon_ibfk_1` FOREIGN KEY (`MaBan`) REFERENCES `ban` (`MaBan`),
  ADD CONSTRAINT `hoadon_ibfk_2` FOREIGN KEY (`MaNV`) REFERENCES `nhanvien` (`MaNV`);

--
-- Constraints for table `nhanvien`
--
ALTER TABLE `nhanvien`
  ADD CONSTRAINT `nhanvien_ibfk_1` FOREIGN KEY (`MaChucVu`) REFERENCES `chucvu` (`MaChucVu`);

--
-- Constraints for table `sanpham`
--
ALTER TABLE `sanpham`
  ADD CONSTRAINT `sanpham_ibfk_1` FOREIGN KEY (`MaLoai`) REFERENCES `loaisanpham` (`MaLoai`);
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
