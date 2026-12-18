using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Almotkaml.Accounting.EntityCore.Migrations
{
    public partial class CanceledBondTempTblEdit : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CanceledBondesTemp_AccountingManuals_AccountingManualId",
                table: "CanceledBondesTemp");

            migrationBuilder.RenameColumn(
                name: "AccountingManualId",
                table: "CanceledBondesTemp",
                newName: "BankAccountId");

            migrationBuilder.RenameIndex(
                name: "IX_CanceledBondesTemp_AccountingManualId",
                table: "CanceledBondesTemp",
                newName: "IX_CanceledBondesTemp_BankAccountId");

            migrationBuilder.AddColumn<long>(
                name: "EntryId",
                table: "CanceledBondesTemp",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsClosed",
                table: "CanceledBondesTemp",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "ReceiverAccountId",
                table: "CanceledBondesTemp",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Statement",
                table: "CanceledBondesTemp",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_CanceledBondesTemp_EntryId",
                table: "CanceledBondesTemp",
                column: "EntryId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CanceledBondesTemp_ReceiverAccountId",
                table: "CanceledBondesTemp",
                column: "ReceiverAccountId");

            migrationBuilder.AddForeignKey(
                name: "FK_CanceledBondesTemp_AccountingManuals_BankAccountId",
                table: "CanceledBondesTemp",
                column: "BankAccountId",
                principalTable: "AccountingManuals",
                principalColumn: "AccountingManualId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_CanceledBondesTemp_Entries_EntryId",
                table: "CanceledBondesTemp",
                column: "EntryId",
                principalTable: "Entries",
                principalColumn: "EntryId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_CanceledBondesTemp_AccountingManuals_ReceiverAccountId",
                table: "CanceledBondesTemp",
                column: "ReceiverAccountId",
                principalTable: "AccountingManuals",
                principalColumn: "AccountingManualId",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CanceledBondesTemp_AccountingManuals_BankAccountId",
                table: "CanceledBondesTemp");

            migrationBuilder.DropForeignKey(
                name: "FK_CanceledBondesTemp_Entries_EntryId",
                table: "CanceledBondesTemp");

            migrationBuilder.DropForeignKey(
                name: "FK_CanceledBondesTemp_AccountingManuals_ReceiverAccountId",
                table: "CanceledBondesTemp");

            migrationBuilder.DropIndex(
                name: "IX_CanceledBondesTemp_EntryId",
                table: "CanceledBondesTemp");

            migrationBuilder.DropIndex(
                name: "IX_CanceledBondesTemp_ReceiverAccountId",
                table: "CanceledBondesTemp");

            migrationBuilder.DropColumn(
                name: "EntryId",
                table: "CanceledBondesTemp");

            migrationBuilder.DropColumn(
                name: "IsClosed",
                table: "CanceledBondesTemp");

            migrationBuilder.DropColumn(
                name: "ReceiverAccountId",
                table: "CanceledBondesTemp");

            migrationBuilder.DropColumn(
                name: "Statement",
                table: "CanceledBondesTemp");

            migrationBuilder.RenameColumn(
                name: "BankAccountId",
                table: "CanceledBondesTemp",
                newName: "AccountingManualId");

            migrationBuilder.RenameIndex(
                name: "IX_CanceledBondesTemp_BankAccountId",
                table: "CanceledBondesTemp",
                newName: "IX_CanceledBondesTemp_AccountingManualId");

            migrationBuilder.AddForeignKey(
                name: "FK_CanceledBondesTemp_AccountingManuals_AccountingManualId",
                table: "CanceledBondesTemp",
                column: "AccountingManualId",
                principalTable: "AccountingManuals",
                principalColumn: "AccountingManualId",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
