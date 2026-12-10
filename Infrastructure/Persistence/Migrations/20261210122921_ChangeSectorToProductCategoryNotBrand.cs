using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BrilliantSystem.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class ChangeSectorToProductCategoryNotBrand : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Brand_Sector_SectorId",
                table: "Brand");

            migrationBuilder.DropIndex(
                name: "IX_Brand_SectorId",
                table: "Brand");

            migrationBuilder.DropColumn(
                name: "SectorId",
                table: "Brand");

            migrationBuilder.AddColumn<Guid>(
                name: "SectorId",
                table: "ProductCategories",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProductCategories_SectorId",
                table: "ProductCategories",
                column: "SectorId");

            migrationBuilder.AddForeignKey(
                name: "FK_ProductCategories_Sector_SectorId",
                table: "ProductCategories",
                column: "SectorId",
                principalTable: "Sector",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ProductCategories_Sector_SectorId",
                table: "ProductCategories");

            migrationBuilder.DropIndex(
                name: "IX_ProductCategories_SectorId",
                table: "ProductCategories");

            migrationBuilder.DropColumn(
                name: "SectorId",
                table: "ProductCategories");

            migrationBuilder.AddColumn<Guid>(
                name: "SectorId",
                table: "Brand",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Brand_SectorId",
                table: "Brand",
                column: "SectorId");

            migrationBuilder.AddForeignKey(
                name: "FK_Brand_Sector_SectorId",
                table: "Brand",
                column: "SectorId",
                principalTable: "Sector",
                principalColumn: "Id");
        }
    }
}
