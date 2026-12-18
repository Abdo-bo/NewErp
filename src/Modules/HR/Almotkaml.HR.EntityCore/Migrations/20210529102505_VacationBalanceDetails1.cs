using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Metadata;

namespace Almotkaml.HR.EntityCore.Migrations
{
    public partial class VacationBalanceDetails1 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            

          
              
            migrationBuilder.CreateTable(
                name: "VacationBalanceDetails",
                columns: table => new
                {
                    VacationBalanceDetailsId = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    BalanceDetails = table.Column<string>(nullable: true),
                    EmployeeId = table.Column<int>(nullable: false),
                    VacationYearBalance = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VacationBalanceDetails", x => x.VacationBalanceDetailsId);
                    table.ForeignKey(
                        name: "FK_VacationBalanceDetails_Employees_EmployeeId",
                        column: x => x.EmployeeId,
                        principalTable: "Employees",
                        principalColumn: "EmployeeId",
                        onDelete: ReferentialAction.Cascade);
                });


            migrationBuilder.CreateIndex(
                name: "IX_VacationBalanceDetails_EmployeeId",
                table: "VacationBalanceDetails",
                column: "EmployeeId",
                unique: true);
            
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            

            migrationBuilder.DropTable(
                name: "VacationBalanceDetails");

           
        }
    }
}
