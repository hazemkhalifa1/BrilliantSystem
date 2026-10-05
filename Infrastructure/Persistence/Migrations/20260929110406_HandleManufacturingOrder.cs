using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BrilliantSystem.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class HandleManufacturingOrder : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BOMList_ManufacturingOrder_ManufacturingOrderId",
                table: "BOMList");

            migrationBuilder.DropIndex(
                name: "IX_BOMList_FinalProductId",
                table: "BOMList");

            migrationBuilder.DropIndex(
                name: "IX_BOMList_ManufacturingOrderId",
                table: "BOMList");

            migrationBuilder.DropColumn(
                name: "ManufacturingOrderId",
                table: "BOMList");

            migrationBuilder.AddColumn<string>(
                name: "Notes",
                table: "ManufacturingOrder",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateOnly>(
                name: "PlannedDate",
                table: "ManufacturingOrder",
                type: "date",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "RequestId",
                table: "ManufacturingOrder",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Status",
                table: "ManufacturingOrder",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_ManufacturingOrder_BOMListId",
                table: "ManufacturingOrder",
                column: "BOMListId");

            migrationBuilder.CreateIndex(
                name: "IX_ManufacturingOrder_RequestId",
                table: "ManufacturingOrder",
                column: "RequestId",
                unique: true,
                filter: "[RequestId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_BOMList_FinalProductId",
                table: "BOMList",
                column: "FinalProductId");

            migrationBuilder.AddForeignKey(
                name: "FK_ManufacturingOrder_BOMList_BOMListId",
                table: "ManufacturingOrder",
                column: "BOMListId",
                principalTable: "BOMList",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ManufacturingOrder_Requests_RequestId",
                table: "ManufacturingOrder",
                column: "RequestId",
                principalTable: "Requests",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ManufacturingOrder_BOMList_BOMListId",
                table: "ManufacturingOrder");

            migrationBuilder.DropForeignKey(
                name: "FK_ManufacturingOrder_Requests_RequestId",
                table: "ManufacturingOrder");

            migrationBuilder.DropIndex(
                name: "IX_ManufacturingOrder_BOMListId",
                table: "ManufacturingOrder");

            migrationBuilder.DropIndex(
                name: "IX_ManufacturingOrder_RequestId",
                table: "ManufacturingOrder");

            migrationBuilder.DropIndex(
                name: "IX_BOMList_FinalProductId",
                table: "BOMList");

            migrationBuilder.DropColumn(
                name: "Notes",
                table: "ManufacturingOrder");

            migrationBuilder.DropColumn(
                name: "PlannedDate",
                table: "ManufacturingOrder");

            migrationBuilder.DropColumn(
                name: "RequestId",
                table: "ManufacturingOrder");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "ManufacturingOrder");

            migrationBuilder.AddColumn<Guid>(
                name: "ManufacturingOrderId",
                table: "BOMList",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_BOMList_FinalProductId",
                table: "BOMList",
                column: "FinalProductId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_BOMList_ManufacturingOrderId",
                table: "BOMList",
                column: "ManufacturingOrderId",
                unique: true,
                filter: "[ManufacturingOrderId] IS NOT NULL");

            migrationBuilder.AddForeignKey(
                name: "FK_BOMList_ManufacturingOrder_ManufacturingOrderId",
                table: "BOMList",
                column: "ManufacturingOrderId",
                principalTable: "ManufacturingOrder",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
