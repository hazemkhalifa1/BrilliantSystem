using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BrilliantSystem.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddDepartmentIdToWorkflow : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "DepartmentId",
                table: "WorkflowSteps",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_WorkflowSteps_DepartmentId",
                table: "WorkflowSteps",
                column: "DepartmentId");

            migrationBuilder.AddForeignKey(
                name: "FK_WorkflowSteps_Department_DepartmentId",
                table: "WorkflowSteps",
                column: "DepartmentId",
                principalTable: "Department",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_WorkflowSteps_Department_DepartmentId",
                table: "WorkflowSteps");

            migrationBuilder.DropIndex(
                name: "IX_WorkflowSteps_DepartmentId",
                table: "WorkflowSteps");

            migrationBuilder.DropColumn(
                name: "DepartmentId",
                table: "WorkflowSteps");
        }
    }
}
