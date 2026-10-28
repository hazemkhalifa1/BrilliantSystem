using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BrilliantSystem.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class RenameProductPriceAddSellingPrice : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // The old single Price column was the buying price, so keep its data as PurchasePrice.
            migrationBuilder.RenameColumn(
                name: "Price",
                table: "Product",
                newName: "PurchasePrice");

            migrationBuilder.AddColumn<decimal>(
                name: "SellingPrice",
                table: "Product",
                type: "decimal(18,4)",
                precision: 18,
                scale: 4,
                nullable: false,
                defaultValue: 0m);

            // Existing products had no selling price yet: start from the purchase price
            // so offers and edits keep working until someone sets a real selling price.
            migrationBuilder.Sql("UPDATE Product SET SellingPrice = PurchasePrice;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SellingPrice",
                table: "Product");

            migrationBuilder.RenameColumn(
                name: "PurchasePrice",
                table: "Product",
                newName: "Price");
        }
    }
}
