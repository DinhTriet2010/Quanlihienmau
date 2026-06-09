using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuanLyHienMau.Migrations
{
    /// <inheritdoc />
    public partial class AddMaToKhaiToLichSuHienMauWithForeignKey : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_KhungThoiGian_SuKienHienMau_maSuKien",
                table: "KhungThoiGian");

            migrationBuilder.DropForeignKey(
                name: "FK_PhieuSangLoc_SuKienHienMau_maSuKien",
                table: "PhieuSangLoc");

            migrationBuilder.DropColumn(
                name: "soLuong",
                table: "SuKienHienMau");

            migrationBuilder.DropColumn(
                name: "caLamViec",
                table: "Medical_Staff");

            migrationBuilder.AddColumn<string>(
                name: "maSuKien",
                table: "LichSuHienMau",
                type: "varchar(255)",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "maToKhai",
                table: "LichSuHienMau",
                type: "varchar(255)",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_LichSuHienMau_maSuKien",
                table: "LichSuHienMau",
                column: "maSuKien");

            migrationBuilder.CreateIndex(
                name: "IX_LichSuHienMau_maToKhai",
                table: "LichSuHienMau",
                column: "maToKhai");

            migrationBuilder.AddForeignKey(
                name: "FK_KhungThoiGian_SuKienHienMau_maSuKien",
                table: "KhungThoiGian",
                column: "maSuKien",
                principalTable: "SuKienHienMau",
                principalColumn: "maSuKien",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_LichSuHienMau_SuKienHienMau_maSuKien",
                table: "LichSuHienMau",
                column: "maSuKien",
                principalTable: "SuKienHienMau",
                principalColumn: "maSuKien");

            migrationBuilder.AddForeignKey(
                name: "FK_LichSuHienMau_ToKhaiSucKhoe_maToKhai",
                table: "LichSuHienMau",
                column: "maToKhai",
                principalTable: "ToKhaiSucKhoe",
                principalColumn: "maToKhai");

            migrationBuilder.AddForeignKey(
                name: "FK_PhieuSangLoc_SuKienHienMau_maSuKien",
                table: "PhieuSangLoc",
                column: "maSuKien",
                principalTable: "SuKienHienMau",
                principalColumn: "maSuKien",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_KhungThoiGian_SuKienHienMau_maSuKien",
                table: "KhungThoiGian");

            migrationBuilder.DropForeignKey(
                name: "FK_LichSuHienMau_SuKienHienMau_maSuKien",
                table: "LichSuHienMau");

            migrationBuilder.DropForeignKey(
                name: "FK_LichSuHienMau_ToKhaiSucKhoe_maToKhai",
                table: "LichSuHienMau");

            migrationBuilder.DropForeignKey(
                name: "FK_PhieuSangLoc_SuKienHienMau_maSuKien",
                table: "PhieuSangLoc");

            migrationBuilder.DropIndex(
                name: "IX_LichSuHienMau_maSuKien",
                table: "LichSuHienMau");

            migrationBuilder.DropIndex(
                name: "IX_LichSuHienMau_maToKhai",
                table: "LichSuHienMau");

            migrationBuilder.DropColumn(
                name: "maSuKien",
                table: "LichSuHienMau");

            migrationBuilder.DropColumn(
                name: "maToKhai",
                table: "LichSuHienMau");

            migrationBuilder.AddColumn<int>(
                name: "soLuong",
                table: "SuKienHienMau",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "caLamViec",
                table: "Medical_Staff",
                type: "longtext",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddForeignKey(
                name: "FK_KhungThoiGian_SuKienHienMau_maSuKien",
                table: "KhungThoiGian",
                column: "maSuKien",
                principalTable: "SuKienHienMau",
                principalColumn: "maSuKien");

            migrationBuilder.AddForeignKey(
                name: "FK_PhieuSangLoc_SuKienHienMau_maSuKien",
                table: "PhieuSangLoc",
                column: "maSuKien",
                principalTable: "SuKienHienMau",
                principalColumn: "maSuKien");
        }
    }
}
