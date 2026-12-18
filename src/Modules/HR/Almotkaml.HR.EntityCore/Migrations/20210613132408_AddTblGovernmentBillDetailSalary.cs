using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Metadata;

namespace Almotkaml.HR.EntityCore.Migrations
{
    public partial class AddTblGovernmentBillDetailSalary : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "GovernmentBillDetailSalaries",
                columns: table => new
                {
                    GovernmentBillDetailSalaryId = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    DebtAccountId = table.Column<int>(nullable: false),
                    ExtraDebtAccountId = table.Column<int>(nullable: true),
                    GovernmentBillSalaryId = table.Column<long>(nullable: false),
                    MonthDate = table.Column<DateTime>(nullable: false),
                    Statement = table.Column<string>(nullable: true),
                    Value = table.Column<decimal>(nullable: false),
                    _CreatedBy = table.Column<int>(nullable: false),
                    _DateCreated = table.Column<DateTime>(nullable: false),
                    _DateModified = table.Column<DateTime>(nullable: false),
                    _ModifiedBy = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GovernmentBillDetailSalaries", x => x.GovernmentBillDetailSalaryId);
                    table.ForeignKey(
                        name: "FK_GovernmentBillDetailSalaries_GovernmentBillSalaries_GovernmentBillSalaryId",
                        column: x => x.GovernmentBillSalaryId,
                        principalTable: "GovernmentBillSalaries",
                        principalColumn: "GovernmentBillSalaryId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_GovernmentBillDetailSalaries_GovernmentBillSalaryId",
                table: "GovernmentBillDetailSalaries",
                column: "GovernmentBillSalaryId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "GovernmentBillDetailSalaries");
        }
    }
}
