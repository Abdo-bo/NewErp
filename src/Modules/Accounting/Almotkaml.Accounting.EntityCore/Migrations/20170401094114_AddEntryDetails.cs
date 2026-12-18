using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Metadata;

namespace Almotkaml.Accounting.EntityCore.Migrations
{
    public partial class AddEntryDetails : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "EntryDetails",
                columns: table => new
                {
                    EntryDetailId = table.Column<long>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    AccountingManualId = table.Column<int>(nullable: false),
                    CostCenterId = table.Column<int>(nullable: true),
                    CostCenterName = table.Column<string>(maxLength: 128, nullable: true),
                    Credit = table.Column<decimal>(nullable: false),
                    Debt = table.Column<decimal>(nullable: false),
                    DocumentNumber = table.Column<string>(maxLength: 128, nullable: false),
                    EntryId = table.Column<long>(nullable: false),
                    Notes = table.Column<string>(maxLength: 1000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EntryDetails", x => x.EntryDetailId);
                    table.ForeignKey(
                        name: "FK_EntryDetails_AccountingManuals_AccountingManualId",
                        column: x => x.AccountingManualId,
                        principalTable: "AccountingManuals",
                        principalColumn: "AccountingManualId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EntryDetails_CostCenters_CostCenterId",
                        column: x => x.CostCenterId,
                        principalTable: "CostCenters",
                        principalColumn: "CostCenterId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EntryDetails_Entries_EntryId",
                        column: x => x.EntryId,
                        principalTable: "Entries",
                        principalColumn: "EntryId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EntryDetails_AccountingManualId",
                table: "EntryDetails",
                column: "AccountingManualId");

            migrationBuilder.CreateIndex(
                name: "IX_EntryDetails_CostCenterId",
                table: "EntryDetails",
                column: "CostCenterId");

            migrationBuilder.CreateIndex(
                name: "IX_EntryDetails_EntryId",
                table: "EntryDetails",
                column: "EntryId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EntryDetails");
        }
    }
}
