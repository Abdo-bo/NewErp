using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Almotkaml.HR.EntityCore.Migrations
{
    public partial class AddSalaryDataForDelegation : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "SanctionClassification",
                table: "SanctionTypes",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "BasicSalary",
                table: "Delegations",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<int>(
                name: "Bouns",
                table: "Delegations",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DegreeNow",
                table: "Delegations",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SanctionClassification",
                table: "SanctionTypes");

            migrationBuilder.DropColumn(
                name: "BasicSalary",
                table: "Delegations");

            migrationBuilder.DropColumn(
                name: "Bouns",
                table: "Delegations");

            migrationBuilder.DropColumn(
                name: "DegreeNow",
                table: "Delegations");
        }
    }
}
