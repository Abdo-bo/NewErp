using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Almotkaml.Accounting.EntityCore.Migrations
{
    public partial class ShareConfigurations : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "_CreatedBy",
                table: "ReceiptCashDetails",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "_DateCreated",
                table: "ReceiptCashDetails",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "_DateModified",
                table: "ReceiptCashDetails",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "_ModifiedBy",
                table: "ReceiptCashDetails",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "_CreatedBy",
                table: "ReceiptCashes",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "_DateCreated",
                table: "ReceiptCashes",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "_DateModified",
                table: "ReceiptCashes",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "_ModifiedBy",
                table: "ReceiptCashes",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "_CreatedBy",
                table: "ReceiptBondDetails",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "_DateCreated",
                table: "ReceiptBondDetails",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "_DateModified",
                table: "ReceiptBondDetails",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "_ModifiedBy",
                table: "ReceiptBondDetails",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "_CreatedBy",
                table: "ReceiptBonds",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "_DateCreated",
                table: "ReceiptBonds",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "_DateModified",
                table: "ReceiptBonds",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "_ModifiedBy",
                table: "ReceiptBonds",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "_CreatedBy",
                table: "EntryDetails",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "_DateCreated",
                table: "EntryDetails",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "_DateModified",
                table: "EntryDetails",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "_ModifiedBy",
                table: "EntryDetails",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "_CreatedBy",
                table: "Entries",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "_DateCreated",
                table: "Entries",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "_DateModified",
                table: "Entries",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "_ModifiedBy",
                table: "Entries",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "_CreatedBy",
                table: "CostCenters",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "_DateCreated",
                table: "CostCenters",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "_DateModified",
                table: "CostCenters",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "_ModifiedBy",
                table: "CostCenters",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "_CreatedBy",
                table: "BillCashDetails",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "_DateCreated",
                table: "BillCashDetails",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "_DateModified",
                table: "BillCashDetails",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "_ModifiedBy",
                table: "BillCashDetails",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "_CreatedBy",
                table: "BillCashes",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "_DateCreated",
                table: "BillCashes",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "_DateModified",
                table: "BillCashes",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "_ModifiedBy",
                table: "BillCashes",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "_CreatedBy",
                table: "BillBondDetails",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "_DateCreated",
                table: "BillBondDetails",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "_DateModified",
                table: "BillBondDetails",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "_ModifiedBy",
                table: "BillBondDetails",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "_CreatedBy",
                table: "BillBonds",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "_DateCreated",
                table: "BillBonds",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "_DateModified",
                table: "BillBonds",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "_ModifiedBy",
                table: "BillBonds",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "_CreatedBy",
                table: "AccountingManuals",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "_DateCreated",
                table: "AccountingManuals",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "_DateModified",
                table: "AccountingManuals",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "_ModifiedBy",
                table: "AccountingManuals",
                nullable: false,
                defaultValue: 0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "_CreatedBy",
                table: "ReceiptCashDetails");

            migrationBuilder.DropColumn(
                name: "_DateCreated",
                table: "ReceiptCashDetails");

            migrationBuilder.DropColumn(
                name: "_DateModified",
                table: "ReceiptCashDetails");

            migrationBuilder.DropColumn(
                name: "_ModifiedBy",
                table: "ReceiptCashDetails");

            migrationBuilder.DropColumn(
                name: "_CreatedBy",
                table: "ReceiptCashes");

            migrationBuilder.DropColumn(
                name: "_DateCreated",
                table: "ReceiptCashes");

            migrationBuilder.DropColumn(
                name: "_DateModified",
                table: "ReceiptCashes");

            migrationBuilder.DropColumn(
                name: "_ModifiedBy",
                table: "ReceiptCashes");

            migrationBuilder.DropColumn(
                name: "_CreatedBy",
                table: "ReceiptBondDetails");

            migrationBuilder.DropColumn(
                name: "_DateCreated",
                table: "ReceiptBondDetails");

            migrationBuilder.DropColumn(
                name: "_DateModified",
                table: "ReceiptBondDetails");

            migrationBuilder.DropColumn(
                name: "_ModifiedBy",
                table: "ReceiptBondDetails");

            migrationBuilder.DropColumn(
                name: "_CreatedBy",
                table: "ReceiptBonds");

            migrationBuilder.DropColumn(
                name: "_DateCreated",
                table: "ReceiptBonds");

            migrationBuilder.DropColumn(
                name: "_DateModified",
                table: "ReceiptBonds");

            migrationBuilder.DropColumn(
                name: "_ModifiedBy",
                table: "ReceiptBonds");

            migrationBuilder.DropColumn(
                name: "_CreatedBy",
                table: "EntryDetails");

            migrationBuilder.DropColumn(
                name: "_DateCreated",
                table: "EntryDetails");

            migrationBuilder.DropColumn(
                name: "_DateModified",
                table: "EntryDetails");

            migrationBuilder.DropColumn(
                name: "_ModifiedBy",
                table: "EntryDetails");

            migrationBuilder.DropColumn(
                name: "_CreatedBy",
                table: "Entries");

            migrationBuilder.DropColumn(
                name: "_DateCreated",
                table: "Entries");

            migrationBuilder.DropColumn(
                name: "_DateModified",
                table: "Entries");

            migrationBuilder.DropColumn(
                name: "_ModifiedBy",
                table: "Entries");

            migrationBuilder.DropColumn(
                name: "_CreatedBy",
                table: "CostCenters");

            migrationBuilder.DropColumn(
                name: "_DateCreated",
                table: "CostCenters");

            migrationBuilder.DropColumn(
                name: "_DateModified",
                table: "CostCenters");

            migrationBuilder.DropColumn(
                name: "_ModifiedBy",
                table: "CostCenters");

            migrationBuilder.DropColumn(
                name: "_CreatedBy",
                table: "BillCashDetails");

            migrationBuilder.DropColumn(
                name: "_DateCreated",
                table: "BillCashDetails");

            migrationBuilder.DropColumn(
                name: "_DateModified",
                table: "BillCashDetails");

            migrationBuilder.DropColumn(
                name: "_ModifiedBy",
                table: "BillCashDetails");

            migrationBuilder.DropColumn(
                name: "_CreatedBy",
                table: "BillCashes");

            migrationBuilder.DropColumn(
                name: "_DateCreated",
                table: "BillCashes");

            migrationBuilder.DropColumn(
                name: "_DateModified",
                table: "BillCashes");

            migrationBuilder.DropColumn(
                name: "_ModifiedBy",
                table: "BillCashes");

            migrationBuilder.DropColumn(
                name: "_CreatedBy",
                table: "BillBondDetails");

            migrationBuilder.DropColumn(
                name: "_DateCreated",
                table: "BillBondDetails");

            migrationBuilder.DropColumn(
                name: "_DateModified",
                table: "BillBondDetails");

            migrationBuilder.DropColumn(
                name: "_ModifiedBy",
                table: "BillBondDetails");

            migrationBuilder.DropColumn(
                name: "_CreatedBy",
                table: "BillBonds");

            migrationBuilder.DropColumn(
                name: "_DateCreated",
                table: "BillBonds");

            migrationBuilder.DropColumn(
                name: "_DateModified",
                table: "BillBonds");

            migrationBuilder.DropColumn(
                name: "_ModifiedBy",
                table: "BillBonds");

            migrationBuilder.DropColumn(
                name: "_CreatedBy",
                table: "AccountingManuals");

            migrationBuilder.DropColumn(
                name: "_DateCreated",
                table: "AccountingManuals");

            migrationBuilder.DropColumn(
                name: "_DateModified",
                table: "AccountingManuals");

            migrationBuilder.DropColumn(
                name: "_ModifiedBy",
                table: "AccountingManuals");
        }
    }
}
