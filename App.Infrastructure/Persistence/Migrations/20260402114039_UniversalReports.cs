#nullable disable

using Microsoft.EntityFrameworkCore.Migrations;

namespace App.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class UniversalReports : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Reports_Bookings_BookingId",
                table: "Reports");

            migrationBuilder.RenameColumn(
                name: "BookingId",
                table: "Reports",
                newName: "TargetId");

            migrationBuilder.RenameIndex(
                name: "IX_Reports_BookingId",
                table: "Reports",
                newName: "IX_Reports_TargetId");

            migrationBuilder.AddColumn<int>(
                name: "TargetType",
                table: "Reports",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "BlockReason",
                table: "Profiles",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsBlocked",
                table: "Profiles",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateIndex(
                name: "IX_Reports_TargetType",
                table: "Reports",
                column: "TargetType");

            migrationBuilder.CreateIndex(
                name: "IX_Reports_TargetType_TargetId",
                table: "Reports",
                columns: new[] { "TargetType", "TargetId" });

            migrationBuilder.CreateIndex(
                name: "IX_Profiles_IsBlocked",
                table: "Profiles",
                column: "IsBlocked");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Reports_TargetType",
                table: "Reports");

            migrationBuilder.DropIndex(
                name: "IX_Reports_TargetType_TargetId",
                table: "Reports");

            migrationBuilder.DropIndex(
                name: "IX_Profiles_IsBlocked",
                table: "Profiles");

            migrationBuilder.DropColumn(
                name: "TargetType",
                table: "Reports");

            migrationBuilder.DropColumn(
                name: "BlockReason",
                table: "Profiles");

            migrationBuilder.DropColumn(
                name: "IsBlocked",
                table: "Profiles");

            migrationBuilder.RenameColumn(
                name: "TargetId",
                table: "Reports",
                newName: "BookingId");

            migrationBuilder.RenameIndex(
                name: "IX_Reports_TargetId",
                table: "Reports",
                newName: "IX_Reports_BookingId");

            migrationBuilder.AddForeignKey(
                name: "FK_Reports_Bookings_BookingId",
                table: "Reports",
                column: "BookingId",
                principalTable: "Bookings",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
