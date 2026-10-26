using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BrilliantSystem.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class MoveSupplyAndIsolationToAreaItem : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Supply",
                table: "SheetOfferAreaItem",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<bool>(
                name: "WithIsolationsAndInstallations",
                table: "SheetOfferAreaItem",
                type: "bit",
                nullable: false,
                defaultValue: false);

            // Keep the supply description / isolation flag already saved on each area:
            // copy the area values down to every item of that area before dropping them.
            migrationBuilder.Sql(@"
UPDATE i
SET i.Supply = a.Supply,
    i.WithIsolationsAndInstallations = a.WithIsolationsAndInstallations
FROM SheetOfferAreaItem AS i
INNER JOIN SheetOfferArea AS a ON a.Id = i.SheetOfferAreaId;");

            migrationBuilder.DropColumn(
                name: "Supply",
                table: "SheetOfferArea");

            migrationBuilder.DropColumn(
                name: "WithIsolationsAndInstallations",
                table: "SheetOfferArea");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Supply",
                table: "SheetOfferArea",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<bool>(
                name: "WithIsolationsAndInstallations",
                table: "SheetOfferArea",
                type: "bit",
                nullable: false,
                defaultValue: false);

            // Roll back: take the values from the first item of each area.
            migrationBuilder.Sql(@"
UPDATE a
SET a.Supply = ISNULL(x.Supply, ''),
    a.WithIsolationsAndInstallations = ISNULL(x.WithIsolationsAndInstallations, 0)
FROM SheetOfferArea AS a
OUTER APPLY (
    SELECT TOP 1 i.Supply, i.WithIsolationsAndInstallations
    FROM SheetOfferAreaItem AS i
    WHERE i.SheetOfferAreaId = a.Id
    ORDER BY i.Id
) AS x;");

            migrationBuilder.DropColumn(
                name: "Supply",
                table: "SheetOfferAreaItem");

            migrationBuilder.DropColumn(
                name: "WithIsolationsAndInstallations",
                table: "SheetOfferAreaItem");
        }
    }
}
