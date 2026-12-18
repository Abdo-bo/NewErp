using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Almotkaml.Accounting.EntityCore.Migrations
{
    public partial class addReasonForCancel : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CanseledType",
                table: "ReceiptCashDetails");

            migrationBuilder.DropColumn(
                name: "CanseledType",
                table: "ReceiptBondDetails");

            migrationBuilder.DropColumn(
                name: "CanseledType",
                table: "ReceiptBonds");

            migrationBuilder.DropColumn(
                name: "CanseledType",
                table: "PastSuspendedBonds");

            migrationBuilder.DropColumn(
                name: "CanseledType",
                table: "GovernmentCustodies");

            migrationBuilder.DropColumn(
                name: "CanseledType",
                table: "GovernmentBills");

            migrationBuilder.AddColumn<string>(
                name: "ReasonForCancel",
                table: "CanceledBondes",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ReasonForCancel",
                table: "CanceledBondes");

            migrationBuilder.AddColumn<int>(
                name: "CanseledType",
                table: "ReceiptCashDetails",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "CanseledType",
                table: "ReceiptBondDetails",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "CanseledType",
                table: "ReceiptBonds",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "CanseledType",
                table: "PastSuspendedBonds",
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
        }
    }
}
