using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Almotkaml.Accounting.EntityCore.Migrations
{
    public partial class BondNumbersInDetails : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "BondNumber",
                table: "ReceiptCashDetails",
                maxLength: 128,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BondNumber",
                table: "ReceiptBondDetails",
                maxLength: 128,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BondNumber",
                table: "GovernmentCustodyDetails",
                maxLength: 128,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DebtBondNumber",
                table: "GovernmentBills",
                maxLength: 128,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BondNumber",
                table: "BillCashDetails",
                maxLength: 128,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BondNumber",
                table: "BillBondDetails",
                maxLength: 128,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsCanceled",
                table: "BankReconciliationDetails",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BondNumber",
                table: "ReceiptCashDetails");

            migrationBuilder.DropColumn(
                name: "BondNumber",
                table: "ReceiptBondDetails");

            migrationBuilder.DropColumn(
                name: "BondNumber",
                table: "GovernmentCustodyDetails");

            migrationBuilder.DropColumn(
                name: "DebtBondNumber",
                table: "GovernmentBills");

            migrationBuilder.DropColumn(
                name: "BondNumber",
                table: "BillCashDetails");

            migrationBuilder.DropColumn(
                name: "BondNumber",
                table: "BillBondDetails");

            migrationBuilder.DropColumn(
                name: "IsCanceled",
                table: "BankReconciliationDetails");
        }
    }
}
