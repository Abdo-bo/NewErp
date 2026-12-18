using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Almotkaml.Accounting.EntityCore.Migrations
{
    public partial class EntryDetailWithAccountingManual : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_EntryDetails_AccountingManualId",
                table: "EntryDetails",
                column: "AccountingManualId");

            migrationBuilder.AddForeignKey(
                name: "FK_EntryDetails_AccountingManuals_AccountingManualId",
                table: "EntryDetails",
                column: "AccountingManualId",
                principalTable: "AccountingManuals",
                principalColumn: "AccountingManualId",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EntryDetails_AccountingManuals_AccountingManualId",
                table: "EntryDetails");

            migrationBuilder.DropIndex(
                name: "IX_EntryDetails_AccountingManualId",
                table: "EntryDetails");
        }
    }
}
