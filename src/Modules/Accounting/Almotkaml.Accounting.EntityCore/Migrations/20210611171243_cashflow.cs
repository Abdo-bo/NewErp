using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Metadata;

namespace Almotkaml.Accounting.EntityCore.Migrations
{
    public partial class cashflow : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Cashflowstatements",
                columns: table => new
                {
                    Cashflowstatementid = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    CostCenterId = table.Column<decimal>(maxLength: 128, nullable: false),
                    Date = table.Column<DateTime>(nullable: false),
                    Title = table.Column<string>(maxLength: 128, nullable: false),
                    _CreatedBy = table.Column<int>(nullable: false),
                    _DateCreated = table.Column<DateTime>(nullable: false),
                    _DateModified = table.Column<DateTime>(nullable: false),
                    _ModifiedBy = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cashflowstatements", x => x.Cashflowstatementid);
                });

            migrationBuilder.CreateTable(
                name: "CashflowstatementDetail",
                columns: table => new
                {
                    CashflowstatementDetailId = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    CashflowstatementId = table.Column<int>(nullable: false),
                    CostCenterId1 = table.Column<int>(nullable: true),
                    Field1 = table.Column<string>(maxLength: 128, nullable: true),
                    Field10 = table.Column<string>(maxLength: 128, nullable: true),
                    Field2 = table.Column<string>(maxLength: 128, nullable: true),
                    Field3 = table.Column<string>(maxLength: 128, nullable: true),
                    Field4 = table.Column<string>(maxLength: 128, nullable: true),
                    Field5 = table.Column<string>(maxLength: 128, nullable: true),
                    Field6 = table.Column<string>(maxLength: 128, nullable: true),
                    Field7 = table.Column<string>(maxLength: 128, nullable: true),
                    Field8 = table.Column<string>(maxLength: 128, nullable: true),
                    Field9 = table.Column<string>(maxLength: 128, nullable: true),
                    Rule1 = table.Column<bool>(nullable: false),
                    Rule10 = table.Column<bool>(nullable: false),
                    Rule2 = table.Column<bool>(nullable: false),
                    Rule3 = table.Column<bool>(nullable: false),
                    Rule4 = table.Column<bool>(nullable: false),
                    Rule5 = table.Column<bool>(nullable: false),
                    Rule6 = table.Column<bool>(nullable: false),
                    Rule7 = table.Column<bool>(nullable: false),
                    Rule8 = table.Column<bool>(nullable: false),
                    Rule9 = table.Column<bool>(nullable: false),
                    _CreatedBy = table.Column<int>(nullable: false),
                    _DateCreated = table.Column<DateTime>(nullable: false),
                    _DateModified = table.Column<DateTime>(nullable: false),
                    _ModifiedBy = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CashflowstatementDetail", x => x.CashflowstatementDetailId);
                    table.ForeignKey(
                        name: "FK_CashflowstatementDetail_Cashflowstatements_CashflowstatementId",
                        column: x => x.CashflowstatementId,
                        principalTable: "Cashflowstatements",
                        principalColumn: "Cashflowstatementid",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CashflowstatementDetail_CashflowstatementId",
                table: "CashflowstatementDetail",
                column: "CashflowstatementId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CashflowstatementDetail");

            migrationBuilder.DropTable(
                name: "Cashflowstatements");
        }
    }
}
