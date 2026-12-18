using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Almotkaml.Accounting.EntityCore.Migrations
{
    public partial class GovermmentBilApproval : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "AdminApproval",
                table: "GovernmentBills",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "ReferencesApproval",
                table: "GovernmentBills",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "TreasuryApproval",
                table: "GovernmentBills",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AdminApproval",
                table: "GovernmentBills");

            migrationBuilder.DropColumn(
                name: "ReferencesApproval",
                table: "GovernmentBills");

            migrationBuilder.DropColumn(
                name: "TreasuryApproval",
                table: "GovernmentBills");
        }
    }
}
