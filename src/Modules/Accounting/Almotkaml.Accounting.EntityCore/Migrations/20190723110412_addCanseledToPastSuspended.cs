using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Almotkaml.Accounting.EntityCore.Migrations
{
    public partial class addCanseledToPastSuspended : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CanseledType",
                table: "BankReconciliations");

            migrationBuilder.AddColumn<int>(
                name: "CanseledType",
                table: "PastSuspendedBonds",
                nullable: false,
                defaultValue: 0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CanseledType",
                table: "PastSuspendedBonds");

            migrationBuilder.AddColumn<int>(
                name: "CanseledType",
                table: "BankReconciliations",
                nullable: false,
                defaultValue: 0);
        }
    }
}
