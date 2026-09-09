using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BrilliantSystem.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class RemoveAdvanceMonetaryCategoryAndCashTransactionMonetaryCategory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AdvanceMonetaryCategory");

            migrationBuilder.DropTable(
                name: "CashTransactionMonetaryCategory");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AdvanceMonetaryCategory",
                columns: table => new
                {
                    AdvanceId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MonetaryCategoryId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Amount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AdvanceMonetaryCategory", x => new { x.AdvanceId, x.Id });
                    table.ForeignKey(
                        name: "FK_AdvanceMonetaryCategory_Advance_AdvanceId",
                        column: x => x.AdvanceId,
                        principalTable: "Advance",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AdvanceMonetaryCategory_MonetaryCategory_MonetaryCategoryId",
                        column: x => x.MonetaryCategoryId,
                        principalTable: "MonetaryCategory",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CashTransactionMonetaryCategory",
                columns: table => new
                {
                    CashTransactionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MonetaryCategoryId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Amount = table.Column<int>(type: "int", nullable: false),
                    MonetryCategoryId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CashTransactionMonetaryCategory", x => new { x.CashTransactionId, x.Id });
                    table.ForeignKey(
                        name: "FK_CashTransactionMonetaryCategory_CashTransaction_CashTransactionId",
                        column: x => x.CashTransactionId,
                        principalTable: "CashTransaction",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CashTransactionMonetaryCategory_MonetaryCategory_MonetaryCategoryId",
                        column: x => x.MonetaryCategoryId,
                        principalTable: "MonetaryCategory",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AdvanceMonetaryCategory_MonetaryCategoryId",
                table: "AdvanceMonetaryCategory",
                column: "MonetaryCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_CashTransactionMonetaryCategory_MonetaryCategoryId",
                table: "CashTransactionMonetaryCategory",
                column: "MonetaryCategoryId");
        }
    }
}
