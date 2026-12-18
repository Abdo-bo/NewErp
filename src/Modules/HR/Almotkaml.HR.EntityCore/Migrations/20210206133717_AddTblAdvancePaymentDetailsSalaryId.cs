using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Almotkaml.HR.EntityCore.Migrations
{
    public partial class AddTblAdvancePaymentDetailsSalaryId : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "SalaryId",
                table: "AdvancePaymentDetails",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.CreateIndex(
                name: "IX_AdvancePaymentDetails_SalaryId",
                table: "AdvancePaymentDetails",
                column: "SalaryId");

            migrationBuilder.AddForeignKey(
                name: "FK_AdvancePaymentDetails_Salaries_SalaryId",
                table: "AdvancePaymentDetails",
                column: "SalaryId",
                principalTable: "Salaries",
                principalColumn: "SalaryId",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AdvancePaymentDetails_Salaries_SalaryId",
                table: "AdvancePaymentDetails");

            migrationBuilder.DropIndex(
                name: "IX_AdvancePaymentDetails_SalaryId",
                table: "AdvancePaymentDetails");

            migrationBuilder.DropColumn(
                name: "SalaryId",
                table: "AdvancePaymentDetails");
        }
    }
}
