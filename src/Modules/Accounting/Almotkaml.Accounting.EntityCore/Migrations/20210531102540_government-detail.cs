using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Metadata;

namespace Almotkaml.Accounting.EntityCore.Migrations
{
    public partial class governmentdetail : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "Exchangee_Rate",
                table: "GovernmentBills",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.CreateTable(
                name: "GovernmentBillDetail",
                columns: table => new
                {
                    GovernmentBillDetailId = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    DebtAccountId = table.Column<int>(nullable: false),
                    ExtraDebtAccountId = table.Column<int>(nullable: true),
                    GovernmentBillId = table.Column<long>(nullable: false),
                    Statement = table.Column<string>(nullable: true),
                    Value = table.Column<decimal>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GovernmentBillDetail", x => x.GovernmentBillDetailId);
                    table.ForeignKey(
                        name: "FK_GovernmentBillDetail_AccountingManuals_DebtAccountId",
                        column: x => x.DebtAccountId,
                        principalTable: "AccountingManuals",
                        principalColumn: "AccountingManualId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_GovernmentBillDetail_AccountingManuals_ExtraDebtAccountId",
                        column: x => x.ExtraDebtAccountId,
                        principalTable: "AccountingManuals",
                        principalColumn: "AccountingManualId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GovernmentBillDetail_GovernmentBills_GovernmentBillId",
                        column: x => x.GovernmentBillId,
                        principalTable: "GovernmentBills",
                        principalColumn: "GovernmentBillId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_GovernmentBillDetail_DebtAccountId",
                table: "GovernmentBillDetail",
                column: "DebtAccountId");

            migrationBuilder.CreateIndex(
                name: "IX_GovernmentBillDetail_ExtraDebtAccountId",
                table: "GovernmentBillDetail",
                column: "ExtraDebtAccountId");

            migrationBuilder.CreateIndex(
                name: "IX_GovernmentBillDetail_GovernmentBillId",
                table: "GovernmentBillDetail",
                column: "GovernmentBillId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "GovernmentBillDetail");

            migrationBuilder.DropColumn(
                name: "Exchangee_Rate",
                table: "GovernmentBills");
        }
    }
}
