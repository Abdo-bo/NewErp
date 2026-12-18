using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Almotkaml.Accounting.EntityCore.Migrations
{
    public partial class NoReceiverInCustody : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Receiver",
                table: "_DeletedCustodies");

            migrationBuilder.DropColumn(
                name: "Receiver",
                table: "Custodies");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Receiver",
                table: "_DeletedCustodies",
                maxLength: 128,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Receiver",
                table: "Custodies",
                maxLength: 128,
                nullable: false,
                defaultValue: "");
        }
    }
}
