using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuanLyHienMau.Migrations
{
    /// <inheritdoc />
    public partial class AddMaLichSuToKetQuaXetNghiem : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_KetQuaXetNghiem_LichSuHienMau_maLanHien",
                table: "KetQuaXetNghiem");

            migrationBuilder.AddColumn<string>(
                name: "maLichSu",
                table: "KetQuaXetNghiem",
                type: "varchar(255)",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_KetQuaXetNghiem_maLichSu",
                table: "KetQuaXetNghiem",
                column: "maLichSu");

            migrationBuilder.AddForeignKey(
                name: "FK_KetQuaXetNghiem_LichSuHienMau_maLichSu",
                table: "KetQuaXetNghiem",
                column: "maLichSu",
                principalTable: "LichSuHienMau",
                principalColumn: "maLichSu");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_KetQuaXetNghiem_LichSuHienMau_maLichSu",
                table: "KetQuaXetNghiem");

            migrationBuilder.DropIndex(
                name: "IX_KetQuaXetNghiem_maLichSu",
                table: "KetQuaXetNghiem");

            migrationBuilder.DropColumn(
                name: "maLichSu",
                table: "KetQuaXetNghiem");

            migrationBuilder.AddForeignKey(
                name: "FK_KetQuaXetNghiem_LichSuHienMau_maLanHien",
                table: "KetQuaXetNghiem",
                column: "maLanHien",
                principalTable: "LichSuHienMau",
                principalColumn: "maLichSu",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
