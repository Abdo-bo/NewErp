using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Metadata;

namespace Almotkaml.Accounting.EntityCore.Migrations
{
    public partial class AddReceiptCashes : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "ReceiptCashId",
                table: "Activities",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "ReceiptCashes",
                columns: table => new
                {
                    ReceiptCashId = table.Column<long>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Date = table.Column<DateTime>(nullable: false),
                    EntryId = table.Column<long>(nullable: true),
                    FromAccountingManualId = table.Column<int>(nullable: false),
                    IsClosed = table.Column<bool>(nullable: false),
                    Number = table.Column<long>(nullable: false),
                    Receiver = table.Column<string>(maxLength: 128, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReceiptCashes", x => x.ReceiptCashId);
                    table.ForeignKey(
                        name: "FK_ReceiptCashes_Entries_EntryId",
                        column: x => x.EntryId,
                        principalTable: "Entries",
                        principalColumn: "EntryId",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_ReceiptCashes_AccountingManuals_FromAccountingManualId",
                        column: x => x.FromAccountingManualId,
                        principalTable: "AccountingManuals",
                        principalColumn: "AccountingManualId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ReceiptCashDetails",
                columns: table => new
                {
                    ReceiptCashDetailId = table.Column<long>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    AuthorizationNumber = table.Column<string>(maxLength: 128, nullable: false),
                    CostCenterId = table.Column<int>(nullable: false),
                    DocumentNumber = table.Column<string>(maxLength: 128, nullable: false),
                    ExchangeRate = table.Column<decimal>(nullable: false),
                    Notes = table.Column<string>(maxLength: 1000, nullable: true),
                    ReceiptCashId = table.Column<long>(nullable: false),
                    ToAccountingManualId = table.Column<int>(nullable: false),
                    Value = table.Column<decimal>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReceiptCashDetails", x => x.ReceiptCashDetailId);
                    table.ForeignKey(
                        name: "FK_ReceiptCashDetails_CostCenters_CostCenterId",
                        column: x => x.CostCenterId,
                        principalTable: "CostCenters",
                        principalColumn: "CostCenterId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ReceiptCashDetails_ReceiptCashes_ReceiptCashId",
                        column: x => x.ReceiptCashId,
                        principalTable: "ReceiptCashes",
                        principalColumn: "ReceiptCashId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ReceiptCashDetails_AccountingManuals_ToAccountingManualId",
                        column: x => x.ToAccountingManualId,
                        principalTable: "AccountingManuals",
                        principalColumn: "AccountingManualId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Activities_ReceiptCashId",
                table: "Activities",
                column: "ReceiptCashId");

            migrationBuilder.CreateIndex(
                name: "IX_ReceiptCashes_EntryId",
                table: "ReceiptCashes",
                column: "EntryId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ReceiptCashes_FromAccountingManualId",
                table: "ReceiptCashes",
                column: "FromAccountingManualId");

            migrationBuilder.CreateIndex(
                name: "IX_ReceiptCashDetails_CostCenterId",
                table: "ReceiptCashDetails",
                column: "CostCenterId");

            migrationBuilder.CreateIndex(
                name: "IX_ReceiptCashDetails_ReceiptCashId",
                table: "ReceiptCashDetails",
                column: "ReceiptCashId");

            migrationBuilder.CreateIndex(
                name: "IX_ReceiptCashDetails_ToAccountingManualId",
                table: "ReceiptCashDetails",
                column: "ToAccountingManualId");

            migrationBuilder.AddForeignKey(
                name: "FK_Activities_ReceiptCashes_ReceiptCashId",
                table: "Activities",
                column: "ReceiptCashId",
                principalTable: "ReceiptCashes",
                principalColumn: "ReceiptCashId",
                onDelete: ReferentialAction.SetNull);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Activities_ReceiptCashes_ReceiptCashId",
                table: "Activities");

            migrationBuilder.DropTable(
                name: "ReceiptCashDetails");

            migrationBuilder.DropTable(
                name: "ReceiptCashes");

            migrationBuilder.DropIndex(
                name: "IX_Activities_ReceiptCashId",
                table: "Activities");

            migrationBuilder.DropColumn(
                name: "ReceiptCashId",
                table: "Activities");
        }
    }
}
