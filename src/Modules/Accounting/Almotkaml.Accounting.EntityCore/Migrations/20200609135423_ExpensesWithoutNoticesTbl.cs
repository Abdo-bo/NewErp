using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Metadata;

namespace Almotkaml.Accounting.EntityCore.Migrations
{
    public partial class ExpensesWithoutNoticesTbl : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ExpensesWithoutNoticeId",
                table: "EntryDetails",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "ExpensesWithoutNotices",
                columns: table => new
                {
                    ExpensesWithoutNoticeId = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    BankAccountId = table.Column<int>(nullable: false),
                    Deposits = table.Column<decimal>(type: "decimal(18,3)", nullable: false),
                    Expenses = table.Column<decimal>(type: "decimal(18,3)", nullable: false),
                    Month = table.Column<int>(nullable: false),
                    _CreatedBy = table.Column<int>(nullable: false),
                    _DateCreated = table.Column<DateTime>(nullable: false),
                    _DateModified = table.Column<DateTime>(nullable: false),
                    _ModifiedBy = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExpensesWithoutNotices", x => x.ExpensesWithoutNoticeId);
                    table.ForeignKey(
                        name: "FK_ExpensesWithoutNotices_AccountingManuals_BankAccountId",
                        column: x => x.BankAccountId,
                        principalTable: "AccountingManuals",
                        principalColumn: "AccountingManualId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EntryDetails_ExpensesWithoutNoticeId",
                table: "EntryDetails",
                column: "ExpensesWithoutNoticeId");

            migrationBuilder.CreateIndex(
                name: "IX_ExpensesWithoutNotices_BankAccountId",
                table: "ExpensesWithoutNotices",
                column: "BankAccountId");

            migrationBuilder.AddForeignKey(
                name: "FK_EntryDetails_ExpensesWithoutNotices_ExpensesWithoutNoticeId",
                table: "EntryDetails",
                column: "ExpensesWithoutNoticeId",
                principalTable: "ExpensesWithoutNotices",
                principalColumn: "ExpensesWithoutNoticeId",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EntryDetails_ExpensesWithoutNotices_ExpensesWithoutNoticeId",
                table: "EntryDetails");

            migrationBuilder.DropTable(
                name: "ExpensesWithoutNotices");

            migrationBuilder.DropIndex(
                name: "IX_EntryDetails_ExpensesWithoutNoticeId",
                table: "EntryDetails");

            migrationBuilder.DropColumn(
                name: "ExpensesWithoutNoticeId",
                table: "EntryDetails");
        }
    }
}
