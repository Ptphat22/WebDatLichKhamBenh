using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace datLichKhamBenh.Migrations
{
    public partial class ThemCotThanhToan : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ChuyenKhoaId",
                table: "LichHen",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NhanVienThuTien",
                table: "LichHen",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PhuongThucThanhToan",
                table: "LichHen",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "SoTien",
                table: "LichHen",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<DateTime>(
                name: "ThoiGianThanhToan",
                table: "LichHen",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "TrangThaiThanhToan",
                table: "LichHen",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<decimal>(
                name: "GiaKham",
                table: "ChuyenKhoa",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.CreateIndex(
                name: "IX_LichHen_ChuyenKhoaId",
                table: "LichHen",
                column: "ChuyenKhoaId");

            migrationBuilder.AddForeignKey(
                name: "FK_LichHen_ChuyenKhoa_ChuyenKhoaId",
                table: "LichHen",
                column: "ChuyenKhoaId",
                principalTable: "ChuyenKhoa",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LichHen_ChuyenKhoa_ChuyenKhoaId",
                table: "LichHen");

            migrationBuilder.DropIndex(
                name: "IX_LichHen_ChuyenKhoaId",
                table: "LichHen");

            migrationBuilder.DropColumn(
                name: "ChuyenKhoaId",
                table: "LichHen");

            migrationBuilder.DropColumn(
                name: "NhanVienThuTien",
                table: "LichHen");

            migrationBuilder.DropColumn(
                name: "PhuongThucThanhToan",
                table: "LichHen");

            migrationBuilder.DropColumn(
                name: "SoTien",
                table: "LichHen");

            migrationBuilder.DropColumn(
                name: "ThoiGianThanhToan",
                table: "LichHen");

            migrationBuilder.DropColumn(
                name: "TrangThaiThanhToan",
                table: "LichHen");

            migrationBuilder.DropColumn(
                name: "GiaKham",
                table: "ChuyenKhoa");
        }
    }
}
