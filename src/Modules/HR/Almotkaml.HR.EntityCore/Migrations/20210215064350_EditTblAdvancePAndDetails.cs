using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Almotkaml.HR.EntityCore.Migrations
{
    public partial class EditTblAdvancePAndDetails : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "PaymentType",
                table: "AdvancePaymentDetails",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "PaymentValue",
                table: "AdvancePaymentDetails",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<bool>(
                name: "Repayment",
                table: "AdvancePaymentDetails",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "WithADiscount",
                table: "AdvancePaymentDetails",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Repayment",
                table: "AdvancePayments",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PaymentType",
                table: "AdvancePaymentDetails");

            migrationBuilder.DropColumn(
                name: "PaymentValue",
                table: "AdvancePaymentDetails");

            migrationBuilder.DropColumn(
                name: "Repayment",
                table: "AdvancePaymentDetails");

            migrationBuilder.DropColumn(
                name: "WithADiscount",
                table: "AdvancePaymentDetails");

            migrationBuilder.DropColumn(
                name: "Repayment",
                table: "AdvancePayments");
        }
    }
}
