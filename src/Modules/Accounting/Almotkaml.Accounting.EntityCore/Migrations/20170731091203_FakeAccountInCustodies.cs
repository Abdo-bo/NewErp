using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Almotkaml.Accounting.EntityCore.Migrations
{
    public partial class FakeAccountInCustodies : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "FakeAccountId",
                table: "GovernmentCustodies",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_GovernmentCustodies_FakeAccountId",
                table: "GovernmentCustodies",
                column: "FakeAccountId");

            migrationBuilder.AddForeignKey(
                name: "FK_GovernmentCustodies_AccountingManuals_FakeAccountId",
                table: "GovernmentCustodies",
                column: "FakeAccountId",
                principalTable: "AccountingManuals",
                principalColumn: "AccountingManualId",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_GovernmentCustodies_AccountingManuals_FakeAccountId",
                table: "GovernmentCustodies");

            migrationBuilder.DropIndex(
                name: "IX_GovernmentCustodies_FakeAccountId",
                table: "GovernmentCustodies");

            migrationBuilder.DropColumn(
                name: "FakeAccountId",
                table: "GovernmentCustodies");
        }
    }
}
