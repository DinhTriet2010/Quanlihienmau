using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuanLyHienMau.Migrations
{
    /// <inheritdoc />
    public partial class RenameGioColumnsToThoiGian : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "gioDong",
                table: "KhungThoiGian");

            migrationBuilder.DropColumn(
                name: "gioMo",
                table: "KhungThoiGian");

            migrationBuilder.AddColumn<DateTime>(
                name: "thoiGianDong",
                table: "KhungThoiGian",
                type: "datetime(6)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "thoiGianMo",
                table: "KhungThoiGian",
                type: "datetime(6)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "thoiGianDong",
                table: "KhungThoiGian");

            migrationBuilder.DropColumn(
                name: "thoiGianMo",
                table: "KhungThoiGian");

            migrationBuilder.AddColumn<TimeSpan>(
                name: "gioDong",
                table: "KhungThoiGian",
                type: "time(6)",
                nullable: true);

            migrationBuilder.AddColumn<TimeSpan>(
                name: "gioMo",
                table: "KhungThoiGian",
                type: "time(6)",
                nullable: true);
        }
    }
}
