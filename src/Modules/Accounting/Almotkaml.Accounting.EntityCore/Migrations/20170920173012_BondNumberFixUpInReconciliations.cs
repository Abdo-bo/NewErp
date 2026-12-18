using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Almotkaml.Accounting.EntityCore.Migrations
{
    public partial class BondNumberFixUpInReconciliations : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<long>(
                name: "BondNumber",
                table: "BankReconciliationDetails",
                nullable: true,
                oldClrType: typeof(string),
                oldMaxLength: 128,
                oldNullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "BondNumber",
                table: "BankReconciliationDetails",
                maxLength: 128,
                nullable: true,
                oldClrType: typeof(long),
                oldNullable: true);
        }
    }
}
