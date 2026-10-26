using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BrilliantSystem.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddSalesEngineerToSheetOfferAndChangeInstallationDateAndSupplyDateAndOfferValidity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "SupplyDate",
                table: "SheetOffer",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<string>(
                name: "OfferValidity",
                table: "SheetOffer",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<string>(
                name: "InstallationDate",
                table: "SheetOffer",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AddColumn<Guid>(
                name: "SalesEngineerId",
                table: "SheetOffer",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_SheetOffer_SalesEngineerId",
                table: "SheetOffer",
                column: "SalesEngineerId");

            migrationBuilder.AddForeignKey(
                name: "FK_SheetOffer_Employee_SalesEngineerId",
                table: "SheetOffer",
                column: "SalesEngineerId",
                principalTable: "Employee",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SheetOffer_Employee_SalesEngineerId",
                table: "SheetOffer");

            migrationBuilder.DropIndex(
                name: "IX_SheetOffer_SalesEngineerId",
                table: "SheetOffer");

            migrationBuilder.DropColumn(
                name: "SalesEngineerId",
                table: "SheetOffer");

            migrationBuilder.AlterColumn<DateTime>(
                name: "SupplyDate",
                table: "SheetOffer",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<DateTime>(
                name: "OfferValidity",
                table: "SheetOffer",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<DateTime>(
                name: "InstallationDate",
                table: "SheetOffer",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");
        }
    }
}
