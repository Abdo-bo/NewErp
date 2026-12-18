using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Almotkaml.HR.EntityCore.Migrations
{
    public partial class removeEV : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_VacationBalanceDetails_Employees_EmployeeId1",
                table: "VacationBalanceDetails");

            migrationBuilder.DropIndex(
                name: "IX_VacationBalanceDetails_EmployeeId1",
                table: "VacationBalanceDetails");

            migrationBuilder.DropColumn(
                name: "EmployeeId1",
                table: "VacationBalanceDetails");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "EmployeeId1",
                table: "VacationBalanceDetails",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_VacationBalanceDetails_EmployeeId1",
                table: "VacationBalanceDetails",
                column: "EmployeeId1");

            migrationBuilder.AddForeignKey(
                name: "FK_VacationBalanceDetails_Employees_EmployeeId1",
                table: "VacationBalanceDetails",
                column: "EmployeeId1",
                principalTable: "Employees",
                principalColumn: "EmployeeId",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
