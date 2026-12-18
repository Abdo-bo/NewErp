using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Almotkaml.Accounting.EntityCore.Migrations
{
    public partial class Edit_Bill_DetailsTBL : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_GovernmentBillDetail_AccountingManuals_DebtAccountId",
                table: "GovernmentBillDetail");

            migrationBuilder.AlterColumn<decimal>(
                name: "Value",
                table: "GovernmentBillDetail",
                type: "decimal(18,3)",
                nullable: false,
                oldClrType: typeof(decimal));

            migrationBuilder.AddColumn<int>(
                name: "_CreatedBy",
                table: "GovernmentBillDetail",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "_DateCreated",
                table: "GovernmentBillDetail",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "_DateModified",
                table: "GovernmentBillDetail",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "_ModifiedBy",
                table: "GovernmentBillDetail",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddForeignKey(
                name: "FK_GovernmentBillDetail_AccountingManuals_DebtAccountId",
                table: "GovernmentBillDetail",
                column: "DebtAccountId",
                principalTable: "AccountingManuals",
                principalColumn: "AccountingManualId",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_GovernmentBillDetail_AccountingManuals_DebtAccountId",
                table: "GovernmentBillDetail");

            migrationBuilder.DropColumn(
                name: "_CreatedBy",
                table: "GovernmentBillDetail");

            migrationBuilder.DropColumn(
                name: "_DateCreated",
                table: "GovernmentBillDetail");

            migrationBuilder.DropColumn(
                name: "_DateModified",
                table: "GovernmentBillDetail");

            migrationBuilder.DropColumn(
                name: "_ModifiedBy",
                table: "GovernmentBillDetail");

            migrationBuilder.AlterColumn<decimal>(
                name: "Value",
                table: "GovernmentBillDetail",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,3)");

            migrationBuilder.AddForeignKey(
                name: "FK_GovernmentBillDetail_AccountingManuals_DebtAccountId",
                table: "GovernmentBillDetail",
                column: "DebtAccountId",
                principalTable: "AccountingManuals",
                principalColumn: "AccountingManualId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
