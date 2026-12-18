using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Almotkaml.Accounting.EntityCore.Migrations
{
    public partial class addStampTaxAccount : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "StampTaxAccountId",
                table: "GovernmentBills",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_GovernmentBills_StampTaxAccountId",
                table: "GovernmentBills",
                column: "StampTaxAccountId");

            migrationBuilder.AddForeignKey(
                name: "FK_GovernmentBills_AccountingManuals_StampTaxAccountId",
                table: "GovernmentBills",
                column: "StampTaxAccountId",
                principalTable: "AccountingManuals",
                principalColumn: "AccountingManualId",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_GovernmentBills_AccountingManuals_StampTaxAccountId",
                table: "GovernmentBills");

            migrationBuilder.DropIndex(
                name: "IX_GovernmentBills_StampTaxAccountId",
                table: "GovernmentBills");

            migrationBuilder.DropColumn(
                name: "StampTaxAccountId",
                table: "GovernmentBills");
        }
    }
}
