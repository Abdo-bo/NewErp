using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Metadata;

namespace Almotkaml.Accounting.EntityCore.Migrations
{
    public partial class AddReceiptBonds : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "ReceiptBondId",
                table: "Activities",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "ReceiptBonds",
                columns: table => new
                {
                    ReceiptBondId = table.Column<long>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    BondNumber = table.Column<string>(maxLength: 128, nullable: false),
                    Date = table.Column<DateTime>(nullable: false),
                    EntryId = table.Column<long>(nullable: true),
                    FromAccountingManualId = table.Column<int>(nullable: false),
                    IsClosed = table.Column<bool>(nullable: false),
                    IsReconciled = table.Column<bool>(nullable: false),
                    Number = table.Column<long>(nullable: false),
                    Receiver = table.Column<string>(maxLength: 128, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReceiptBonds", x => x.ReceiptBondId);
                    table.ForeignKey(
                        name: "FK_ReceiptBonds_Entries_EntryId",
                        column: x => x.EntryId,
                        principalTable: "Entries",
                        principalColumn: "EntryId",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_ReceiptBonds_AccountingManuals_FromAccountingManualId",
                        column: x => x.FromAccountingManualId,
                        principalTable: "AccountingManuals",
                        principalColumn: "AccountingManualId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ReceiptBondDetails",
                columns: table => new
                {
                    ReceiptBondDetailId = table.Column<long>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    AuthorizationNumber = table.Column<string>(maxLength: 128, nullable: false),
                    CostCenterId = table.Column<int>(nullable: false),
                    DocumentNumber = table.Column<string>(maxLength: 128, nullable: false),
                    ExchangeRate = table.Column<decimal>(nullable: false),
                    Notes = table.Column<string>(maxLength: 1000, nullable: true),
                    ReceiptBondId = table.Column<long>(nullable: false),
                    ToAccountingManualId = table.Column<int>(nullable: false),
                    Value = table.Column<decimal>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReceiptBondDetails", x => x.ReceiptBondDetailId);
                    table.ForeignKey(
                        name: "FK_ReceiptBondDetails_CostCenters_CostCenterId",
                        column: x => x.CostCenterId,
                        principalTable: "CostCenters",
                        principalColumn: "CostCenterId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ReceiptBondDetails_ReceiptBonds_ReceiptBondId",
                        column: x => x.ReceiptBondId,
                        principalTable: "ReceiptBonds",
                        principalColumn: "ReceiptBondId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ReceiptBondDetails_AccountingManuals_ToAccountingManualId",
                        column: x => x.ToAccountingManualId,
                        principalTable: "AccountingManuals",
                        principalColumn: "AccountingManualId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Activities_ReceiptBondId",
                table: "Activities",
                column: "ReceiptBondId");

            migrationBuilder.CreateIndex(
                name: "IX_ReceiptBonds_EntryId",
                table: "ReceiptBonds",
                column: "EntryId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ReceiptBonds_FromAccountingManualId",
                table: "ReceiptBonds",
                column: "FromAccountingManualId");

            migrationBuilder.CreateIndex(
                name: "IX_ReceiptBondDetails_CostCenterId",
                table: "ReceiptBondDetails",
                column: "CostCenterId");

            migrationBuilder.CreateIndex(
                name: "IX_ReceiptBondDetails_ReceiptBondId",
                table: "ReceiptBondDetails",
                column: "ReceiptBondId");

            migrationBuilder.CreateIndex(
                name: "IX_ReceiptBondDetails_ToAccountingManualId",
                table: "ReceiptBondDetails",
                column: "ToAccountingManualId");

            migrationBuilder.AddForeignKey(
                name: "FK_Activities_ReceiptBonds_ReceiptBondId",
                table: "Activities",
                column: "ReceiptBondId",
                principalTable: "ReceiptBonds",
                principalColumn: "ReceiptBondId",
                onDelete: ReferentialAction.SetNull);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Activities_ReceiptBonds_ReceiptBondId",
                table: "Activities");

            migrationBuilder.DropTable(
                name: "ReceiptBondDetails");

            migrationBuilder.DropTable(
                name: "ReceiptBonds");

            migrationBuilder.DropIndex(
                name: "IX_Activities_ReceiptBondId",
                table: "Activities");

            migrationBuilder.DropColumn(
                name: "ReceiptBondId",
                table: "Activities");
        }
    }
}
