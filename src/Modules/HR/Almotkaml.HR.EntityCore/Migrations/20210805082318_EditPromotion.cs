using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Almotkaml.HR.EntityCore.Migrations
{
    public partial class EditPromotion : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Promotions_Employees_EmployeeId",
                table: "Promotions");

            migrationBuilder.DropIndex(
                name: "IX_Promotions_EmployeeId",
                table: "Promotions");

            migrationBuilder.AddColumn<DateTime>(
                name: "DeathDate",
                table: "EndServiceses",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<bool>(
                name: "IsStillPay",
                table: "EndServiceses",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateIndex(
                name: "IX_Promotions_EmployeeId",
                table: "Promotions",
                column: "EmployeeId");

            migrationBuilder.AddForeignKey(
                name: "FK_Promotions_Employees_EmployeeId",
                table: "Promotions",
                column: "EmployeeId",
                principalTable: "Employees",
                principalColumn: "EmployeeId",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Promotions_Employees_EmployeeId",
                table: "Promotions");

            migrationBuilder.DropIndex(
                name: "IX_Promotions_EmployeeId",
                table: "Promotions");

            migrationBuilder.DropColumn(
                name: "DeathDate",
                table: "EndServiceses");

            migrationBuilder.DropColumn(
                name: "IsStillPay",
                table: "EndServiceses");

            migrationBuilder.CreateIndex(
                name: "IX_Promotions_EmployeeId",
                table: "Promotions",
                column: "EmployeeId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Promotions_Employees_EmployeeId",
                table: "Promotions",
                column: "EmployeeId",
                principalTable: "Employees",
                principalColumn: "EmployeeId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
