using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Metadata;

namespace Almotkaml.HR.EntityCore.Migrations
{
    public partial class TblHistorySubsendeds : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "HistorySubsended",
                columns: table => new
                {
                    HistorySubsendedId = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    BondNumber = table.Column<string>(nullable: true),
                    Calculationcase = table.Column<int>(nullable: false),
                    DateSubsended = table.Column<string>(nullable: true),
                    EmployeSharea = table.Column<decimal>(nullable: false),
                    EmployeeId = table.Column<int>(nullable: false),
                    FinalSalary = table.Column<decimal>(nullable: false),
                    HistorySubsendedNote = table.Column<string>(nullable: true),
                    ISSubsended = table.Column<bool>(nullable: false),
                    IncomTax = table.Column<decimal>(nullable: false),
                    IsClipord = table.Column<bool>(nullable: false),
                    IsClose = table.Column<bool>(nullable: false),
                    JoubNumber = table.Column<string>(nullable: true),
                    MonthDate = table.Column<string>(nullable: true),
                    NetSalray = table.Column<decimal>(nullable: false),
                    SalaryId = table.Column<long>(nullable: false),
                    SolidarityFundBond = table.Column<decimal>(nullable: false),
                    StampTax = table.Column<decimal>(nullable: false),
                    TotalSalray = table.Column<decimal>(nullable: false),
                    _CreatedBy = table.Column<int>(nullable: false),
                    _DateCreated = table.Column<DateTime>(nullable: false),
                    _DateModified = table.Column<DateTime>(nullable: false),
                    _ModifiedBy = table.Column<int>(nullable: false),
                    iSCloseMessage = table.Column<string>(nullable: true),
                    jihad = table.Column<decimal>(nullable: false),
                    subject = table.Column<decimal>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HistorySubsended", x => x.HistorySubsendedId);
                    table.ForeignKey(
                        name: "FK_HistorySubsended_Employees_EmployeeId",
                        column: x => x.EmployeeId,
                        principalTable: "Employees",
                        principalColumn: "EmployeeId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HistorySubsended_Salaries_SalaryId",
                        column: x => x.SalaryId,
                        principalTable: "Salaries",
                        principalColumn: "SalaryId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_HistorySubsended_EmployeeId",
                table: "HistorySubsended",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_HistorySubsended_SalaryId",
                table: "HistorySubsended",
                column: "SalaryId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "HistorySubsended");
        }
    }
}
