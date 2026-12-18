using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Almotkaml.Accounting.EntityCore.Migrations
{
    public partial class updateCanselBoundValueAndRecerver : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Receiver",
                table: "CanceledBondes",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "Value",
                table: "CanceledBondes",
                nullable: false,
                defaultValue: 0m);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Receiver",
                table: "CanceledBondes");

            migrationBuilder.DropColumn(
                name: "Value",
                table: "CanceledBondes");
        }
    }
}
