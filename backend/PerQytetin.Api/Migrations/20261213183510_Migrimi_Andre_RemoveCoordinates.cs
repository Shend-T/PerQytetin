using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PerQytetin.Api.Migrations
{
    /// <inheritdoc />
    public partial class Migrimi_Andre_RemoveCoordinates : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Latitude",
                table: "reports");

            migrationBuilder.DropColumn(
                name: "Longitude",
                table: "reports");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "Latitude",
                table: "reports",
                type: "numeric",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "Longitude",
                table: "reports",
                type: "numeric",
                nullable: false,
                defaultValue: 0m);
        }
    }
}
