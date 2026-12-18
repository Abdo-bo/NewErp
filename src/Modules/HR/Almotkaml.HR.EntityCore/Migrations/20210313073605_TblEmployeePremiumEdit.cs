using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Metadata;

namespace Almotkaml.HR.EntityCore.Migrations
{
    public partial class TblEmployeePremiumEdit : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_EmployeePremiums",
                table: "EmployeePremiums");

            migrationBuilder.AddColumn<int>(
                name: "EmployeePremiumId",
                table: "EmployeePremiums",
                nullable: false,
                defaultValue: 0)
                .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn);

            migrationBuilder.AddPrimaryKey(
                name: "PK_EmployeePremiums",
                table: "EmployeePremiums",
                column: "EmployeePremiumId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeePremiums_PremiumId",
                table: "EmployeePremiums",
                column: "PremiumId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_EmployeePremiums",
                table: "EmployeePremiums");

            migrationBuilder.DropIndex(
                name: "IX_EmployeePremiums_PremiumId",
                table: "EmployeePremiums");

            migrationBuilder.DropColumn(
                name: "EmployeePremiumId",
                table: "EmployeePremiums");

            migrationBuilder.AddPrimaryKey(
                name: "PK_EmployeePremiums",
                table: "EmployeePremiums",
                columns: new[] { "PremiumId", "EmployeeId" });
        }
    }
}
