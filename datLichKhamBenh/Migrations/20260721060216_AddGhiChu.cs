using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace datLichKhamBenh.Migrations
{
    public partial class AddGhiChu : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "GhiChu",
                table: "LichHen",
                type: "nvarchar(max)",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "GhiChu",
                table: "LichHen");
        }
    }
}
