using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PerQytetin.Api.Migrations
{
    /// <inheritdoc />
    public partial class AppUser_Perditsuar : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ApplicationUserId",
                table: "reports",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_reports_ApplicationUserId",
                table: "reports",
                column: "ApplicationUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_reports_AspNetUsers_ApplicationUserId",
                table: "reports",
                column: "ApplicationUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_reports_AspNetUsers_ApplicationUserId",
                table: "reports");

            migrationBuilder.DropIndex(
                name: "IX_reports_ApplicationUserId",
                table: "reports");

            migrationBuilder.DropColumn(
                name: "ApplicationUserId",
                table: "reports");
        }
    }
}
