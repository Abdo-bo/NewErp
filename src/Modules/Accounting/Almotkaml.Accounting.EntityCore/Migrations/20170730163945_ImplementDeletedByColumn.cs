using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Almotkaml.Accounting.EntityCore.Migrations
{
    public partial class ImplementDeletedByColumn : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "DateDeleted",
                table: "_DeletedReceiptCashDetails",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "DeletedBy",
                table: "_DeletedReceiptCashDetails",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "DateDeleted",
                table: "_DeletedReceiptCashes",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "DeletedBy",
                table: "_DeletedReceiptCashes",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "DateDeleted",
                table: "_DeletedReceiptBondDetails",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "DeletedBy",
                table: "_DeletedReceiptBondDetails",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "DateDeleted",
                table: "_DeletedReceiptBonds",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "DeletedBy",
                table: "_DeletedReceiptBonds",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "DateDeleted",
                table: "_DeletedGovernmentCustodyDetails",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "DeletedBy",
                table: "_DeletedGovernmentCustodyDetails",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "DateDeleted",
                table: "_DeletedGovernmentCustodies",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "DeletedBy",
                table: "_DeletedGovernmentCustodies",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "DateDeleted",
                table: "_DeletedGovernmentBills",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "DeletedBy",
                table: "_DeletedGovernmentBills",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "DateDeleted",
                table: "_DeletedEntryDetails",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "DeletedBy",
                table: "_DeletedEntryDetails",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "DateDeleted",
                table: "_DeletedEntries",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "DeletedBy",
                table: "_DeletedEntries",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "DateDeleted",
                table: "_DeletedCustodyDetails",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "DeletedBy",
                table: "_DeletedCustodyDetails",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "DateDeleted",
                table: "_DeletedCustodies",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "DeletedBy",
                table: "_DeletedCustodies",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "DateDeleted",
                table: "_DeletedBillCashDetails",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "DeletedBy",
                table: "_DeletedBillCashDetails",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "DateDeleted",
                table: "_DeletedBillCashes",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "DeletedBy",
                table: "_DeletedBillCashes",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "DateDeleted",
                table: "_DeletedBillBondDetails",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "DeletedBy",
                table: "_DeletedBillBondDetails",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "DateDeleted",
                table: "_DeletedBillBonds",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "DeletedBy",
                table: "_DeletedBillBonds",
                nullable: false,
                defaultValue: 0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DateDeleted",
                table: "_DeletedReceiptCashDetails");

            migrationBuilder.DropColumn(
                name: "DeletedBy",
                table: "_DeletedReceiptCashDetails");

            migrationBuilder.DropColumn(
                name: "DateDeleted",
                table: "_DeletedReceiptCashes");

            migrationBuilder.DropColumn(
                name: "DeletedBy",
                table: "_DeletedReceiptCashes");

            migrationBuilder.DropColumn(
                name: "DateDeleted",
                table: "_DeletedReceiptBondDetails");

            migrationBuilder.DropColumn(
                name: "DeletedBy",
                table: "_DeletedReceiptBondDetails");

            migrationBuilder.DropColumn(
                name: "DateDeleted",
                table: "_DeletedReceiptBonds");

            migrationBuilder.DropColumn(
                name: "DeletedBy",
                table: "_DeletedReceiptBonds");

            migrationBuilder.DropColumn(
                name: "DateDeleted",
                table: "_DeletedGovernmentCustodyDetails");

            migrationBuilder.DropColumn(
                name: "DeletedBy",
                table: "_DeletedGovernmentCustodyDetails");

            migrationBuilder.DropColumn(
                name: "DateDeleted",
                table: "_DeletedGovernmentCustodies");

            migrationBuilder.DropColumn(
                name: "DeletedBy",
                table: "_DeletedGovernmentCustodies");

            migrationBuilder.DropColumn(
                name: "DateDeleted",
                table: "_DeletedGovernmentBills");

            migrationBuilder.DropColumn(
                name: "DeletedBy",
                table: "_DeletedGovernmentBills");

            migrationBuilder.DropColumn(
                name: "DateDeleted",
                table: "_DeletedEntryDetails");

            migrationBuilder.DropColumn(
                name: "DeletedBy",
                table: "_DeletedEntryDetails");

            migrationBuilder.DropColumn(
                name: "DateDeleted",
                table: "_DeletedEntries");

            migrationBuilder.DropColumn(
                name: "DeletedBy",
                table: "_DeletedEntries");

            migrationBuilder.DropColumn(
                name: "DateDeleted",
                table: "_DeletedCustodyDetails");

            migrationBuilder.DropColumn(
                name: "DeletedBy",
                table: "_DeletedCustodyDetails");

            migrationBuilder.DropColumn(
                name: "DateDeleted",
                table: "_DeletedCustodies");

            migrationBuilder.DropColumn(
                name: "DeletedBy",
                table: "_DeletedCustodies");

            migrationBuilder.DropColumn(
                name: "DateDeleted",
                table: "_DeletedBillCashDetails");

            migrationBuilder.DropColumn(
                name: "DeletedBy",
                table: "_DeletedBillCashDetails");

            migrationBuilder.DropColumn(
                name: "DateDeleted",
                table: "_DeletedBillCashes");

            migrationBuilder.DropColumn(
                name: "DeletedBy",
                table: "_DeletedBillCashes");

            migrationBuilder.DropColumn(
                name: "DateDeleted",
                table: "_DeletedBillBondDetails");

            migrationBuilder.DropColumn(
                name: "DeletedBy",
                table: "_DeletedBillBondDetails");

            migrationBuilder.DropColumn(
                name: "DateDeleted",
                table: "_DeletedBillBonds");

            migrationBuilder.DropColumn(
                name: "DeletedBy",
                table: "_DeletedBillBonds");
        }
    }
}
