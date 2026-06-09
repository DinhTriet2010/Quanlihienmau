﻿using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuanLyHienMau.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "DanhMucBenh",
                columns: table => new
                {
                    maBenh = table.Column<string>(type: "varchar(255)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    tenBenh = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    moTa = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DanhMucBenh", x => x.maBenh);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "GiayChungNhan",
                columns: table => new
                {
                    maGiayChungNhan = table.Column<string>(type: "varchar(255)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    maLoaiChungNhan = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ngayCapPhap = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    ngayHetHan = table.Column<DateTime>(type: "datetime(6)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GiayChungNhan", x => x.maGiayChungNhan);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "SuKienHienMau",
                columns: table => new
                {
                    maSuKien = table.Column<string>(type: "varchar(255)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    tenSuKien = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ngayToChuc = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    diaDiem = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    soLuongCanHien = table.Column<int>(type: "int", nullable: true),
                    danhMucBenh = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SuKienHienMau", x => x.maSuKien);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "User",
                columns: table => new
                {
                    maNguoiDung = table.Column<string>(type: "varchar(255)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    hoTen = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    cccd = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    soDienThoai = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    tenDangNhap = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    matKhau = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    diaChi = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ngaySinh = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    gioiTinh = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    vaiTro = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_User", x => x.maNguoiDung);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "KhungThoiGian",
                columns: table => new
                {
                    maKhungThoiGian = table.Column<string>(type: "varchar(255)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    maSuKien = table.Column<string>(type: "varchar(255)", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    gioMo = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    gioDong = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    soNgayDatDat = table.Column<int>(type: "int", nullable: true),
                    soNguoiCo = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KhungThoiGian", x => x.maKhungThoiGian);
                    table.ForeignKey(
                        name: "FK_KhungThoiGian_SuKienHienMau_maSuKien",
                        column: x => x.maSuKien,
                        principalTable: "SuKienHienMau",
                        principalColumn: "maSuKien");
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Donor",
                columns: table => new
                {
                    maNguoiHien = table.Column<string>(type: "varchar(255)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    chieuCao = table.Column<int>(type: "int", nullable: true),
                    canNang = table.Column<double>(type: "double", nullable: true),
                    nhomMau = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Donor", x => x.maNguoiHien);
                    table.ForeignKey(
                        name: "FK_Donor_User_maNguoiHien",
                        column: x => x.maNguoiHien,
                        principalTable: "User",
                        principalColumn: "maNguoiDung",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Manager",
                columns: table => new
                {
                    maQuanTri = table.Column<string>(type: "varchar(255)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Manager", x => x.maQuanTri);
                    table.ForeignKey(
                        name: "FK_Manager_User_maQuanTri",
                        column: x => x.maQuanTri,
                        principalTable: "User",
                        principalColumn: "maNguoiDung",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Medical_Staff",
                columns: table => new
                {
                    maNhanVien = table.Column<string>(type: "varchar(255)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    chuyenKhoa = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    caLamViec = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Medical_Staff", x => x.maNhanVien);
                    table.ForeignKey(
                        name: "FK_Medical_Staff_User_maNhanVien",
                        column: x => x.maNhanVien,
                        principalTable: "User",
                        principalColumn: "maNguoiDung",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "LichSuHienMau",
                columns: table => new
                {
                    maLichSu = table.Column<string>(type: "varchar(255)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    maNguoiHien = table.Column<string>(type: "varchar(255)", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ngayHien = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    luongMauHien = table.Column<int>(type: "int", nullable: true),
                    dangKyHienTiepTheo = table.Column<bool>(type: "tinyint(1)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LichSuHienMau", x => x.maLichSu);
                    table.ForeignKey(
                        name: "FK_LichSuHienMau_Donor_maNguoiHien",
                        column: x => x.maNguoiHien,
                        principalTable: "Donor",
                        principalColumn: "maNguoiHien");
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "PhieuSangLoc",
                columns: table => new
                {
                    maPhieuSangLoc = table.Column<string>(type: "varchar(255)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    maNguoiHien = table.Column<string>(type: "varchar(255)", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ngaySangLoc = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    huyetApToiBinhThuong = table.Column<bool>(type: "tinyint(1)", nullable: true),
                    nhietDo = table.Column<int>(type: "int", nullable: true),
                    kiemTraSang = table.Column<bool>(type: "tinyint(1)", nullable: true),
                    luuKhiSangLoc = table.Column<bool>(type: "tinyint(1)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PhieuSangLoc", x => x.maPhieuSangLoc);
                    table.ForeignKey(
                        name: "FK_PhieuSangLoc_Donor_maNguoiHien",
                        column: x => x.maNguoiHien,
                        principalTable: "Donor",
                        principalColumn: "maNguoiHien");
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "ToKhaiSucKhoe",
                columns: table => new
                {
                    maToKhai = table.Column<string>(type: "varchar(255)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    maNguoiHien = table.Column<string>(type: "varchar(255)", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ngayKhai = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    coSachDuThuoc = table.Column<bool>(type: "tinyint(1)", nullable: true),
                    coSachDuThuocDoiVoi = table.Column<bool>(type: "tinyint(1)", nullable: true),
                    daPhatThuatGanDay = table.Column<bool>(type: "tinyint(1)", nullable: true),
                    thoiGianSuPhatThuat = table.Column<bool>(type: "tinyint(1)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ToKhaiSucKhoe", x => x.maToKhai);
                    table.ForeignKey(
                        name: "FK_ToKhaiSucKhoe_Donor_maNguoiHien",
                        column: x => x.maNguoiHien,
                        principalTable: "Donor",
                        principalColumn: "maNguoiHien");
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "LichHien",
                columns: table => new
                {
                    maLichHien = table.Column<string>(type: "varchar(255)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    maNguoiHien = table.Column<string>(type: "varchar(255)", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    maNhanVien = table.Column<string>(type: "varchar(255)", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    thoiGianHien = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    ngayHien = table.Column<DateTime>(type: "datetime(6)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LichHien", x => x.maLichHien);
                    table.ForeignKey(
                        name: "FK_LichHien_Donor_maNguoiHien",
                        column: x => x.maNguoiHien,
                        principalTable: "Donor",
                        principalColumn: "maNguoiHien");
                    table.ForeignKey(
                        name: "FK_LichHien_Medical_Staff_maNhanVien",
                        column: x => x.maNhanVien,
                        principalTable: "Medical_Staff",
                        principalColumn: "maNhanVien");
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "DonViMau",
                columns: table => new
                {
                    maDonViMau = table.Column<string>(type: "varchar(255)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    maLichSu = table.Column<string>(type: "varchar(255)", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    nhomMau = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    loaiMau = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    soLuong = table.Column<int>(type: "int", nullable: true),
                    ngayHetHan = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    diaPhatThuoc = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    trangThai = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DonViMau", x => x.maDonViMau);
                    table.ForeignKey(
                        name: "FK_DonViMau_LichSuHienMau_maLichSu",
                        column: x => x.maLichSu,
                        principalTable: "LichSuHienMau",
                        principalColumn: "maLichSu");
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "KetQuaXetNghiem",
                columns: table => new
                {
                    maLanHien = table.Column<string>(type: "varchar(255)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    maLanHienThayThe = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ketQuaHiv = table.Column<bool>(type: "tinyint(1)", nullable: true),
                    ketQuaHcv = table.Column<bool>(type: "tinyint(1)", nullable: true),
                    ketQuaHsv = table.Column<bool>(type: "tinyint(1)", nullable: true),
                    ketQuaSyphilis = table.Column<bool>(type: "tinyint(1)", nullable: true),
                    ketQuaMalaria = table.Column<bool>(type: "tinyint(1)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KetQuaXetNghiem", x => x.maLanHien);
                    table.ForeignKey(
                        name: "FK_KetQuaXetNghiem_LichSuHienMau_maLanHien",
                        column: x => x.maLanHien,
                        principalTable: "LichSuHienMau",
                        principalColumn: "maLichSu",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_DonViMau_maLichSu",
                table: "DonViMau",
                column: "maLichSu");

            migrationBuilder.CreateIndex(
                name: "IX_KhungThoiGian_maSuKien",
                table: "KhungThoiGian",
                column: "maSuKien");

            migrationBuilder.CreateIndex(
                name: "IX_LichHien_maNguoiHien",
                table: "LichHien",
                column: "maNguoiHien");

            migrationBuilder.CreateIndex(
                name: "IX_LichHien_maNhanVien",
                table: "LichHien",
                column: "maNhanVien");

            migrationBuilder.CreateIndex(
                name: "IX_LichSuHienMau_maNguoiHien",
                table: "LichSuHienMau",
                column: "maNguoiHien");

            migrationBuilder.CreateIndex(
                name: "IX_PhieuSangLoc_maNguoiHien",
                table: "PhieuSangLoc",
                column: "maNguoiHien");

            migrationBuilder.CreateIndex(
                name: "IX_ToKhaiSucKhoe_maNguoiHien",
                table: "ToKhaiSucKhoe",
                column: "maNguoiHien");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DanhMucBenh");

            migrationBuilder.DropTable(
                name: "DonViMau");

            migrationBuilder.DropTable(
                name: "GiayChungNhan");

            migrationBuilder.DropTable(
                name: "KetQuaXetNghiem");

            migrationBuilder.DropTable(
                name: "KhungThoiGian");

            migrationBuilder.DropTable(
                name: "LichHien");

            migrationBuilder.DropTable(
                name: "Manager");

            migrationBuilder.DropTable(
                name: "PhieuSangLoc");

            migrationBuilder.DropTable(
                name: "ToKhaiSucKhoe");

            migrationBuilder.DropTable(
                name: "LichSuHienMau");

            migrationBuilder.DropTable(
                name: "SuKienHienMau");

            migrationBuilder.DropTable(
                name: "Medical_Staff");

            migrationBuilder.DropTable(
                name: "Donor");

            migrationBuilder.DropTable(
                name: "User");
        }
    }
}
