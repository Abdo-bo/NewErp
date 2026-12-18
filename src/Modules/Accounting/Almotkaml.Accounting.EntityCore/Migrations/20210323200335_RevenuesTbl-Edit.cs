using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Almotkaml.Accounting.EntityCore.Migrations
{
    public partial class RevenuesTblEdit : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CostCenterId",
                table: "Revenues",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CreditAccountId",
                table: "Revenues",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "EntryId",
                table: "Revenues",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsClosed",
                table: "Revenues",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "RecordNumber",
                table: "Revenues",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Revenues_CostCenterId",
                table: "Revenues",
                column: "CostCenterId");

            migrationBuilder.CreateIndex(
                name: "IX_Revenues_CreditAccountId",
                table: "Revenues",
                column: "CreditAccountId");

            migrationBuilder.CreateIndex(
                name: "IX_Revenues_EntryId",
                table: "Revenues",
                column: "EntryId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Revenues_CostCenters_CostCenterId",
                table: "Revenues",
                column: "CostCenterId",
                principalTable: "CostCenters",
                principalColumn: "CostCenterId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Revenues_AccountingManuals_CreditAccountId",
                table: "Revenues",
                column: "CreditAccountId",
                principalTable: "AccountingManuals",
                principalColumn: "AccountingManualId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Revenues_Entries_EntryId",
                table: "Revenues",
                column: "EntryId",
                principalTable: "Entries",
                principalColumn: "EntryId",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Revenues_CostCenters_CostCenterId",
                table: "Revenues");

            migrationBuilder.DropForeignKey(
                name: "FK_Revenues_AccountingManuals_CreditAccountId",
                table: "Revenues");

            migrationBuilder.DropForeignKey(
                name: "FK_Revenues_Entries_EntryId",
                table: "Revenues");

            migrationBuilder.DropIndex(
                name: "IX_Revenues_CostCenterId",
                table: "Revenues");

            migrationBuilder.DropIndex(
                name: "IX_Revenues_CreditAccountId",
                table: "Revenues");

            migrationBuilder.DropIndex(
                name: "IX_Revenues_EntryId",
                table: "Revenues");

            migrationBuilder.DropColumn(
                name: "CostCenterId",
                table: "Revenues");

            migrationBuilder.DropColumn(
                name: "CreditAccountId",
                table: "Revenues");

            migrationBuilder.DropColumn(
                name: "EntryId",
                table: "Revenues");

            migrationBuilder.DropColumn(
                name: "IsClosed",
                table: "Revenues");

            migrationBuilder.DropColumn(
                name: "RecordNumber",
                table: "Revenues");
        }
    }
}
