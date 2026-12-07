using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BrilliantSystem.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddContactPeopleToCustomer : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CustomerContactPeople",
                columns: table => new
                {
                    CustomerId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Title = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    Address = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CustomerContactPeople", x => new { x.CustomerId, x.Id });
                    table.ForeignKey(
                        name: "FK_CustomerContactPeople_Customer_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customer",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            // Preserve the existing single phone/address as the first contact person.
            migrationBuilder.Sql("""
                INSERT INTO [CustomerContactPeople] ([CustomerId], [Name], [Title], [PhoneNumber], [Address])
                SELECT [Id], NULL, NULL,
                       NULLIF(LTRIM(RTRIM([PhoneNumber])), ''),
                       NULLIF(LTRIM(RTRIM([Address])), '')
                FROM [Customer]
                WHERE NULLIF(LTRIM(RTRIM([PhoneNumber])), '') IS NOT NULL
                   OR NULLIF(LTRIM(RTRIM([Address])), '') IS NOT NULL;
                """);

            migrationBuilder.DropColumn(
                name: "Address",
                table: "Customer");

            migrationBuilder.DropColumn(
                name: "CommercialRegistrationNumber",
                table: "Customer");

            migrationBuilder.DropColumn(
                name: "PhoneNumber",
                table: "Customer");

            migrationBuilder.DropColumn(
                name: "TaxCardNumber",
                table: "Customer");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Address",
                table: "Customer",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "CommercialRegistrationNumber",
                table: "Customer",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "PhoneNumber",
                table: "Customer",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "TaxCardNumber",
                table: "Customer",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.Sql("""
                UPDATE c
                SET [PhoneNumber] = ISNULL((
                        SELECT TOP 1 p.[PhoneNumber]
                        FROM [CustomerContactPeople] p
                        WHERE p.[CustomerId] = c.[Id]
                        ORDER BY p.[Id]
                    ), ''),
                    [Address] = ISNULL((
                        SELECT TOP 1 p.[Address]
                        FROM [CustomerContactPeople] p
                        WHERE p.[CustomerId] = c.[Id]
                        ORDER BY p.[Id]
                    ), '')
                FROM [Customer] c;
                """);

            migrationBuilder.DropTable(
                name: "CustomerContactPeople");
        }
    }
}
