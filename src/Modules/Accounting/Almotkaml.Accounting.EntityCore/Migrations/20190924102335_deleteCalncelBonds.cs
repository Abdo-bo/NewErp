using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Almotkaml.Accounting.EntityCore.Migrations
{
    public partial class deleteCalncelBonds : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CanseledType",
                table: "BillBondDetails");

            migrationBuilder.DropColumn(
                name: "CanseledType",
                table: "BillBonds");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CanseledType",
                table: "BillBondDetails",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "CanseledType",
                table: "BillBonds",
                nullable: false,
                defaultValue: 0);
        }
    }
}
