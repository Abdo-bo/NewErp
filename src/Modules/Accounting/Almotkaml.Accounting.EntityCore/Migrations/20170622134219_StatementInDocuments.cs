using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Almotkaml.Accounting.EntityCore.Migrations
{
    public partial class StatementInDocuments : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Description",
                table: "Entries",
                newName: "Statement");

            migrationBuilder.AddColumn<string>(
                name: "Statement",
                table: "ReceiptCashes",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Statement",
                table: "ReceiptBonds",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Statement",
                table: "Custodies",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Statement",
                table: "BillCashes",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Statement",
                table: "BillBonds",
                maxLength: 1000,
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Statement",
                table: "ReceiptCashes");

            migrationBuilder.DropColumn(
                name: "Statement",
                table: "ReceiptBonds");

            migrationBuilder.DropColumn(
                name: "Statement",
                table: "Custodies");

            migrationBuilder.DropColumn(
                name: "Statement",
                table: "BillCashes");

            migrationBuilder.DropColumn(
                name: "Statement",
                table: "BillBonds");

            migrationBuilder.RenameColumn(
                name: "Statement",
                table: "Entries",
                newName: "Description");
        }
    }
}
