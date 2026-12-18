using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Almotkaml.Accounting.EntityCore.Migrations
{
    public partial class ActivitiesFuxUp : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Activities_AccountingManuals_AccountingManualId",
                table: "Activities");

            migrationBuilder.DropForeignKey(
                name: "FK_Activities_BillBonds_BillBondId",
                table: "Activities");

            migrationBuilder.DropForeignKey(
                name: "FK_Activities_BillCashes_BillCashId",
                table: "Activities");

            migrationBuilder.DropForeignKey(
                name: "FK_Activities_CostCenters_CostCenterId",
                table: "Activities");

            migrationBuilder.DropForeignKey(
                name: "FK_Activities_Custodies_CustodyId",
                table: "Activities");

            migrationBuilder.DropForeignKey(
                name: "FK_Activities_Entries_EntryId",
                table: "Activities");

            migrationBuilder.DropForeignKey(
                name: "FK_Activities_ReceiptBonds_ReceiptBondId",
                table: "Activities");

            migrationBuilder.DropForeignKey(
                name: "FK_Activities_ReceiptCashes_ReceiptCashId",
                table: "Activities");

            migrationBuilder.DropForeignKey(
                name: "FK_Activities_UserGroups_UserGroupId",
                table: "Activities");

            migrationBuilder.DropIndex(
                name: "IX_Activities_AccountingManualId",
                table: "Activities");

            migrationBuilder.DropIndex(
                name: "IX_Activities_BillBondId",
                table: "Activities");

            migrationBuilder.DropIndex(
                name: "IX_Activities_BillCashId",
                table: "Activities");

            migrationBuilder.DropIndex(
                name: "IX_Activities_CostCenterId",
                table: "Activities");

            migrationBuilder.DropIndex(
                name: "IX_Activities_CustodyId",
                table: "Activities");

            migrationBuilder.DropIndex(
                name: "IX_Activities_EntryId",
                table: "Activities");

            migrationBuilder.DropIndex(
                name: "IX_Activities_ReceiptBondId",
                table: "Activities");

            migrationBuilder.DropIndex(
                name: "IX_Activities_ReceiptCashId",
                table: "Activities");

            migrationBuilder.DropIndex(
                name: "IX_Activities_UserGroupId",
                table: "Activities");

            migrationBuilder.DropColumn(
                name: "_CreatedBy",
                table: "Notifications");

            migrationBuilder.DropColumn(
                name: "_DateCreated",
                table: "Notifications");

            migrationBuilder.DropColumn(
                name: "_DateModified",
                table: "Notifications");

            migrationBuilder.DropColumn(
                name: "_ModifiedBy",
                table: "Notifications");

            migrationBuilder.DropColumn(
                name: "AccountingManualId",
                table: "Activities");

            migrationBuilder.DropColumn(
                name: "BillBondId",
                table: "Activities");

            migrationBuilder.DropColumn(
                name: "BillCashId",
                table: "Activities");

            migrationBuilder.DropColumn(
                name: "CostCenterId",
                table: "Activities");

            migrationBuilder.DropColumn(
                name: "CustodyId",
                table: "Activities");

            migrationBuilder.DropColumn(
                name: "EntryId",
                table: "Activities");

            migrationBuilder.DropColumn(
                name: "ReceiptBondId",
                table: "Activities");

            migrationBuilder.DropColumn(
                name: "ReceiptCashId",
                table: "Activities");

            migrationBuilder.DropColumn(
                name: "UserGroupId",
                table: "Activities");

            migrationBuilder.DropColumn(
                name: "_CreatedBy",
                table: "Activities");

            migrationBuilder.DropColumn(
                name: "_DateCreated",
                table: "Activities");

            migrationBuilder.DropColumn(
                name: "_DateModified",
                table: "Activities");

            migrationBuilder.DropColumn(
                name: "_ModifiedBy",
                table: "Activities");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "_CreatedBy",
                table: "Notifications",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "_DateCreated",
                table: "Notifications",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "_DateModified",
                table: "Notifications",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "_ModifiedBy",
                table: "Notifications",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "AccountingManualId",
                table: "Activities",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "BillBondId",
                table: "Activities",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "BillCashId",
                table: "Activities",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CostCenterId",
                table: "Activities",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "CustodyId",
                table: "Activities",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "EntryId",
                table: "Activities",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "ReceiptBondId",
                table: "Activities",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "ReceiptCashId",
                table: "Activities",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "UserGroupId",
                table: "Activities",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "_CreatedBy",
                table: "Activities",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "_DateCreated",
                table: "Activities",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "_DateModified",
                table: "Activities",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "_ModifiedBy",
                table: "Activities",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Activities_AccountingManualId",
                table: "Activities",
                column: "AccountingManualId");

            migrationBuilder.CreateIndex(
                name: "IX_Activities_BillBondId",
                table: "Activities",
                column: "BillBondId");

            migrationBuilder.CreateIndex(
                name: "IX_Activities_BillCashId",
                table: "Activities",
                column: "BillCashId");

            migrationBuilder.CreateIndex(
                name: "IX_Activities_CostCenterId",
                table: "Activities",
                column: "CostCenterId");

            migrationBuilder.CreateIndex(
                name: "IX_Activities_CustodyId",
                table: "Activities",
                column: "CustodyId");

            migrationBuilder.CreateIndex(
                name: "IX_Activities_EntryId",
                table: "Activities",
                column: "EntryId");

            migrationBuilder.CreateIndex(
                name: "IX_Activities_ReceiptBondId",
                table: "Activities",
                column: "ReceiptBondId");

            migrationBuilder.CreateIndex(
                name: "IX_Activities_ReceiptCashId",
                table: "Activities",
                column: "ReceiptCashId");

            migrationBuilder.CreateIndex(
                name: "IX_Activities_UserGroupId",
                table: "Activities",
                column: "UserGroupId");

            migrationBuilder.AddForeignKey(
                name: "FK_Activities_AccountingManuals_AccountingManualId",
                table: "Activities",
                column: "AccountingManualId",
                principalTable: "AccountingManuals",
                principalColumn: "AccountingManualId",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_Activities_BillBonds_BillBondId",
                table: "Activities",
                column: "BillBondId",
                principalTable: "BillBonds",
                principalColumn: "BillBondId",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_Activities_BillCashes_BillCashId",
                table: "Activities",
                column: "BillCashId",
                principalTable: "BillCashes",
                principalColumn: "BillCashId",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_Activities_CostCenters_CostCenterId",
                table: "Activities",
                column: "CostCenterId",
                principalTable: "CostCenters",
                principalColumn: "CostCenterId",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_Activities_Custodies_CustodyId",
                table: "Activities",
                column: "CustodyId",
                principalTable: "Custodies",
                principalColumn: "CustodyId",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_Activities_Entries_EntryId",
                table: "Activities",
                column: "EntryId",
                principalTable: "Entries",
                principalColumn: "EntryId",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_Activities_ReceiptBonds_ReceiptBondId",
                table: "Activities",
                column: "ReceiptBondId",
                principalTable: "ReceiptBonds",
                principalColumn: "ReceiptBondId",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_Activities_ReceiptCashes_ReceiptCashId",
                table: "Activities",
                column: "ReceiptCashId",
                principalTable: "ReceiptCashes",
                principalColumn: "ReceiptCashId",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_Activities_UserGroups_UserGroupId",
                table: "Activities",
                column: "UserGroupId",
                principalTable: "UserGroups",
                principalColumn: "UserGroupId",
                onDelete: ReferentialAction.SetNull);
        }
    }
}
