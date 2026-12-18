using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Metadata;

namespace Almotkaml.Accounting.EntityCore.Migrations
{
    public partial class GovernmentCustody : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "GovernmentCustodies",
                columns: table => new
                {
                    GovernmentCustodyId = table.Column<long>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    BondNumber = table.Column<long>(nullable: true),
                    CostCenterId = table.Column<int>(nullable: false),
                    CreditAccountId = table.Column<int>(nullable: true),
                    CustodyAccountId = table.Column<int>(nullable: false),
                    Date = table.Column<DateTime>(nullable: false),
                    EntryId = table.Column<long>(nullable: true),
                    FundBook = table.Column<int>(nullable: true),
                    IsClosed = table.Column<bool>(nullable: false),
                    IsReconciled = table.Column<bool>(nullable: false),
                    Number = table.Column<long>(nullable: false),
                    PaymentMethod = table.Column<int>(nullable: true),
                    Receiver = table.Column<string>(maxLength: 1000, nullable: false),
                    RecordNumber = table.Column<int>(nullable: false),
                    Statement = table.Column<string>(maxLength: 1000, nullable: false),
                    Type = table.Column<int>(nullable: false),
                    _CreatedBy = table.Column<int>(nullable: false),
                    _DateCreated = table.Column<DateTime>(nullable: false),
                    _DateModified = table.Column<DateTime>(nullable: false),
                    _ModifiedBy = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GovernmentCustodies", x => x.GovernmentCustodyId);
                    table.ForeignKey(
                        name: "FK_GovernmentCustodies_CostCenters_CostCenterId",
                        column: x => x.CostCenterId,
                        principalTable: "CostCenters",
                        principalColumn: "CostCenterId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GovernmentCustodies_AccountingManuals_CreditAccountId",
                        column: x => x.CreditAccountId,
                        principalTable: "AccountingManuals",
                        principalColumn: "AccountingManualId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GovernmentCustodies_AccountingManuals_CustodyAccountId",
                        column: x => x.CustodyAccountId,
                        principalTable: "AccountingManuals",
                        principalColumn: "AccountingManualId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GovernmentCustodies_Entries_EntryId",
                        column: x => x.EntryId,
                        principalTable: "Entries",
                        principalColumn: "EntryId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "GovernmentCustodyDetails",
                columns: table => new
                {
                    GovernmentCustodyDetailId = table.Column<long>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    AuthorizationId = table.Column<int>(nullable: true),
                    DebtAccountId = table.Column<int>(nullable: false),
                    GovernmentCustodyId = table.Column<long>(nullable: false),
                    IsReconciled = table.Column<bool>(nullable: false),
                    Note = table.Column<string>(maxLength: 1000, nullable: true),
                    Value = table.Column<decimal>(type: "decimal(18,3)", nullable: false),
                    _CreatedBy = table.Column<int>(nullable: false),
                    _DateCreated = table.Column<DateTime>(nullable: false),
                    _DateModified = table.Column<DateTime>(nullable: false),
                    _ModifiedBy = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GovernmentCustodyDetails", x => x.GovernmentCustodyDetailId);
                    table.ForeignKey(
                        name: "FK_GovernmentCustodyDetails_Authorizations_AuthorizationId",
                        column: x => x.AuthorizationId,
                        principalTable: "Authorizations",
                        principalColumn: "AuthorizationId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GovernmentCustodyDetails_AccountingManuals_DebtAccountId",
                        column: x => x.DebtAccountId,
                        principalTable: "AccountingManuals",
                        principalColumn: "AccountingManualId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GovernmentCustodyDetails_GovernmentCustodies_GovernmentCustodyId",
                        column: x => x.GovernmentCustodyId,
                        principalTable: "GovernmentCustodies",
                        principalColumn: "GovernmentCustodyId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_GovernmentCustodies_CostCenterId",
                table: "GovernmentCustodies",
                column: "CostCenterId");

            migrationBuilder.CreateIndex(
                name: "IX_GovernmentCustodies_CreditAccountId",
                table: "GovernmentCustodies",
                column: "CreditAccountId");

            migrationBuilder.CreateIndex(
                name: "IX_GovernmentCustodies_CustodyAccountId",
                table: "GovernmentCustodies",
                column: "CustodyAccountId");

            migrationBuilder.CreateIndex(
                name: "IX_GovernmentCustodies_EntryId",
                table: "GovernmentCustodies",
                column: "EntryId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_GovernmentCustodyDetails_AuthorizationId",
                table: "GovernmentCustodyDetails",
                column: "AuthorizationId");

            migrationBuilder.CreateIndex(
                name: "IX_GovernmentCustodyDetails_DebtAccountId",
                table: "GovernmentCustodyDetails",
                column: "DebtAccountId");

            migrationBuilder.CreateIndex(
                name: "IX_GovernmentCustodyDetails_GovernmentCustodyId",
                table: "GovernmentCustodyDetails",
                column: "GovernmentCustodyId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "GovernmentCustodyDetails");

            migrationBuilder.DropTable(
                name: "GovernmentCustodies");
        }
    }
}
