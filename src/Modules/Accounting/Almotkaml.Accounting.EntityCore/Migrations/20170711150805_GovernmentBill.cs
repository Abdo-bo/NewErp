using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Metadata;

namespace Almotkaml.Accounting.EntityCore.Migrations
{
    public partial class GovernmentBill : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "GovernmentBills",
                columns: table => new
                {
                    GovernmentBillId = table.Column<long>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    AuthorizationId = table.Column<int>(nullable: false),
                    BondNumber = table.Column<long>(nullable: true),
                    CostCenterId = table.Column<int>(nullable: false),
                    CreditAccountId = table.Column<int>(nullable: false),
                    Date = table.Column<DateTime>(nullable: false),
                    DebtAccountId = table.Column<int>(nullable: false),
                    EntryId = table.Column<long>(nullable: true),
                    ExtraCreditAccountId = table.Column<int>(nullable: true),
                    ExtraValue = table.Column<decimal>(type: "decimal(18,3)", nullable: true),
                    FundBook = table.Column<int>(nullable: false),
                    IsClosed = table.Column<bool>(nullable: false),
                    IsReconciled = table.Column<bool>(nullable: false),
                    Number = table.Column<long>(nullable: false),
                    PaymentMethod = table.Column<int>(nullable: false),
                    Receiver = table.Column<string>(maxLength: 128, nullable: false),
                    RecordNumber = table.Column<int>(nullable: false),
                    Statement = table.Column<string>(maxLength: 1000, nullable: false),
                    Value = table.Column<decimal>(type: "decimal(18,3)", nullable: false),
                    _CreatedBy = table.Column<int>(nullable: false),
                    _DateCreated = table.Column<DateTime>(nullable: false),
                    _DateModified = table.Column<DateTime>(nullable: false),
                    _ModifiedBy = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GovernmentBills", x => x.GovernmentBillId);
                    table.ForeignKey(
                        name: "FK_GovernmentBills_CostCenters_CostCenterId",
                        column: x => x.CostCenterId,
                        principalTable: "CostCenters",
                        principalColumn: "CostCenterId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GovernmentBills_AccountingManuals_CreditAccountId",
                        column: x => x.CreditAccountId,
                        principalTable: "AccountingManuals",
                        principalColumn: "AccountingManualId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GovernmentBills_AccountingManuals_DebtAccountId",
                        column: x => x.DebtAccountId,
                        principalTable: "AccountingManuals",
                        principalColumn: "AccountingManualId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GovernmentBills_Entries_EntryId",
                        column: x => x.EntryId,
                        principalTable: "Entries",
                        principalColumn: "EntryId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GovernmentBills_AccountingManuals_ExtraCreditAccountId",
                        column: x => x.ExtraCreditAccountId,
                        principalTable: "AccountingManuals",
                        principalColumn: "AccountingManualId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_GovernmentBills_CostCenterId",
                table: "GovernmentBills",
                column: "CostCenterId");

            migrationBuilder.CreateIndex(
                name: "IX_GovernmentBills_CreditAccountId",
                table: "GovernmentBills",
                column: "CreditAccountId");

            migrationBuilder.CreateIndex(
                name: "IX_GovernmentBills_DebtAccountId",
                table: "GovernmentBills",
                column: "DebtAccountId");

            migrationBuilder.CreateIndex(
                name: "IX_GovernmentBills_EntryId",
                table: "GovernmentBills",
                column: "EntryId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_GovernmentBills_ExtraCreditAccountId",
                table: "GovernmentBills",
                column: "ExtraCreditAccountId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "GovernmentBills");
        }
    }
}
