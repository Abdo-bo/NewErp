using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Metadata;

namespace Almotkaml.Accounting.EntityCore.Migrations
{
    public partial class Custody : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "CustodyId",
                table: "Activities",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Custodies",
                columns: table => new
                {
                    CustodyId = table.Column<long>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Date = table.Column<DateTime>(nullable: false),
                    EntryId = table.Column<long>(nullable: true),
                    IsClosed = table.Column<bool>(nullable: false),
                    Number = table.Column<long>(nullable: false),
                    Receiver = table.Column<string>(maxLength: 128, nullable: false),
                    RelatedToAccountId = table.Column<int>(nullable: true),
                    ToAccountingManualId = table.Column<int>(nullable: false),
                    _CreatedBy = table.Column<int>(nullable: false),
                    _DateCreated = table.Column<DateTime>(nullable: false),
                    _DateModified = table.Column<DateTime>(nullable: false),
                    _ModifiedBy = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Custodies", x => x.CustodyId);
                    table.ForeignKey(
                        name: "FK_Custodies_Entries_EntryId",
                        column: x => x.EntryId,
                        principalTable: "Entries",
                        principalColumn: "EntryId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Custodies_AccountingManuals_RelatedToAccountId",
                        column: x => x.RelatedToAccountId,
                        principalTable: "AccountingManuals",
                        principalColumn: "AccountingManualId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Custodies_AccountingManuals_ToAccountingManualId",
                        column: x => x.ToAccountingManualId,
                        principalTable: "AccountingManuals",
                        principalColumn: "AccountingManualId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CustodyDetails",
                columns: table => new
                {
                    CustodyDetailId = table.Column<long>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    AuthorizationNumber = table.Column<string>(maxLength: 128, nullable: true),
                    CostCenterId = table.Column<int>(nullable: false),
                    CustodyId = table.Column<long>(nullable: false),
                    DocumentNumber = table.Column<string>(maxLength: 128, nullable: true),
                    ExchangeRate = table.Column<decimal>(type: "decimal(18,3)", nullable: false),
                    FromAccountingManualId = table.Column<int>(nullable: false),
                    Notes = table.Column<string>(maxLength: 128, nullable: true),
                    Value = table.Column<decimal>(type: "decimal(18,3)", nullable: false),
                    _CreatedBy = table.Column<int>(nullable: false),
                    _DateCreated = table.Column<DateTime>(nullable: false),
                    _DateModified = table.Column<DateTime>(nullable: false),
                    _ModifiedBy = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CustodyDetails", x => x.CustodyDetailId);
                    table.ForeignKey(
                        name: "FK_CustodyDetails_CostCenters_CostCenterId",
                        column: x => x.CostCenterId,
                        principalTable: "CostCenters",
                        principalColumn: "CostCenterId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CustodyDetails_Custodies_CustodyId",
                        column: x => x.CustodyId,
                        principalTable: "Custodies",
                        principalColumn: "CustodyId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CustodyDetails_AccountingManuals_FromAccountingManualId",
                        column: x => x.FromAccountingManualId,
                        principalTable: "AccountingManuals",
                        principalColumn: "AccountingManualId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Activities_CustodyId",
                table: "Activities",
                column: "CustodyId");

            migrationBuilder.CreateIndex(
                name: "IX_Custodies_EntryId",
                table: "Custodies",
                column: "EntryId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Custodies_RelatedToAccountId",
                table: "Custodies",
                column: "RelatedToAccountId");

            migrationBuilder.CreateIndex(
                name: "IX_Custodies_ToAccountingManualId",
                table: "Custodies",
                column: "ToAccountingManualId");

            migrationBuilder.CreateIndex(
                name: "IX_CustodyDetails_CostCenterId",
                table: "CustodyDetails",
                column: "CostCenterId");

            migrationBuilder.CreateIndex(
                name: "IX_CustodyDetails_CustodyId",
                table: "CustodyDetails",
                column: "CustodyId");

            migrationBuilder.CreateIndex(
                name: "IX_CustodyDetails_FromAccountingManualId",
                table: "CustodyDetails",
                column: "FromAccountingManualId");

            migrationBuilder.AddForeignKey(
                name: "FK_Activities_Custodies_CustodyId",
                table: "Activities",
                column: "CustodyId",
                principalTable: "Custodies",
                principalColumn: "CustodyId",
                onDelete: ReferentialAction.SetNull);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Activities_Custodies_CustodyId",
                table: "Activities");

            migrationBuilder.DropTable(
                name: "CustodyDetails");

            migrationBuilder.DropTable(
                name: "Custodies");

            migrationBuilder.DropIndex(
                name: "IX_Activities_CustodyId",
                table: "Activities");

            migrationBuilder.DropColumn(
                name: "CustodyId",
                table: "Activities");
        }
    }
}
