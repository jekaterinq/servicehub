#nullable disable

using Microsoft.EntityFrameworkCore.Migrations;

namespace App.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class LocationDelete : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Services_Locations_LocationId",
                table: "Services");

            migrationBuilder.DropTable(
                name: "Locations");

            migrationBuilder.RenameColumn(
                name: "LocationId",
                table: "Services",
                newName: "CountryId");

            migrationBuilder.RenameIndex(
                name: "IX_Services_LocationId",
                table: "Services",
                newName: "IX_Services_CountryId");

            migrationBuilder.AddColumn<string>(
                name: "AddressLine",
                table: "Services",
                type: "character varying(300)",
                maxLength: 300,
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "CityId",
                table: "Services",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Services_CityId",
                table: "Services",
                column: "CityId");

            migrationBuilder.AddForeignKey(
                name: "FK_Services_Cities_CityId",
                table: "Services",
                column: "CityId",
                principalTable: "Cities",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Services_Countries_CountryId",
                table: "Services",
                column: "CountryId",
                principalTable: "Countries",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Services_Cities_CityId",
                table: "Services");

            migrationBuilder.DropForeignKey(
                name: "FK_Services_Countries_CountryId",
                table: "Services");

            migrationBuilder.DropIndex(
                name: "IX_Services_CityId",
                table: "Services");

            migrationBuilder.DropColumn(
                name: "AddressLine",
                table: "Services");

            migrationBuilder.DropColumn(
                name: "CityId",
                table: "Services");

            migrationBuilder.RenameColumn(
                name: "CountryId",
                table: "Services",
                newName: "LocationId");

            migrationBuilder.RenameIndex(
                name: "IX_Services_CountryId",
                table: "Services",
                newName: "IX_Services_LocationId");

            migrationBuilder.CreateTable(
                name: "Locations",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CityId = table.Column<Guid>(type: "uuid", nullable: true),
                    CountryId = table.Column<Guid>(type: "uuid", nullable: false),
                    AddressLine = table.Column<string>(type: "text", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Locations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Locations_Cities_CityId",
                        column: x => x.CityId,
                        principalTable: "Cities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Locations_Countries_CountryId",
                        column: x => x.CountryId,
                        principalTable: "Countries",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Locations_CityId",
                table: "Locations",
                column: "CityId");

            migrationBuilder.CreateIndex(
                name: "IX_Locations_CountryId",
                table: "Locations",
                column: "CountryId");

            migrationBuilder.AddForeignKey(
                name: "FK_Services_Locations_LocationId",
                table: "Services",
                column: "LocationId",
                principalTable: "Locations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
