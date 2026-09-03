using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BrilliantSystem.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class HandleCashTransaction : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CashTransaction_Users_AppUserId",
                table: "CashTransaction");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "CashTransaction");

            migrationBuilder.AddForeignKey(
                name: "FK_CashTransaction_Users_AppUserId",
                table: "CashTransaction",
                column: "AppUserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CashTransaction_Users_AppUserId",
                table: "CashTransaction");

            migrationBuilder.AddColumn<Guid>(
                name: "UserId",
                table: "CashTransaction",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddForeignKey(
                name: "FK_CashTransaction_Users_AppUserId",
                table: "CashTransaction",
                column: "AppUserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
