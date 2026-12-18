using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Metadata;

namespace Almotkaml.HR.EntityCore.Migrations
{
    public partial class TblGovernmentBillSalaryUpdate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
               name: "BillTitle",
               table: "GovernmentBillSalaries",
               nullable: true);
            migrationBuilder.AddColumn<DateTime>(
              name: "MonthDate",
              table: "GovernmentBillSalaries",
              nullable: false,
              defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                 name: "BillTitle",
                 table: "GovernmentBillSalaries");
            migrationBuilder.DropColumn(
               name: "MonthDate",
               table: "GovernmentBillSalaries");
        }
    }
}
