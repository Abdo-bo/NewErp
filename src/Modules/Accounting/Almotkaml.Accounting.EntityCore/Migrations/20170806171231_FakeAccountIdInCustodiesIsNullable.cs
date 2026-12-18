using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Almotkaml.Accounting.EntityCore.Migrations
{
    public partial class FakeAccountIdInCustodiesIsNullable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "FakeAccountId",
                table: "GovernmentCustodies",
                nullable: true,
                oldClrType: typeof(int));
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "FakeAccountId",
                table: "GovernmentCustodies",
                nullable: false,
                oldClrType: typeof(int),
                oldNullable: true);
        }
    }
}
