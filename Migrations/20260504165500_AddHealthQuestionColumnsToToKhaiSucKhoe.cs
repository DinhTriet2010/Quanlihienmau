using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuanLyHienMau.Migrations
{
    /// <inheritdoc />
    public partial class AddHealthQuestionColumnsToToKhaiSucKhoe : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Thêm các cột nếu chúng chưa tồn tại (dùng cú pháp MySQL không có transaction)
            migrationBuilder.Sql(
                @"
                BEGIN
                    IF NOT EXISTS(SELECT NULL FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME='ToKhaiSucKhoe' AND COLUMN_NAME='cau1' AND TABLE_SCHEMA=DATABASE()) THEN
                        ALTER TABLE `ToKhaiSucKhoe` ADD COLUMN `cau1` tinyint(1) NULL;
                    END IF;
                END;
                "
            , suppressTransaction: true);

            migrationBuilder.Sql(
                @"
                BEGIN
                    IF NOT EXISTS(SELECT NULL FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME='ToKhaiSucKhoe' AND COLUMN_NAME='cau2' AND TABLE_SCHEMA=DATABASE()) THEN
                        ALTER TABLE `ToKhaiSucKhoe` ADD COLUMN `cau2` tinyint(1) NULL;
                    END IF;
                END;
                "
            , suppressTransaction: true);

            migrationBuilder.Sql(
                @"
                BEGIN
                    IF NOT EXISTS(SELECT NULL FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME='ToKhaiSucKhoe' AND COLUMN_NAME='cau3' AND TABLE_SCHEMA=DATABASE()) THEN
                        ALTER TABLE `ToKhaiSucKhoe` ADD COLUMN `cau3` tinyint(1) NULL;
                    END IF;
                END;
                "
            , suppressTransaction: true);

            migrationBuilder.Sql(
                @"
                BEGIN
                    IF NOT EXISTS(SELECT NULL FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME='ToKhaiSucKhoe' AND COLUMN_NAME='cau4' AND TABLE_SCHEMA=DATABASE()) THEN
                        ALTER TABLE `ToKhaiSucKhoe` ADD COLUMN `cau4` tinyint(1) NULL;
                    END IF;
                END;
                "
            , suppressTransaction: true);

            migrationBuilder.Sql(
                @"
                BEGIN
                    IF NOT EXISTS(SELECT NULL FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME='ToKhaiSucKhoe' AND COLUMN_NAME='cau5' AND TABLE_SCHEMA=DATABASE()) THEN
                        ALTER TABLE `ToKhaiSucKhoe` ADD COLUMN `cau5` tinyint(1) NULL;
                    END IF;
                END;
                "
            , suppressTransaction: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "cau1",
                table: "ToKhaiSucKhoe");

            migrationBuilder.DropColumn(
                name: "cau2",
                table: "ToKhaiSucKhoe");

            migrationBuilder.DropColumn(
                name: "cau3",
                table: "ToKhaiSucKhoe");

            migrationBuilder.DropColumn(
                name: "cau4",
                table: "ToKhaiSucKhoe");

            migrationBuilder.DropColumn(
                name: "cau5",
                table: "ToKhaiSucKhoe");
        }
    }
}
