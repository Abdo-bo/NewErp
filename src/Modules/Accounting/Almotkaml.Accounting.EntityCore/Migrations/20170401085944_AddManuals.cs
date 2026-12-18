using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Metadata;

namespace Almotkaml.Accounting.EntityCore.Migrations
{
    public partial class AddManuals : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AccountingManualId",
                table: "Activities",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "AccountingManuals",
                columns: table => new
                {
                    AccountingManualId = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    AccountingLevelId = table.Column<short>(nullable: false),
                    Balance = table.Column<decimal>(nullable: false),
                    DebtOrCredit = table.Column<int>(nullable: false),
                    Name = table.Column<string>(maxLength: 128, nullable: false),
                    Number = table.Column<string>(maxLength: 128, nullable: false),
                    OldNumber = table.Column<string>(maxLength: 128, nullable: true),
                    ParentId = table.Column<int>(nullable: true),
                    Year = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AccountingManuals", x => x.AccountingManualId);
                    table.ForeignKey(
                        name: "FK_AccountingManuals_AccountingLevels_AccountingLevelId",
                        column: x => x.AccountingLevelId,
                        principalTable: "AccountingLevels",
                        principalColumn: "AccountingLevelId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AccountingManuals_AccountingManuals_ParentId",
                        column: x => x.ParentId,
                        principalTable: "AccountingManuals",
                        principalColumn: "AccountingManualId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Activities_AccountingManualId",
                table: "Activities",
                column: "AccountingManualId");

            migrationBuilder.CreateIndex(
                name: "IX_AccountingManuals_AccountingLevelId",
                table: "AccountingManuals",
                column: "AccountingLevelId");

            migrationBuilder.CreateIndex(
                name: "IX_AccountingManuals_ParentId",
                table: "AccountingManuals",
                column: "ParentId");

            migrationBuilder.AddForeignKey(
                name: "FK_Activities_AccountingManuals_AccountingManualId",
                table: "Activities",
                column: "AccountingManualId",
                principalTable: "AccountingManuals",
                principalColumn: "AccountingManualId",
                onDelete: ReferentialAction.SetNull);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Activities_AccountingManuals_AccountingManualId",
                table: "Activities");

            migrationBuilder.DropTable(
                name: "AccountingManuals");

            migrationBuilder.DropIndex(
                name: "IX_Activities_AccountingManualId",
                table: "Activities");

            migrationBuilder.DropColumn(
                name: "AccountingManualId",
                table: "Activities");
        }
    }
}
