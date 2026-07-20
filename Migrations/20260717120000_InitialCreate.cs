using FloodWatch_Backend.Models;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FloodWatch_Backend.Migrations;

public partial class InitialCreate : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "FloodReports",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Latitude = table.Column<double>(type: "float", nullable: false),
                Longitude = table.Column<double>(type: "float", nullable: false),
                Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                ImageUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                Severity = table.Column<string>(type: "nvarchar(max)", nullable: false),
                ConfirmationCount = table.Column<int>(type: "int", nullable: false),
                ReportedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                IsCurrentLocation = table.Column<bool>(type: "bit", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_FloodReports", x => x.Id);
            });
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "FloodReports");
    }
}
