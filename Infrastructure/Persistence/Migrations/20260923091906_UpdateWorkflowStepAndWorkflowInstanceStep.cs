using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BrilliantSystem.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class UpdateWorkflowStepAndWorkflowInstanceStep : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ShiftPolicy_Shifts_ShiftId",
                table: "ShiftPolicy");

            migrationBuilder.DropForeignKey(
                name: "FK_WorkflowSteps_Department_DepartmentId",
                table: "WorkflowSteps");

            migrationBuilder.DropIndex(
                name: "IX_WorkflowSteps_DepartmentId",
                table: "WorkflowSteps");

            migrationBuilder.DropColumn(
                name: "DepartmentId",
                table: "WorkflowSteps");

            migrationBuilder.AddColumn<Guid>(
                name: "AssignedDepartmentId",
                table: "WorkflowInstanceSteps",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "ShiftId",
                table: "ShiftPolicy",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.CreateIndex(
                name: "IX_WorkflowInstanceSteps_AssignedDepartmentId",
                table: "WorkflowInstanceSteps",
                column: "AssignedDepartmentId");

            migrationBuilder.AddForeignKey(
                name: "FK_ShiftPolicy_Shifts_ShiftId",
                table: "ShiftPolicy",
                column: "ShiftId",
                principalTable: "Shifts",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_WorkflowInstanceSteps_Department_AssignedDepartmentId",
                table: "WorkflowInstanceSteps",
                column: "AssignedDepartmentId",
                principalTable: "Department",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ShiftPolicy_Shifts_ShiftId",
                table: "ShiftPolicy");

            migrationBuilder.DropForeignKey(
                name: "FK_WorkflowInstanceSteps_Department_AssignedDepartmentId",
                table: "WorkflowInstanceSteps");

            migrationBuilder.DropIndex(
                name: "IX_WorkflowInstanceSteps_AssignedDepartmentId",
                table: "WorkflowInstanceSteps");

            migrationBuilder.DropColumn(
                name: "AssignedDepartmentId",
                table: "WorkflowInstanceSteps");

            migrationBuilder.AddColumn<Guid>(
                name: "DepartmentId",
                table: "WorkflowSteps",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "ShiftId",
                table: "ShiftPolicy",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_WorkflowSteps_DepartmentId",
                table: "WorkflowSteps",
                column: "DepartmentId");

            migrationBuilder.AddForeignKey(
                name: "FK_ShiftPolicy_Shifts_ShiftId",
                table: "ShiftPolicy",
                column: "ShiftId",
                principalTable: "Shifts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_WorkflowSteps_Department_DepartmentId",
                table: "WorkflowSteps",
                column: "DepartmentId",
                principalTable: "Department",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
