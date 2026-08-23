using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BrilliantSystem.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddCustomerAccountColumns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Employee: optional link to its ledger account (existing rows stay NULL).
            migrationBuilder.AddColumn<Guid>(
                name: "AccountId",
                table: "Employee",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Employee_AccountId",
                table: "Employee",
                column: "AccountId");

            migrationBuilder.AddForeignKey(
                name: "FK_Employee_Accounts_AccountId",
                table: "Employee",
                column: "AccountId",
                principalTable: "Accounts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            // Customer: per-customer ledger accounts. Table is empty, so
            // required Guid columns can be added without defaults.
            migrationBuilder.AddColumn<Guid>(
                name: "AdvancePaymentAccountId",
                table: "Customer",
                type: "uniqueidentifier",
                nullable: false);

            migrationBuilder.AddColumn<Guid>(
                name: "TRAccountId",
                table: "Customer",
                type: "uniqueidentifier",
                nullable: false);

            migrationBuilder.AddColumn<Guid>(
                name: "WIPAccountId",
                table: "Customer",
                type: "uniqueidentifier",
                nullable: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "WIPAccountId",
                table: "Customer");

            migrationBuilder.DropColumn(
                name: "TRAccountId",
                table: "Customer");

            migrationBuilder.DropColumn(
                name: "AdvancePaymentAccountId",
                table: "Customer");

            migrationBuilder.DropForeignKey(
                name: "FK_Employee_Accounts_AccountId",
                table: "Employee");

            migrationBuilder.DropIndex(
                name: "IX_Employee_AccountId",
                table: "Employee");

            migrationBuilder.DropColumn(
                name: "AccountId",
                table: "Employee");
        }
    }
}
