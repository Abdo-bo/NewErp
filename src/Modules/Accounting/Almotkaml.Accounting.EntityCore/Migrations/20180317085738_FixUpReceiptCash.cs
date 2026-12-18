using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Almotkaml.Accounting.EntityCore.Migrations
{
    public partial class FixUpReceiptCash : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Deduction",
                table: "BillBondDetails");

            migrationBuilder.AddColumn<string>(
                name: "AccountNumberListStaco",
                table: "ReceiptCashDetails",
                maxLength: 128,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AccountNumberStaco",
                table: "ReceiptCashDetails",
                maxLength: 128,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BankNameStaco",
                table: "ReceiptCashDetails",
                maxLength: 128,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BankSupplyNumberStaco",
                table: "ReceiptCashDetails",
                maxLength: 128,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BondNumberStaco",
                table: "ReceiptCashDetails",
                maxLength: 128,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OtherStaco",
                table: "ReceiptCashDetails",
                maxLength: 128,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ThatAboutStaco",
                table: "ReceiptCashDetails",
                maxLength: 128,
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AccountNumberListStaco",
                table: "ReceiptCashDetails");

            migrationBuilder.DropColumn(
                name: "AccountNumberStaco",
                table: "ReceiptCashDetails");

            migrationBuilder.DropColumn(
                name: "BankNameStaco",
                table: "ReceiptCashDetails");

            migrationBuilder.DropColumn(
                name: "BankSupplyNumberStaco",
                table: "ReceiptCashDetails");

            migrationBuilder.DropColumn(
                name: "BondNumberStaco",
                table: "ReceiptCashDetails");

            migrationBuilder.DropColumn(
                name: "OtherStaco",
                table: "ReceiptCashDetails");

            migrationBuilder.DropColumn(
                name: "ThatAboutStaco",
                table: "ReceiptCashDetails");

            migrationBuilder.AddColumn<decimal>(
                name: "Deduction",
                table: "BillBondDetails",
                nullable: false,
                defaultValue: 0m);
        }
    }
}
