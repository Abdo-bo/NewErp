using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Metadata;

namespace Almotkaml.Accounting.EntityCore.Migrations
{
    public partial class addCansledBoundTemp : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Note",
                table: "GovernmentCustodies",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Note",
                table: "CanceledBondes",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "CanceledBondesTemp",
                columns: table => new
                {
                    CanceledBondesId = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    AccountingManualId = table.Column<int>(nullable: false),
                    Aprovel = table.Column<bool>(nullable: false),
                    BondNumber = table.Column<string>(nullable: true),
                    CreateBy = table.Column<int>(nullable: false),
                    Date = table.Column<DateTime>(nullable: false),
                    DateCreated = table.Column<DateTime>(nullable: false),
                    Note = table.Column<string>(nullable: true),
                    ReasonForCancel = table.Column<string>(nullable: true),
                    Receiver = table.Column<string>(nullable: true),
                    Value = table.Column<decimal>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CanceledBondesTemp", x => x.CanceledBondesId);
                    table.ForeignKey(
                        name: "FK_CanceledBondesTemp_AccountingManuals_AccountingManualId",
                        column: x => x.AccountingManualId,
                        principalTable: "AccountingManuals",
                        principalColumn: "AccountingManualId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CanceledBondesTemp_AccountingManualId",
                table: "CanceledBondesTemp",
                column: "AccountingManualId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CanceledBondesTemp");

            migrationBuilder.DropColumn(
                name: "Note",
                table: "GovernmentCustodies");

            migrationBuilder.DropColumn(
                name: "Note",
                table: "CanceledBondes");
        }
    }
}
