using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Almotkaml.HR.EntityCore.Migrations
{
    public partial class salaryFU : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "AbsenceValue",
                table: "Salaries",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "CompanyShareValue",
                table: "Salaries",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "EmployeeShareValue",
                table: "Salaries",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "ExemptionTaxValue",
                table: "Salaries",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "ExtraWorkVacationValue",
                table: "Salaries",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "ExtraWorkValue",
                table: "Salaries",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "FinalSalaryValue",
                table: "Salaries",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "IncomeTaxValue",
                table: "Salaries",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "JihadTaxValue",
                table: "Salaries",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "NetSalaryValue",
                table: "Salaries",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "Reward",
                table: "Salaries",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "SafeShareValue",
                table: "Salaries",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "SickLeaveValue",
                table: "Salaries",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "SickVacationValue",
                table: "Salaries",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "SolidarityFundValue",
                table: "Salaries",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "StampTaxValue",
                table: "Salaries",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "SubjectSalaryValue",
                table: "Salaries",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "SubsistenceValue",
                table: "Salaries",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "TotalDiscountValue",
                table: "Salaries",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "TotalSalaryValue",
                table: "Salaries",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AbsenceValue",
                table: "Salaries");

            migrationBuilder.DropColumn(
                name: "CompanyShareValue",
                table: "Salaries");

            migrationBuilder.DropColumn(
                name: "EmployeeShareValue",
                table: "Salaries");

            migrationBuilder.DropColumn(
                name: "ExemptionTaxValue",
                table: "Salaries");

            migrationBuilder.DropColumn(
                name: "ExtraWorkVacationValue",
                table: "Salaries");

            migrationBuilder.DropColumn(
                name: "ExtraWorkValue",
                table: "Salaries");

            migrationBuilder.DropColumn(
                name: "FinalSalaryValue",
                table: "Salaries");

            migrationBuilder.DropColumn(
                name: "IncomeTaxValue",
                table: "Salaries");

            migrationBuilder.DropColumn(
                name: "JihadTaxValue",
                table: "Salaries");

            migrationBuilder.DropColumn(
                name: "NetSalaryValue",
                table: "Salaries");

            migrationBuilder.DropColumn(
                name: "Reward",
                table: "Salaries");

            migrationBuilder.DropColumn(
                name: "SafeShareValue",
                table: "Salaries");

            migrationBuilder.DropColumn(
                name: "SickLeaveValue",
                table: "Salaries");

            migrationBuilder.DropColumn(
                name: "SickVacationValue",
                table: "Salaries");

            migrationBuilder.DropColumn(
                name: "SolidarityFundValue",
                table: "Salaries");

            migrationBuilder.DropColumn(
                name: "StampTaxValue",
                table: "Salaries");

            migrationBuilder.DropColumn(
                name: "SubjectSalaryValue",
                table: "Salaries");

            migrationBuilder.DropColumn(
                name: "SubsistenceValue",
                table: "Salaries");

            migrationBuilder.DropColumn(
                name: "TotalDiscountValue",
                table: "Salaries");

            migrationBuilder.DropColumn(
                name: "TotalSalaryValue",
                table: "Salaries");
        }
    }
}
