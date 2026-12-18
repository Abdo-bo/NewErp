using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Almotkaml.Accounting.EntityCore.Migrations
{
    public partial class add_CancelDate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CanceledBondesTemp_AccountingManuals_AccountingManualId",
                table: "CanceledBondesTemp");

            migrationBuilder.RenameColumn(
                name: "DateCreated",
                table: "CanceledBondesTemp",
                newName: "_DateModified");

            migrationBuilder.AlterColumn<string>(
                name: "BondNumber",
                table: "CanceledBondesTemp",
                maxLength: 128,
                nullable: false,
                oldClrType: typeof(string),
                oldNullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CancelDate",
                table: "CanceledBondesTemp",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "_CreatedBy",
                table: "CanceledBondesTemp",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "_DateCreated",
                table: "CanceledBondesTemp",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "_ModifiedBy",
                table: "CanceledBondesTemp",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddForeignKey(
                name: "FK_CanceledBondesTemp_AccountingManuals_AccountingManualId",
                table: "CanceledBondesTemp",
                column: "AccountingManualId",
                principalTable: "AccountingManuals",
                principalColumn: "AccountingManualId",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CanceledBondesTemp_AccountingManuals_AccountingManualId",
                table: "CanceledBondesTemp");

            migrationBuilder.DropColumn(
                name: "CancelDate",
                table: "CanceledBondesTemp");

            migrationBuilder.DropColumn(
                name: "_CreatedBy",
                table: "CanceledBondesTemp");

            migrationBuilder.DropColumn(
                name: "_DateCreated",
                table: "CanceledBondesTemp");

            migrationBuilder.DropColumn(
                name: "_ModifiedBy",
                table: "CanceledBondesTemp");

            migrationBuilder.RenameColumn(
                name: "_DateModified",
                table: "CanceledBondesTemp",
                newName: "DateCreated");

            migrationBuilder.AlterColumn<string>(
                name: "BondNumber",
                table: "CanceledBondesTemp",
                nullable: true,
                oldClrType: typeof(string),
                oldMaxLength: 128);

            migrationBuilder.AddForeignKey(
                name: "FK_CanceledBondesTemp_AccountingManuals_AccountingManualId",
                table: "CanceledBondesTemp",
                column: "AccountingManualId",
                principalTable: "AccountingManuals",
                principalColumn: "AccountingManualId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
