using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BrilliantSystem.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class RenamePearntIdToParentIdInAccount : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Accounts_Accounts_PearntAccountId",
                table: "Accounts");

            migrationBuilder.RenameColumn(
                name: "PearntAccountId",
                table: "Accounts",
                newName: "ParentAccountId");

            migrationBuilder.RenameIndex(
                name: "IX_Accounts_PearntAccountId",
                table: "Accounts",
                newName: "IX_Accounts_ParentAccountId");

            migrationBuilder.AddForeignKey(
                name: "FK_Accounts_Accounts_ParentAccountId",
                table: "Accounts",
                column: "ParentAccountId",
                principalTable: "Accounts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Accounts_Accounts_ParentAccountId",
                table: "Accounts");

            migrationBuilder.RenameColumn(
                name: "ParentAccountId",
                table: "Accounts",
                newName: "PearntAccountId");

            migrationBuilder.RenameIndex(
                name: "IX_Accounts_ParentAccountId",
                table: "Accounts",
                newName: "IX_Accounts_PearntAccountId");

            migrationBuilder.AddForeignKey(
                name: "FK_Accounts_Accounts_PearntAccountId",
                table: "Accounts",
                column: "PearntAccountId",
                principalTable: "Accounts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
