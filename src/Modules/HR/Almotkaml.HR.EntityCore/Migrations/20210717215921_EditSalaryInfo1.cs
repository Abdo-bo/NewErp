using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Almotkaml.HR.EntityCore.Migrations
{
    public partial class EditSalaryInfo1 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "FinancialBouns",
                table: "SalaryInfos",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "FinancialDegree",
                table: "SalaryInfos",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FinancialBouns",
                table: "SalaryInfos");

            migrationBuilder.DropColumn(
                name: "FinancialDegree",
                table: "SalaryInfos");
        }
    }
}
