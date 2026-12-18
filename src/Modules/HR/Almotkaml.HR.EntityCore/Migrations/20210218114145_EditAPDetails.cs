using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Almotkaml.HR.EntityCore.Migrations
{
    public partial class EditAPDetails : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "BankBranchId",
                table: "AdvancePaymentDetails",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "BondNumber",
                table: "AdvancePaymentDetails",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CheckNumber",
                table: "AdvancePaymentDetails",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "PaymentDate",
                table: "AdvancePaymentDetails",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BankBranchId",
                table: "AdvancePaymentDetails");

            migrationBuilder.DropColumn(
                name: "BondNumber",
                table: "AdvancePaymentDetails");

            migrationBuilder.DropColumn(
                name: "CheckNumber",
                table: "AdvancePaymentDetails");

            migrationBuilder.DropColumn(
                name: "PaymentDate",
                table: "AdvancePaymentDetails");
        }
    }
}
