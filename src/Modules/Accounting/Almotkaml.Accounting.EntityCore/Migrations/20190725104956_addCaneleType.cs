using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Almotkaml.Accounting.EntityCore.Migrations
{
    public partial class addCaneleType : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CanseledType",
                table: "ReceiptCashDetails",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "CanseledType",
                table: "ReceiptBonds",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "CanseledType",
                table: "BillBonds",
                nullable: false,
                defaultValue: 0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CanseledType",
                table: "ReceiptCashDetails");

            migrationBuilder.DropColumn(
                name: "CanseledType",
                table: "ReceiptBonds");

            migrationBuilder.DropColumn(
                name: "CanseledType",
                table: "BillBonds");
        }
    }
}
