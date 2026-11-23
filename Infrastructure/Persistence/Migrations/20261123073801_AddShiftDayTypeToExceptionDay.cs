using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BrilliantSystem.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddShiftDayTypeToExceptionDay : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DayType",
                table: "ExceptionDay",
                type: "int",
                nullable: false,
                defaultValue: 2);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DayType",
                table: "ExceptionDay");
        }
    }
}
