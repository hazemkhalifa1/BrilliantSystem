using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BrilliantSystem.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class FixConflictBetweenEmailAndAddress : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Address",
                table: "CustomerContactPeople",
                newName: "Email");

            migrationBuilder.RenameColumn(
                name: "Email",
                table: "Customer",
                newName: "Address");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Email",
                table: "CustomerContactPeople",
                newName: "Address");

            migrationBuilder.RenameColumn(
                name: "Address",
                table: "Customer",
                newName: "Email");
        }
    }
}
