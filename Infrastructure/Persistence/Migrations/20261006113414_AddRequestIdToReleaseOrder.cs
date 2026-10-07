using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BrilliantSystem.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddRequestIdToReleaseOrder : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "RequestId",
                table: "ReleaseOrder",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AlterColumn<string>(
                name: "Discriminator",
                table: "OrderItem",
                type: "nvarchar(21)",
                maxLength: 21,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(13)",
                oldMaxLength: 13);

            migrationBuilder.AddColumn<decimal>(
                name: "ReleaseOrderItem_Price",
                table: "OrderItem",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ReleaseOrder_RequestId",
                table: "ReleaseOrder",
                column: "RequestId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_ReleaseOrder_Requests_RequestId",
                table: "ReleaseOrder",
                column: "RequestId",
                principalTable: "Requests",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ReleaseOrder_Requests_RequestId",
                table: "ReleaseOrder");

            migrationBuilder.DropIndex(
                name: "IX_ReleaseOrder_RequestId",
                table: "ReleaseOrder");

            migrationBuilder.DropColumn(
                name: "RequestId",
                table: "ReleaseOrder");

            migrationBuilder.DropColumn(
                name: "ReleaseOrderItem_Price",
                table: "OrderItem");

            migrationBuilder.AlterColumn<string>(
                name: "Discriminator",
                table: "OrderItem",
                type: "nvarchar(13)",
                maxLength: 13,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(21)",
                oldMaxLength: 21);
        }
    }
}
