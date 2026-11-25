using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BrilliantSystem.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddRequestToSalesData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "RequestId",
                table: "SalesDatas",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_SalesDatas_RequestId",
                table: "SalesDatas",
                column: "RequestId");

            migrationBuilder.AddForeignKey(
                name: "FK_SalesDatas_Requests_RequestId",
                table: "SalesDatas",
                column: "RequestId",
                principalTable: "Requests",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SalesDatas_Requests_RequestId",
                table: "SalesDatas");

            migrationBuilder.DropIndex(
                name: "IX_SalesDatas_RequestId",
                table: "SalesDatas");

            migrationBuilder.DropColumn(
                name: "RequestId",
                table: "SalesDatas");
        }
    }
}
