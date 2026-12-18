using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Almotkaml.Accounting.EntityCore.Migrations
{
    public partial class RemoveAuthorizationFromCustodies : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AuthorizationNumber",
                table: "_DeletedCustodyDetails");

            migrationBuilder.DropColumn(
                name: "AuthorizationNumber",
                table: "CustodyDetails");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AuthorizationNumber",
                table: "_DeletedCustodyDetails",
                maxLength: 128,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AuthorizationNumber",
                table: "CustodyDetails",
                maxLength: 128,
                nullable: true);
        }
    }
}
