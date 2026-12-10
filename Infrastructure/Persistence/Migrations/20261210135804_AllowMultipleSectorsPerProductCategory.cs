using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BrilliantSystem.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AllowMultipleSectorsPerProductCategory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ProductCategorySectors",
                columns: table => new
                {
                    ProductCategoryId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SectorId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductCategorySectors", x => new { x.ProductCategoryId, x.SectorId });
                    table.ForeignKey(
                        name: "FK_ProductCategorySectors_ProductCategories_ProductCategoryId",
                        column: x => x.ProductCategoryId,
                        principalTable: "ProductCategories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ProductCategorySectors_Sector_SectorId",
                        column: x => x.SectorId,
                        principalTable: "Sector",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ProductCategorySectors_SectorId",
                table: "ProductCategorySectors",
                column: "SectorId");

            migrationBuilder.Sql(
                """
                INSERT INTO [ProductCategorySectors] ([ProductCategoryId], [SectorId])
                SELECT [Id], [SectorId]
                FROM [ProductCategories]
                WHERE [SectorId] IS NOT NULL;
                """);

            migrationBuilder.DropForeignKey(
                name: "FK_ProductCategories_Sector_SectorId",
                table: "ProductCategories");

            migrationBuilder.DropIndex(
                name: "IX_ProductCategories_SectorId",
                table: "ProductCategories");

            migrationBuilder.DropColumn(
                name: "SectorId",
                table: "ProductCategories");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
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

            migrationBuilder.Sql(
                """
                UPDATE pc
                SET pc.[SectorId] = src.[SectorId]
                FROM [ProductCategories] pc
                CROSS APPLY (
                    SELECT TOP (1) pcs.[SectorId]
                    FROM [ProductCategorySectors] pcs
                    WHERE pcs.[ProductCategoryId] = pc.[Id]
                ) src;
                """);

            migrationBuilder.DropTable(
                name: "ProductCategorySectors");
        }
    }
}
