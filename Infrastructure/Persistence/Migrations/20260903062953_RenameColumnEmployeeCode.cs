using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BrilliantSystem.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class RenameColumnEmployeeCode : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "EmpolyeeCode",
                table: "Employee",
                newName: "EmployeeCode");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "EmployeeCode",
                table: "Employee",
                newName: "EmpolyeeCode");
        }
    }
}
