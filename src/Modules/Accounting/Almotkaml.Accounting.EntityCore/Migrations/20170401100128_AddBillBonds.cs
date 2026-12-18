using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Metadata;

namespace Almotkaml.Accounting.EntityCore.Migrations
{
    public partial class AddBillBonds : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "BillBondId",
                table: "Activities",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "BillBonds",
                columns: table => new
                {
                    BillBondId = table.Column<long>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    BondNumber = table.Column<string>(maxLength: 128, nullable: false),
                    Date = table.Column<DateTime>(nullable: false),
                    EntryId = table.Column<long>(nullable: true),
                    IsClosed = table.Column<bool>(nullable: false),
                    IsReconciled = table.Column<bool>(nullable: false),
                    Number = table.Column<long>(nullable: false),
                    Receiver = table.Column<string>(maxLength: 128, nullable: false),
                    ToAccountingManualId = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BillBonds", x => x.BillBondId);
                    table.ForeignKey(
                        name: "FK_BillBonds_Entries_EntryId",
                        column: x => x.EntryId,
                        principalTable: "Entries",
                        principalColumn: "EntryId",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_BillBonds_AccountingManuals_ToAccountingManualId",
                        column: x => x.ToAccountingManualId,
                        principalTable: "AccountingManuals",
                        principalColumn: "AccountingManualId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "BillBondDetails",
                columns: table => new
                {
                    BillBondDetailId = table.Column<long>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    AuthorizationNumber = table.Column<string>(maxLength: 128, nullable: false),
                    BillBondId = table.Column<long>(nullable: false),
                    CostCenterId = table.Column<int>(nullable: false),
                    DocumentNumber = table.Column<string>(maxLength: 128, nullable: false),
                    ExchangeRate = table.Column<decimal>(nullable: false),
                    FromAccountingManualId = table.Column<int>(nullable: false),
                    Notes = table.Column<string>(maxLength: 1000, nullable: true),
                    Value = table.Column<decimal>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BillBondDetails", x => x.BillBondDetailId);
                    table.ForeignKey(
                        name: "FK_BillBondDetails_BillBonds_BillBondId",
                        column: x => x.BillBondId,
                        principalTable: "BillBonds",
                        principalColumn: "BillBondId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_BillBondDetails_CostCenters_CostCenterId",
                        column: x => x.CostCenterId,
                        principalTable: "CostCenters",
                        principalColumn: "CostCenterId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BillBondDetails_AccountingManuals_FromAccountingManualId",
                        column: x => x.FromAccountingManualId,
                        principalTable: "AccountingManuals",
                        principalColumn: "AccountingManualId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Activities_BillBondId",
                table: "Activities",
                column: "BillBondId");

            migrationBuilder.CreateIndex(
                name: "IX_BillBonds_EntryId",
                table: "BillBonds",
                column: "EntryId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_BillBonds_ToAccountingManualId",
                table: "BillBonds",
                column: "ToAccountingManualId");

            migrationBuilder.CreateIndex(
                name: "IX_BillBondDetails_BillBondId",
                table: "BillBondDetails",
                column: "BillBondId");

            migrationBuilder.CreateIndex(
                name: "IX_BillBondDetails_CostCenterId",
                table: "BillBondDetails",
                column: "CostCenterId");

            migrationBuilder.CreateIndex(
                name: "IX_BillBondDetails_FromAccountingManualId",
                table: "BillBondDetails",
                column: "FromAccountingManualId");

            migrationBuilder.AddForeignKey(
                name: "FK_Activities_BillBonds_BillBondId",
                table: "Activities",
                column: "BillBondId",
                principalTable: "BillBonds",
                principalColumn: "BillBondId",
                onDelete: ReferentialAction.SetNull);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Activities_BillBonds_BillBondId",
                table: "Activities");

            migrationBuilder.DropTable(
                name: "BillBondDetails");

            migrationBuilder.DropTable(
                name: "BillBonds");

            migrationBuilder.DropIndex(
                name: "IX_Activities_BillBondId",
                table: "Activities");

            migrationBuilder.DropColumn(
                name: "BillBondId",
                table: "Activities");
        }
    }
}
