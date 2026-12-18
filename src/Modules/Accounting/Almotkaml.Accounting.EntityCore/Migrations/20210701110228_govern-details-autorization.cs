using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Almotkaml.Accounting.EntityCore.Migrations
{
    public partial class governdetailsautorization : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AuthorizationId",
                table: "GovernmentBillDetail",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_GovernmentBillDetail_AuthorizationId",
                table: "GovernmentBillDetail",
                column: "AuthorizationId");

            migrationBuilder.AddForeignKey(
                name: "FK_GovernmentBillDetail_Authorizations_AuthorizationId",
                table: "GovernmentBillDetail",
                column: "AuthorizationId",
                principalTable: "Authorizations",
                principalColumn: "AuthorizationId",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_GovernmentBillDetail_Authorizations_AuthorizationId",
                table: "GovernmentBillDetail");

            migrationBuilder.DropIndex(
                name: "IX_GovernmentBillDetail_AuthorizationId",
                table: "GovernmentBillDetail");

            migrationBuilder.DropColumn(
                name: "AuthorizationId",
                table: "GovernmentBillDetail");
        }
    }
}
