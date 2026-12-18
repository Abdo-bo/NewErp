using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Almotkaml.HR.EntityCore.Migrations
{
    public partial class fixdatabase : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "Alimony",
                table: "SalaryInfos",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<int>(
                name: "CourtName",
                table: "SalaryInfos",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "Differences",
                table: "SalaryInfos",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "PremiumActive",
                table: "SalaryInfos",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<bool>(
                name: "PremiumIsActive",
                table: "SalaryInfos",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<decimal>(
                name: "Differences",
                table: "Salaries",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "PremiumActive",
                table: "Salaries",
                nullable: false,
                defaultValue: 0m);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Alimony",
                table: "SalaryInfos");

            migrationBuilder.DropColumn(
                name: "CourtName",
                table: "SalaryInfos");

            migrationBuilder.DropColumn(
                name: "Differences",
                table: "SalaryInfos");

            migrationBuilder.DropColumn(
                name: "PremiumActive",
                table: "SalaryInfos");

            migrationBuilder.DropColumn(
                name: "PremiumIsActive",
                table: "SalaryInfos");

            migrationBuilder.DropColumn(
                name: "Differences",
                table: "Salaries");

            migrationBuilder.DropColumn(
                name: "PremiumActive",
                table: "Salaries");
        }
    }
}
