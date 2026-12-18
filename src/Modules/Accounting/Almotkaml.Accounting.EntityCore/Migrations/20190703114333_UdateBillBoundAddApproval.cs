using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Almotkaml.Accounting.EntityCore.Migrations
{
    public partial class UdateBillBoundAddApproval : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "AdminApproval",
                table: "BillBonds",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "ReferencesApproval",
                table: "BillBonds",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "TreasuryApproval",
                table: "BillBonds",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AdminApproval",
                table: "BillBonds");

            migrationBuilder.DropColumn(
                name: "ReferencesApproval",
                table: "BillBonds");

            migrationBuilder.DropColumn(
                name: "TreasuryApproval",
                table: "BillBonds");
        }
    }
}
