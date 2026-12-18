using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Almotkaml.HR.EntityCore.Migrations
{
    public partial class EditUnit : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "DivisionId",
                table: "Units",
                nullable: true,
                oldClrType: typeof(int));

            migrationBuilder.AddColumn<int>(
                name: "DepartmentId",
                table: "Units",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Units_DepartmentId",
                table: "Units",
                column: "DepartmentId");

            migrationBuilder.AddForeignKey(
                name: "FK_Units_Departments_DepartmentId",
                table: "Units",
                column: "DepartmentId",
                principalTable: "Departments",
                principalColumn: "DepartmentId",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Units_Departments_DepartmentId",
                table: "Units");

            migrationBuilder.DropIndex(
                name: "IX_Units_DepartmentId",
                table: "Units");

            migrationBuilder.DropColumn(
                name: "DepartmentId",
                table: "Units");

            migrationBuilder.AlterColumn<int>(
                name: "DivisionId",
                table: "Units",
                nullable: false,
                oldClrType: typeof(int),
                oldNullable: true);
        }
    }
}
