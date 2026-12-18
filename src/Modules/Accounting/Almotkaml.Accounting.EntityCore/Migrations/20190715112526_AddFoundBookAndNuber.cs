using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Almotkaml.Accounting.EntityCore.Migrations
{
    public partial class AddFoundBookAndNuber : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "BillNumberAsString",
                table: "GovernmentBills",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FundBookAsString",
                table: "GovernmentBills",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BillNumberAsString",
                table: "BillBonds",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BillNumberAsString",
                table: "GovernmentBills");

            migrationBuilder.DropColumn(
                name: "FundBookAsString",
                table: "GovernmentBills");

            migrationBuilder.DropColumn(
                name: "BillNumberAsString",
                table: "BillBonds");
        }
    }
}
