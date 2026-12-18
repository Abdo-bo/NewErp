using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Metadata;

namespace Almotkaml.Accounting.EntityCore.Migrations
{
    public partial class BankReconciliations : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BankReconciliations",
                columns: table => new
                {
                    BankReconciliationId = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Balance = table.Column<decimal>(type: "decimal(18,3)", nullable: false),
                    BankAccountId = table.Column<int>(nullable: false),
                    _CreatedBy = table.Column<int>(nullable: false),
                    _DateCreated = table.Column<DateTime>(nullable: false),
                    _DateModified = table.Column<DateTime>(nullable: false),
                    _ModifiedBy = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BankReconciliations", x => x.BankReconciliationId);
                    table.ForeignKey(
                        name: "FK_BankReconciliations_AccountingManuals_BankAccountId",
                        column: x => x.BankAccountId,
                        principalTable: "AccountingManuals",
                        principalColumn: "AccountingManualId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "BankReconciliationDetails",
                columns: table => new
                {
                    BankReconciliationDetailId = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    BankReconciliationId = table.Column<int>(nullable: false),
                    BondNumber = table.Column<string>(maxLength: 128, nullable: true),
                    Value = table.Column<decimal>(type: "decimal(18,3)", nullable: false),
                    _CreatedBy = table.Column<int>(nullable: false),
                    _DateCreated = table.Column<DateTime>(nullable: false),
                    _DateModified = table.Column<DateTime>(nullable: false),
                    _ModifiedBy = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BankReconciliationDetails", x => x.BankReconciliationDetailId);
                    table.ForeignKey(
                        name: "FK_BankReconciliationDetails_BankReconciliations_BankReconciliationId",
                        column: x => x.BankReconciliationId,
                        principalTable: "BankReconciliations",
                        principalColumn: "BankReconciliationId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_BankReconciliations_BankAccountId",
                table: "BankReconciliations",
                column: "BankAccountId");

            migrationBuilder.CreateIndex(
                name: "IX_BankReconciliationDetails_BankReconciliationId",
                table: "BankReconciliationDetails",
                column: "BankReconciliationId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BankReconciliationDetails");

            migrationBuilder.DropTable(
                name: "BankReconciliations");
        }
    }
}
