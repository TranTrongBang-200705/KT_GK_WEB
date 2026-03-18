using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KT_GK_WEB.Migrations
{
    /// <inheritdoc />
    public partial class AddSoLuongDuKien : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "SoLuongDuKien",
                table: "HocPhan",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.UpdateData(
                table: "HocPhan",
                keyColumn: "MaHP",
                keyValue: "CNTT01",
                column: "SoLuongDuKien",
                value: 99);

            migrationBuilder.UpdateData(
                table: "HocPhan",
                keyColumn: "MaHP",
                keyValue: "CNTT02",
                column: "SoLuongDuKien",
                value: 99);

            migrationBuilder.UpdateData(
                table: "HocPhan",
                keyColumn: "MaHP",
                keyValue: "QTKD01",
                column: "SoLuongDuKien",
                value: 99);

            migrationBuilder.UpdateData(
                table: "HocPhan",
                keyColumn: "MaHP",
                keyValue: "QTKD02",
                column: "SoLuongDuKien",
                value: 99);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SoLuongDuKien",
                table: "HocPhan");
        }
    }
}
