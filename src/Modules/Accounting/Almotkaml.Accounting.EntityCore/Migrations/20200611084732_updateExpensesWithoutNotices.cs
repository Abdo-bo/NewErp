using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Almotkaml.Accounting.EntityCore.Migrations
{
    public partial class updateExpensesWithoutNotices : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Month",
                table: "ExpensesWithoutNotices");

            migrationBuilder.AddColumn<DateTime>(
                name: "MonthDate",
                table: "ExpensesWithoutNotices",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MonthDate",
                table: "ExpensesWithoutNotices");

            migrationBuilder.AddColumn<int>(
                name: "Month",
                table: "ExpensesWithoutNotices",
                nullable: false,
                defaultValue: 0);
        }
    }
}
