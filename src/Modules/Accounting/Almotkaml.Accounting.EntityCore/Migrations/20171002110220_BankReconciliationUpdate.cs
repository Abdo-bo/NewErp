using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Almotkaml.Accounting.EntityCore.Migrations
{
    public partial class BankReconciliationUpdate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Date",
                table: "BankReconciliations",
                newName: "DateTo");

            migrationBuilder.RenameColumn(
                name: "Balance",
                table: "BankReconciliations",
                newName: "LastDurationBalance");

            migrationBuilder.AddColumn<DateTime>(
                name: "DateFrom",
                table: "BankReconciliations",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<decimal>(
                name: "FirstDurationBalance",
                table: "BankReconciliations",
                type: "decimal(18,3)",
                nullable: false,
                defaultValue: 0m);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DateFrom",
                table: "BankReconciliations");

            migrationBuilder.DropColumn(
                name: "FirstDurationBalance",
                table: "BankReconciliations");

            migrationBuilder.RenameColumn(
                name: "LastDurationBalance",
                table: "BankReconciliations",
                newName: "Balance");

            migrationBuilder.RenameColumn(
                name: "DateTo",
                table: "BankReconciliations",
                newName: "Date");
        }
    }
}
