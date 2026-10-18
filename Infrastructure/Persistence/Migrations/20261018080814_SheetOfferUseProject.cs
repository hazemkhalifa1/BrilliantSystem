using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BrilliantSystem.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class SheetOfferUseProject : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SheetOffer_Customer_CustomerId",
                table: "SheetOffer");

            migrationBuilder.RenameColumn(
                name: "CustomerId",
                table: "SheetOffer",
                newName: "ProjectId");

            migrationBuilder.RenameIndex(
                name: "IX_SheetOffer_CustomerId",
                table: "SheetOffer",
                newName: "IX_SheetOffer_ProjectId");

            migrationBuilder.AddForeignKey(
                name: "FK_SheetOffer_Project_ProjectId",
                table: "SheetOffer",
                column: "ProjectId",
                principalTable: "Project",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SheetOffer_Project_ProjectId",
                table: "SheetOffer");

            migrationBuilder.RenameColumn(
                name: "ProjectId",
                table: "SheetOffer",
                newName: "CustomerId");

            migrationBuilder.RenameIndex(
                name: "IX_SheetOffer_ProjectId",
                table: "SheetOffer",
                newName: "IX_SheetOffer_CustomerId");

            migrationBuilder.AddForeignKey(
                name: "FK_SheetOffer_Customer_CustomerId",
                table: "SheetOffer",
                column: "CustomerId",
                principalTable: "Customer",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
