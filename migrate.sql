CREATE TABLE IF NOT EXISTS `__EFMigrationsHistory` (
    `MigrationId` varchar(150) CHARACTER SET utf8mb4 NOT NULL,
    `ProductVersion` varchar(32) CHARACTER SET utf8mb4 NOT NULL,
    CONSTRAINT `PK___EFMigrationsHistory` PRIMARY KEY (`MigrationId`)
) CHARACTER SET=utf8mb4;

START TRANSACTION;
DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20260420122644_InitialCreate') THEN

    ALTER DATABASE CHARACTER SET utf8mb4;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20260420122644_InitialCreate') THEN

    CREATE TABLE `DanhMucBenh` (
        `maBenh` varchar(255) CHARACTER SET utf8mb4 NOT NULL,
        `tenBenh` longtext CHARACTER SET utf8mb4 NULL,
        `moTa` longtext CHARACTER SET utf8mb4 NULL,
        CONSTRAINT `PK_DanhMucBenh` PRIMARY KEY (`maBenh`)
    ) CHARACTER SET=utf8mb4;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20260420122644_InitialCreate') THEN

    CREATE TABLE `GiayChungNhan` (
        `maGiayChungNhan` varchar(255) CHARACTER SET utf8mb4 NOT NULL,
        `maLoaiChungNhan` longtext CHARACTER SET utf8mb4 NULL,
        `ngayCapPhap` datetime(6) NULL,
        `ngayHetHan` datetime(6) NULL,
        CONSTRAINT `PK_GiayChungNhan` PRIMARY KEY (`maGiayChungNhan`)
    ) CHARACTER SET=utf8mb4;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20260420122644_InitialCreate') THEN

    CREATE TABLE `SuKienHienMau` (
        `maSuKien` varchar(255) CHARACTER SET utf8mb4 NOT NULL,
        `tenSuKien` longtext CHARACTER SET utf8mb4 NULL,
        `ngayToChuc` datetime(6) NULL,
        `diaDiem` longtext CHARACTER SET utf8mb4 NULL,
        `soLuongCanHien` int NULL,
        `danhMucBenh` longtext CHARACTER SET utf8mb4 NULL,
        CONSTRAINT `PK_SuKienHienMau` PRIMARY KEY (`maSuKien`)
    ) CHARACTER SET=utf8mb4;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20260420122644_InitialCreate') THEN

    CREATE TABLE `User` (
        `maNguoiDung` varchar(255) CHARACTER SET utf8mb4 NOT NULL,
        `hoTen` longtext CHARACTER SET utf8mb4 NULL,
        `cccd` longtext CHARACTER SET utf8mb4 NULL,
        `soDienThoai` longtext CHARACTER SET utf8mb4 NULL,
        `tenDangNhap` longtext CHARACTER SET utf8mb4 NOT NULL,
        `matKhau` longtext CHARACTER SET utf8mb4 NOT NULL,
        `diaChi` longtext CHARACTER SET utf8mb4 NULL,
        `ngaySinh` datetime(6) NOT NULL,
        `gioiTinh` tinyint(1) NOT NULL,
        `vaiTro` int NOT NULL,
        CONSTRAINT `PK_User` PRIMARY KEY (`maNguoiDung`)
    ) CHARACTER SET=utf8mb4;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20260420122644_InitialCreate') THEN

    CREATE TABLE `KhungThoiGian` (
        `maKhungThoiGian` varchar(255) CHARACTER SET utf8mb4 NOT NULL,
        `maSuKien` varchar(255) CHARACTER SET utf8mb4 NULL,
        `gioMo` datetime(6) NULL,
        `gioDong` datetime(6) NULL,
        `soNgayDatDat` int NULL,
        `soNguoiCo` int NULL,
        CONSTRAINT `PK_KhungThoiGian` PRIMARY KEY (`maKhungThoiGian`),
        CONSTRAINT `FK_KhungThoiGian_SuKienHienMau_maSuKien` FOREIGN KEY (`maSuKien`) REFERENCES `SuKienHienMau` (`maSuKien`)
    ) CHARACTER SET=utf8mb4;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20260420122644_InitialCreate') THEN

    CREATE TABLE `Donor` (
        `maNguoiHien` varchar(255) CHARACTER SET utf8mb4 NOT NULL,
        `chieuCao` int NULL,
        `canNang` double NULL,
        `nhomMau` longtext CHARACTER SET utf8mb4 NULL,
        CONSTRAINT `PK_Donor` PRIMARY KEY (`maNguoiHien`),
        CONSTRAINT `FK_Donor_User_maNguoiHien` FOREIGN KEY (`maNguoiHien`) REFERENCES `User` (`maNguoiDung`) ON DELETE CASCADE
    ) CHARACTER SET=utf8mb4;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20260420122644_InitialCreate') THEN

    CREATE TABLE `Manager` (
        `maQuanTri` varchar(255) CHARACTER SET utf8mb4 NOT NULL,
        CONSTRAINT `PK_Manager` PRIMARY KEY (`maQuanTri`),
        CONSTRAINT `FK_Manager_User_maQuanTri` FOREIGN KEY (`maQuanTri`) REFERENCES `User` (`maNguoiDung`) ON DELETE CASCADE
    ) CHARACTER SET=utf8mb4;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20260420122644_InitialCreate') THEN

    CREATE TABLE `Medical_Staff` (
        `maNhanVien` varchar(255) CHARACTER SET utf8mb4 NOT NULL,
        `chuyenKhoa` longtext CHARACTER SET utf8mb4 NULL,
        `caLamViec` longtext CHARACTER SET utf8mb4 NULL,
        CONSTRAINT `PK_Medical_Staff` PRIMARY KEY (`maNhanVien`),
        CONSTRAINT `FK_Medical_Staff_User_maNhanVien` FOREIGN KEY (`maNhanVien`) REFERENCES `User` (`maNguoiDung`) ON DELETE CASCADE
    ) CHARACTER SET=utf8mb4;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20260420122644_InitialCreate') THEN

    CREATE TABLE `LichSuHienMau` (
        `maLichSu` varchar(255) CHARACTER SET utf8mb4 NOT NULL,
        `maNguoiHien` varchar(255) CHARACTER SET utf8mb4 NULL,
        `ngayHien` datetime(6) NULL,
        `luongMauHien` int NULL,
        `dangKyHienTiepTheo` tinyint(1) NULL,
        CONSTRAINT `PK_LichSuHienMau` PRIMARY KEY (`maLichSu`),
        CONSTRAINT `FK_LichSuHienMau_Donor_maNguoiHien` FOREIGN KEY (`maNguoiHien`) REFERENCES `Donor` (`maNguoiHien`)
    ) CHARACTER SET=utf8mb4;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20260420122644_InitialCreate') THEN

    CREATE TABLE `PhieuSangLoc` (
        `maPhieuSangLoc` varchar(255) CHARACTER SET utf8mb4 NOT NULL,
        `maNguoiHien` varchar(255) CHARACTER SET utf8mb4 NULL,
        `ngaySangLoc` datetime(6) NULL,
        `huyetApToiBinhThuong` tinyint(1) NULL,
        `nhietDo` int NULL,
        `kiemTraSang` tinyint(1) NULL,
        `luuKhiSangLoc` tinyint(1) NULL,
        CONSTRAINT `PK_PhieuSangLoc` PRIMARY KEY (`maPhieuSangLoc`),
        CONSTRAINT `FK_PhieuSangLoc_Donor_maNguoiHien` FOREIGN KEY (`maNguoiHien`) REFERENCES `Donor` (`maNguoiHien`)
    ) CHARACTER SET=utf8mb4;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20260420122644_InitialCreate') THEN

    CREATE TABLE `ToKhaiSucKhoe` (
        `maToKhai` varchar(255) CHARACTER SET utf8mb4 NOT NULL,
        `maNguoiHien` varchar(255) CHARACTER SET utf8mb4 NULL,
        `ngayKhai` datetime(6) NULL,
        `coSachDuThuoc` tinyint(1) NULL,
        `coSachDuThuocDoiVoi` tinyint(1) NULL,
        `daPhatThuatGanDay` tinyint(1) NULL,
        `thoiGianSuPhatThuat` tinyint(1) NULL,
        CONSTRAINT `PK_ToKhaiSucKhoe` PRIMARY KEY (`maToKhai`),
        CONSTRAINT `FK_ToKhaiSucKhoe_Donor_maNguoiHien` FOREIGN KEY (`maNguoiHien`) REFERENCES `Donor` (`maNguoiHien`)
    ) CHARACTER SET=utf8mb4;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20260420122644_InitialCreate') THEN

    CREATE TABLE `LichHien` (
        `maLichHien` varchar(255) CHARACTER SET utf8mb4 NOT NULL,
        `maNguoiHien` varchar(255) CHARACTER SET utf8mb4 NULL,
        `maNhanVien` varchar(255) CHARACTER SET utf8mb4 NULL,
        `thoiGianHien` datetime(6) NULL,
        `ngayHien` datetime(6) NULL,
        CONSTRAINT `PK_LichHien` PRIMARY KEY (`maLichHien`),
        CONSTRAINT `FK_LichHien_Donor_maNguoiHien` FOREIGN KEY (`maNguoiHien`) REFERENCES `Donor` (`maNguoiHien`),
        CONSTRAINT `FK_LichHien_Medical_Staff_maNhanVien` FOREIGN KEY (`maNhanVien`) REFERENCES `Medical_Staff` (`maNhanVien`)
    ) CHARACTER SET=utf8mb4;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20260420122644_InitialCreate') THEN

    CREATE TABLE `DonViMau` (
        `maDonViMau` varchar(255) CHARACTER SET utf8mb4 NOT NULL,
        `maLichSu` varchar(255) CHARACTER SET utf8mb4 NULL,
        `nhomMau` longtext CHARACTER SET utf8mb4 NULL,
        `loaiMau` longtext CHARACTER SET utf8mb4 NULL,
        `soLuong` int NULL,
        `ngayHetHan` datetime(6) NULL,
        `diaPhatThuoc` longtext CHARACTER SET utf8mb4 NULL,
        `trangThai` longtext CHARACTER SET utf8mb4 NULL,
        CONSTRAINT `PK_DonViMau` PRIMARY KEY (`maDonViMau`),
        CONSTRAINT `FK_DonViMau_LichSuHienMau_maLichSu` FOREIGN KEY (`maLichSu`) REFERENCES `LichSuHienMau` (`maLichSu`)
    ) CHARACTER SET=utf8mb4;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20260420122644_InitialCreate') THEN

    CREATE TABLE `KetQuaXetNghiem` (
        `maLanHien` varchar(255) CHARACTER SET utf8mb4 NOT NULL,
        `maLanHienThayThe` longtext CHARACTER SET utf8mb4 NULL,
        `ketQuaHiv` tinyint(1) NULL,
        `ketQuaHcv` tinyint(1) NULL,
        `ketQuaHsv` tinyint(1) NULL,
        `ketQuaSyphilis` tinyint(1) NULL,
        `ketQuaMalaria` tinyint(1) NULL,
        CONSTRAINT `PK_KetQuaXetNghiem` PRIMARY KEY (`maLanHien`),
        CONSTRAINT `FK_KetQuaXetNghiem_LichSuHienMau_maLanHien` FOREIGN KEY (`maLanHien`) REFERENCES `LichSuHienMau` (`maLichSu`) ON DELETE CASCADE
    ) CHARACTER SET=utf8mb4;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20260420122644_InitialCreate') THEN

    CREATE INDEX `IX_DonViMau_maLichSu` ON `DonViMau` (`maLichSu`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20260420122644_InitialCreate') THEN

    CREATE INDEX `IX_KhungThoiGian_maSuKien` ON `KhungThoiGian` (`maSuKien`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20260420122644_InitialCreate') THEN

    CREATE INDEX `IX_LichHien_maNguoiHien` ON `LichHien` (`maNguoiHien`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20260420122644_InitialCreate') THEN

    CREATE INDEX `IX_LichHien_maNhanVien` ON `LichHien` (`maNhanVien`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20260420122644_InitialCreate') THEN

    CREATE INDEX `IX_LichSuHienMau_maNguoiHien` ON `LichSuHienMau` (`maNguoiHien`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20260420122644_InitialCreate') THEN

    CREATE INDEX `IX_PhieuSangLoc_maNguoiHien` ON `PhieuSangLoc` (`maNguoiHien`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20260420122644_InitialCreate') THEN

    CREATE INDEX `IX_ToKhaiSucKhoe_maNguoiHien` ON `ToKhaiSucKhoe` (`maNguoiHien`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20260420122644_InitialCreate') THEN

    INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
    VALUES ('20260420122644_InitialCreate', '9.0.0');

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20260421040506_AddMaLichSuToKetQuaXetNghiem') THEN

    ALTER TABLE `KetQuaXetNghiem` DROP FOREIGN KEY `FK_KetQuaXetNghiem_LichSuHienMau_maLanHien`;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20260421040506_AddMaLichSuToKetQuaXetNghiem') THEN

    ALTER TABLE `KetQuaXetNghiem` ADD `maLichSu` varchar(255) CHARACTER SET utf8mb4 NULL;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20260421040506_AddMaLichSuToKetQuaXetNghiem') THEN

    CREATE INDEX `IX_KetQuaXetNghiem_maLichSu` ON `KetQuaXetNghiem` (`maLichSu`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20260421040506_AddMaLichSuToKetQuaXetNghiem') THEN

    ALTER TABLE `KetQuaXetNghiem` ADD CONSTRAINT `FK_KetQuaXetNghiem_LichSuHienMau_maLichSu` FOREIGN KEY (`maLichSu`) REFERENCES `LichSuHienMau` (`maLichSu`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20260421040506_AddMaLichSuToKetQuaXetNghiem') THEN

    INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
    VALUES ('20260421040506_AddMaLichSuToKetQuaXetNghiem', '9.0.0');

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20260503064741_AddMaKhungThoiGianColumn') THEN

    ALTER TABLE `ToKhaiSucKhoe` ADD `maKhungThoiGian` varchar(255) CHARACTER SET utf8mb4 NULL;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20260503064741_AddMaKhungThoiGianColumn') THEN

    CREATE INDEX `IX_ToKhaiSucKhoe_maKhungThoiGian` ON `ToKhaiSucKhoe` (`maKhungThoiGian`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20260503064741_AddMaKhungThoiGianColumn') THEN

    ALTER TABLE `ToKhaiSucKhoe` ADD CONSTRAINT `FK_ToKhaiSucKhoe_KhungThoiGian_maKhungThoiGian` FOREIGN KEY (`maKhungThoiGian`) REFERENCES `KhungThoiGian` (`maKhungThoiGian`) ON DELETE SET NULL;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20260503064741_AddMaKhungThoiGianColumn') THEN

    INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
    VALUES ('20260503064741_AddMaKhungThoiGianColumn', '9.0.0');

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20260503072135_RenameGioColumnsToThoiGian') THEN

    ALTER TABLE `KhungThoiGian` DROP COLUMN `gioDong`;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20260503072135_RenameGioColumnsToThoiGian') THEN

    ALTER TABLE `KhungThoiGian` DROP COLUMN `gioMo`;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20260503072135_RenameGioColumnsToThoiGian') THEN

    ALTER TABLE `KhungThoiGian` ADD `thoiGianDong` datetime(6) NULL;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20260503072135_RenameGioColumnsToThoiGian') THEN

    ALTER TABLE `KhungThoiGian` ADD `thoiGianMo` datetime(6) NULL;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20260503072135_RenameGioColumnsToThoiGian') THEN

    INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
    VALUES ('20260503072135_RenameGioColumnsToThoiGian', '9.0.0');

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

COMMIT;

