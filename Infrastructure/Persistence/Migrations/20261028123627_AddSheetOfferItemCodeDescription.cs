using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BrilliantSystem.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddSheetOfferItemCodeDescription : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SheetOfferAreaItem_Product_ProductId",
                table: "SheetOfferAreaItem");

            migrationBuilder.AlterColumn<Guid>(
                name: "ProductId",
                table: "SheetOfferAreaItem",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AddColumn<string>(
                name: "Code",
                table: "SheetOfferAreaItem",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "SheetOfferAreaItem",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: false,
                defaultValue: "");

            // give the rows that already exist their 1, 2, 3 ... codes
            migrationBuilder.Sql(@"
                WITH ranked AS (
                    SELECT Id,
                           ROW_NUMBER() OVER (
                               PARTITION BY SheetOfferAreaSheetOfferId, SheetOfferAreaId
                               ORDER BY Id) AS rn
                    FROM SheetOfferAreaItem
                )
                UPDATE item
                   SET item.Code = CAST(ranked.rn AS nvarchar(20))
                  FROM SheetOfferAreaItem AS item
                  JOIN ranked ON ranked.Id = item.Id;");

            migrationBuilder.AddForeignKey(
                name: "FK_SheetOfferAreaItem_Product_ProductId",
                table: "SheetOfferAreaItem",
                column: "ProductId",
                principalTable: "Product",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SheetOfferAreaItem_Product_ProductId",
                table: "SheetOfferAreaItem");

            migrationBuilder.DropColumn(
                name: "Code",
                table: "SheetOfferAreaItem");

            migrationBuilder.DropColumn(
                name: "Description",
                table: "SheetOfferAreaItem");

            migrationBuilder.AlterColumn<Guid>(
                name: "ProductId",
                table: "SheetOfferAreaItem",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_SheetOfferAreaItem_Product_ProductId",
                table: "SheetOfferAreaItem",
                column: "ProductId",
                principalTable: "Product",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
