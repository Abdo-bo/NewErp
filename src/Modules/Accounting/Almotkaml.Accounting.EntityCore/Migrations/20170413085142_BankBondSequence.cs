using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Almotkaml.Accounting.EntityCore.Migrations
{
    public partial class BankBondSequence : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "BondBeginSequence",
                table: "AccountingManuals",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<long>(
                name: "BondEndSequence",
                table: "AccountingManuals",
                nullable: false,
                defaultValue: 0L);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BondBeginSequence",
                table: "AccountingManuals");

            migrationBuilder.DropColumn(
                name: "BondEndSequence",
                table: "AccountingManuals");
        }
    }
}
