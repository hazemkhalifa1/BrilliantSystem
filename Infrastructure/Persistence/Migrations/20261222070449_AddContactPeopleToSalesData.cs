using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BrilliantSystem.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddContactPeopleToSalesData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AdminJob",
                table: "SalesDatas");

            migrationBuilder.DropColumn(
                name: "AdminName",
                table: "SalesDatas");

            migrationBuilder.DropColumn(
                name: "AdminPhoneNum",
                table: "SalesDatas");

            migrationBuilder.CreateTable(
                name: "SalesDatas_ContactPeople",
                columns: table => new
                {
                    SalesDataId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SalesDatas_ContactPeople", x => new { x.SalesDataId, x.Id });
                    table.ForeignKey(
                        name: "FK_SalesDatas_ContactPeople_SalesDatas_SalesDataId",
                        column: x => x.SalesDataId,
                        principalTable: "SalesDatas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SalesDatas_ContactPeople");

            migrationBuilder.AddColumn<string>(
                name: "AdminJob",
                table: "SalesDatas",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "AdminName",
                table: "SalesDatas",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "AdminPhoneNum",
                table: "SalesDatas",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
