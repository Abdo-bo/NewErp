using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Almotkaml.Accounting.EntityCore.Migrations
{
    public partial class UpateCaneledTypeToall : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CanseledType",
                table: "ReceiptBondDetails",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "CanseledType",
                table: "GovernmentCustodyDetails",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "CanseledType",
                table: "GovernmentCustodies",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "CanseledType",
                table: "GovernmentBills",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "CanseledType",
                table: "BillCashDetails",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "CanseledType",
                table: "BillBondDetails",
                nullable: false,
                defaultValue: 0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CanseledType",
                table: "ReceiptBondDetails");

            migrationBuilder.DropColumn(
                name: "CanseledType",
                table: "GovernmentCustodyDetails");

            migrationBuilder.DropColumn(
                name: "CanseledType",
                table: "GovernmentCustodies");

            migrationBuilder.DropColumn(
                name: "CanseledType",
                table: "GovernmentBills");

            migrationBuilder.DropColumn(
                name: "CanseledType",
                table: "BillCashDetails");

            migrationBuilder.DropColumn(
                name: "CanseledType",
                table: "BillBondDetails");
        }
    }
}
