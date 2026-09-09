using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BrilliantSystem.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class HandleDalyLogAndAddEmployeeId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "EmployeeId",
                table: "DailyAttendanceLogs",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_DailyAttendanceLogs_EmployeeId",
                table: "DailyAttendanceLogs",
                column: "EmployeeId");

            migrationBuilder.AddForeignKey(
                name: "FK_DailyAttendanceLogs_Employee_EmployeeId",
                table: "DailyAttendanceLogs",
                column: "EmployeeId",
                principalTable: "Employee",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DailyAttendanceLogs_Employee_EmployeeId",
                table: "DailyAttendanceLogs");

            migrationBuilder.DropIndex(
                name: "IX_DailyAttendanceLogs_EmployeeId",
                table: "DailyAttendanceLogs");

            migrationBuilder.DropColumn(
                name: "EmployeeId",
                table: "DailyAttendanceLogs");
        }
    }
}
