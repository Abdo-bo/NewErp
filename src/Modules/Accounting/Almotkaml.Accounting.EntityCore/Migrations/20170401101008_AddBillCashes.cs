using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Metadata;

namespace Almotkaml.Accounting.EntityCore.Migrations
{
    public partial class AddBillCashes : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "BillCashId",
                table: "Activities",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "BillCashes",
                columns: table => new
                {
                    BillCashId = table.Column<long>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Date = table.Column<DateTime>(nullable: false),
                    EntryId = table.Column<long>(nullable: true),
                    IsClosed = table.Column<bool>(nullable: false),
                    Number = table.Column<long>(nullable: false),
                    Receiver = table.Column<string>(maxLength: 128, nullable: false),
                    ToAccountingManualId = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BillCashes", x => x.BillCashId);
                    table.ForeignKey(
                        name: "FK_BillCashes_Entries_EntryId",
                        column: x => x.EntryId,
                        principalTable: "Entries",
                        principalColumn: "EntryId",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_BillCashes_AccountingManuals_ToAccountingManualId",
                        column: x => x.ToAccountingManualId,
                        principalTable: "AccountingManuals",
                        principalColumn: "AccountingManualId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "BillCashDetails",
                columns: table => new
                {
                    BillCashDetailId = table.Column<long>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    AuthorizationNumber = table.Column<string>(maxLength: 128, nullable: false),
                    BillCashId = table.Column<long>(nullable: false),
                    CostCenterId = table.Column<int>(nullable: false),
                    DocumentNumber = table.Column<string>(maxLength: 128, nullable: false),
                    ExchangeRate = table.Column<decimal>(nullable: false),
                    FromAccountingManualId = table.Column<int>(nullable: false),
                    Notes = table.Column<string>(maxLength: 1000, nullable: true),
                    Value = table.Column<decimal>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BillCashDetails", x => x.BillCashDetailId);
                    table.ForeignKey(
                        name: "FK_BillCashDetails_BillCashes_BillCashId",
                        column: x => x.BillCashId,
                        principalTable: "BillCashes",
                        principalColumn: "BillCashId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_BillCashDetails_CostCenters_CostCenterId",
                        column: x => x.CostCenterId,
                        principalTable: "CostCenters",
                        principalColumn: "CostCenterId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BillCashDetails_AccountingManuals_FromAccountingManualId",
                        column: x => x.FromAccountingManualId,
                        principalTable: "AccountingManuals",
                        principalColumn: "AccountingManualId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Activities_BillCashId",
                table: "Activities",
                column: "BillCashId");

            migrationBuilder.CreateIndex(
                name: "IX_BillCashes_EntryId",
                table: "BillCashes",
                column: "EntryId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_BillCashes_ToAccountingManualId",
                table: "BillCashes",
                column: "ToAccountingManualId");

            migrationBuilder.CreateIndex(
                name: "IX_BillCashDetails_BillCashId",
                table: "BillCashDetails",
                column: "BillCashId");

            migrationBuilder.CreateIndex(
                name: "IX_BillCashDetails_CostCenterId",
                table: "BillCashDetails",
                column: "CostCenterId");

            migrationBuilder.CreateIndex(
                name: "IX_BillCashDetails_FromAccountingManualId",
                table: "BillCashDetails",
                column: "FromAccountingManualId");

            migrationBuilder.AddForeignKey(
                name: "FK_Activities_BillCashes_BillCashId",
                table: "Activities",
                column: "BillCashId",
                principalTable: "BillCashes",
                principalColumn: "BillCashId",
                onDelete: ReferentialAction.SetNull);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Activities_BillCashes_BillCashId",
                table: "Activities");

            migrationBuilder.DropTable(
                name: "BillCashDetails");

            migrationBuilder.DropTable(
                name: "BillCashes");

            migrationBuilder.DropIndex(
                name: "IX_Activities_BillCashId",
                table: "Activities");

            migrationBuilder.DropColumn(
                name: "BillCashId",
                table: "Activities");
        }
    }
}
