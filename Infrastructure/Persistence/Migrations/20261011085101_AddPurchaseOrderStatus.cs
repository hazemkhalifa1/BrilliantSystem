using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BrilliantSystem.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddPurchaseOrderStatus : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ReleaseOrderItem_Price",
                table: "OrderItem");

            migrationBuilder.AddColumn<Guid>(
                name: "RequestId",
                table: "PurchaseOrder",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Status",
                table: "PurchaseOrder",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "CashTransactionNum",
                table: "CashTransaction",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseOrder_RequestId",
                table: "PurchaseOrder",
                column: "RequestId",
                unique: true,
                filter: "[RequestId] IS NOT NULL");

            migrationBuilder.AddForeignKey(
                name: "FK_PurchaseOrder_Requests_RequestId",
                table: "PurchaseOrder",
                column: "RequestId",
                principalTable: "Requests",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PurchaseOrder_Requests_RequestId",
                table: "PurchaseOrder");

            migrationBuilder.DropIndex(
                name: "IX_PurchaseOrder_RequestId",
                table: "PurchaseOrder");

            migrationBuilder.DropColumn(
                name: "RequestId",
                table: "PurchaseOrder");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "PurchaseOrder");

            migrationBuilder.DropColumn(
                name: "CashTransactionNum",
                table: "CashTransaction");

            migrationBuilder.AddColumn<decimal>(
                name: "ReleaseOrderItem_Price",
                table: "OrderItem",
                type: "decimal(18,2)",
                nullable: true);
        }
    }
}
