using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Metadata;

namespace Almotkaml.Accounting.EntityCore.Migrations
{
    public partial class AssetGroups : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AssetGroups",
                columns: table => new
                {
                    AssetGroupId = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    CreditAccountId = table.Column<int>(nullable: false),
                    DebtAccountId = table.Column<int>(nullable: false),
                    DepreciationRate = table.Column<int>(nullable: false),
                    Name = table.Column<string>(maxLength: 128, nullable: false),
                    _CreatedBy = table.Column<int>(nullable: false),
                    _DateCreated = table.Column<DateTime>(nullable: false),
                    _DateModified = table.Column<DateTime>(nullable: false),
                    _ModifiedBy = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AssetGroups", x => x.AssetGroupId);
                    table.ForeignKey(
                        name: "FK_AssetGroups_AccountingManuals_CreditAccountId",
                        column: x => x.CreditAccountId,
                        principalTable: "AccountingManuals",
                        principalColumn: "AccountingManualId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AssetGroups_AccountingManuals_DebtAccountId",
                        column: x => x.DebtAccountId,
                        principalTable: "AccountingManuals",
                        principalColumn: "AccountingManualId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AssetGroups_CreditAccountId",
                table: "AssetGroups",
                column: "CreditAccountId");

            migrationBuilder.CreateIndex(
                name: "IX_AssetGroups_DebtAccountId",
                table: "AssetGroups",
                column: "DebtAccountId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AssetGroups");
        }
    }
}
