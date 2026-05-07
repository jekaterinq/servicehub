#nullable disable

using Microsoft.EntityFrameworkCore.Migrations;

namespace App.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class ReportUpdate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AdminResponse",
                table: "Reports",
                type: "character varying(700)",
                maxLength: 700,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AdminResponse",
                table: "Reports");
        }
    }
}
