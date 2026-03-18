using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace _2380601927_VoHongSOn.Migrations
{
    /// <inheritdoc />
    public partial class FixRelation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SinhViens_NganhHocs_NganhHocMaNganh",
                table: "SinhViens");

            migrationBuilder.DropIndex(
                name: "IX_SinhViens_NganhHocMaNganh",
                table: "SinhViens");

            migrationBuilder.DropColumn(
                name: "NganhHocMaNganh",
                table: "SinhViens");

            migrationBuilder.AlterColumn<string>(
                name: "MaNganh",
                table: "SinhViens",
                type: "nvarchar(4)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Hinh",
                table: "SinhViens",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "GioiTinh",
                table: "SinhViens",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.CreateIndex(
                name: "IX_SinhViens_MaNganh",
                table: "SinhViens",
                column: "MaNganh");

            migrationBuilder.AddForeignKey(
                name: "FK_SinhViens_NganhHocs_MaNganh",
                table: "SinhViens",
                column: "MaNganh",
                principalTable: "NganhHocs",
                principalColumn: "MaNganh",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SinhViens_NganhHocs_MaNganh",
                table: "SinhViens");

            migrationBuilder.DropIndex(
                name: "IX_SinhViens_MaNganh",
                table: "SinhViens");

            migrationBuilder.AlterColumn<string>(
                name: "MaNganh",
                table: "SinhViens",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(4)");

            migrationBuilder.AlterColumn<string>(
                name: "Hinh",
                table: "SinhViens",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "GioiTinh",
                table: "SinhViens",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NganhHocMaNganh",
                table: "SinhViens",
                type: "nvarchar(4)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_SinhViens_NganhHocMaNganh",
                table: "SinhViens",
                column: "NganhHocMaNganh");

            migrationBuilder.AddForeignKey(
                name: "FK_SinhViens_NganhHocs_NganhHocMaNganh",
                table: "SinhViens",
                column: "NganhHocMaNganh",
                principalTable: "NganhHocs",
                principalColumn: "MaNganh");
        }
    }
}
