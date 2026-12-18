using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Almotkaml.Accounting.EntityCore.Migrations
{
    public partial class FixUpGovernmentBills : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_GovernmentBills_AccountingManuals_ExtraCreditAccountId",
                table: "GovernmentBills");

            migrationBuilder.RenameColumn(
                name: "ExtraCreditAccountId",
                table: "_DeletedGovernmentBills",
                newName: "ExtraDebtAccountId");

            migrationBuilder.RenameColumn(
                name: "ExtraCreditAccountId",
                table: "GovernmentBills",
                newName: "ExtraDebtAccountId");

            migrationBuilder.RenameIndex(
                name: "IX_GovernmentBills_ExtraCreditAccountId",
                table: "GovernmentBills",
                newName: "IX_GovernmentBills_ExtraDebtAccountId");

            migrationBuilder.AddForeignKey(
                name: "FK_GovernmentBills_AccountingManuals_ExtraDebtAccountId",
                table: "GovernmentBills",
                column: "ExtraDebtAccountId",
                principalTable: "AccountingManuals",
                principalColumn: "AccountingManualId",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_GovernmentBills_AccountingManuals_ExtraDebtAccountId",
                table: "GovernmentBills");

            migrationBuilder.RenameColumn(
                name: "ExtraDebtAccountId",
                table: "_DeletedGovernmentBills",
                newName: "ExtraCreditAccountId");

            migrationBuilder.RenameColumn(
                name: "ExtraDebtAccountId",
                table: "GovernmentBills",
                newName: "ExtraCreditAccountId");

            migrationBuilder.RenameIndex(
                name: "IX_GovernmentBills_ExtraDebtAccountId",
                table: "GovernmentBills",
                newName: "IX_GovernmentBills_ExtraCreditAccountId");

            migrationBuilder.AddForeignKey(
                name: "FK_GovernmentBills_AccountingManuals_ExtraCreditAccountId",
                table: "GovernmentBills",
                column: "ExtraCreditAccountId",
                principalTable: "AccountingManuals",
                principalColumn: "AccountingManualId",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
