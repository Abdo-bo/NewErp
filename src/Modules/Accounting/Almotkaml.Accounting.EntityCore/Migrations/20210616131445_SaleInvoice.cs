using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Metadata;

namespace Almotkaml.Accounting.EntityCore.Migrations
{
    public partial class SaleInvoice : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SaleInvoices",
                columns: table => new
                {
                    saleinvoiceId = table.Column<long>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    CostCenterId = table.Column<int>(nullable: false),
                    CreditAccountId = table.Column<int>(nullable: false),
                    Date = table.Column<DateTime>(nullable: false),
                    DebtAccountId = table.Column<int>(nullable: false),
                    EntryId = table.Column<long>(nullable: true),
                    Exchangee_Rate = table.Column<decimal>(nullable: true),
                    IsClosed = table.Column<bool>(nullable: false),
                    Note = table.Column<string>(nullable: true),
                    Number = table.Column<int>(nullable: false),
                    Value = table.Column<decimal>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SaleInvoices", x => x.saleinvoiceId);
                    table.ForeignKey(
                        name: "FK_SaleInvoices_CostCenters_CostCenterId",
                        column: x => x.CostCenterId,
                        principalTable: "CostCenters",
                        principalColumn: "CostCenterId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SaleInvoices_AccountingManuals_CreditAccountId",
                        column: x => x.CreditAccountId,
                        principalTable: "AccountingManuals",
                        principalColumn: "AccountingManualId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SaleInvoices_AccountingManuals_DebtAccountId",
                        column: x => x.DebtAccountId,
                        principalTable: "AccountingManuals",
                        principalColumn: "AccountingManualId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SaleInvoices_Entries_EntryId",
                        column: x => x.EntryId,
                        principalTable: "Entries",
                        principalColumn: "EntryId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SaleInvoices_CostCenterId",
                table: "SaleInvoices",
                column: "CostCenterId");

            migrationBuilder.CreateIndex(
                name: "IX_SaleInvoices_CreditAccountId",
                table: "SaleInvoices",
                column: "CreditAccountId");

            migrationBuilder.CreateIndex(
                name: "IX_SaleInvoices_DebtAccountId",
                table: "SaleInvoices",
                column: "DebtAccountId");

            migrationBuilder.CreateIndex(
                name: "IX_SaleInvoices_EntryId",
                table: "SaleInvoices",
                column: "EntryId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SaleInvoices");
        }
    }
}
