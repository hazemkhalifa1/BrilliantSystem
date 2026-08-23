using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BrilliantSystem.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class MakeBOMListManufacturingOrderOptional : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_BOMList_ManufacturingOrderId",
                table: "BOMList");

            migrationBuilder.AlterColumn<Guid>(
                name: "ManufacturingOrderId",
                table: "BOMList",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.CreateIndex(
                name: "IX_BOMList_ManufacturingOrderId",
                table: "BOMList",
                column: "ManufacturingOrderId",
                unique: true,
                filter: "[ManufacturingOrderId] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_BOMList_ManufacturingOrderId",
                table: "BOMList");

            migrationBuilder.AlterColumn<Guid>(
                name: "ManufacturingOrderId",
                table: "BOMList",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_BOMList_ManufacturingOrderId",
                table: "BOMList",
                column: "ManufacturingOrderId",
                unique: true);
        }
    }
}
