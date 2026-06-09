using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuanLyHienMau.Migrations
{
    /// <inheritdoc />
    public partial class AddMaKhungThoiGianColumn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "maKhungThoiGian",
                table: "ToKhaiSucKhoe",
                type: "varchar(255)",
                maxLength: 255,
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_ToKhaiSucKhoe_maKhungThoiGian",
                table: "ToKhaiSucKhoe",
                column: "maKhungThoiGian");

            migrationBuilder.AddForeignKey(
                name: "FK_ToKhaiSucKhoe_KhungThoiGian_maKhungThoiGian",
                table: "ToKhaiSucKhoe",
                column: "maKhungThoiGian",
                principalTable: "KhungThoiGian",
                principalColumn: "maKhungThoiGian",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                ALTER TABLE ToKhaiSucKhoe DROP FOREIGN KEY IF EXISTS FK_ToKhaiSucKhoe_KhungThoiGian_maKhungThoiGian;
                DROP INDEX IF EXISTS IX_ToKhaiSucKhoe_maKhungThoiGian ON ToKhaiSucKhoe;
                ALTER TABLE ToKhaiSucKhoe DROP COLUMN IF EXISTS maKhungThoiGian;
            ");
        }
    }
}
