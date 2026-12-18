using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Metadata;

namespace Almotkaml.Accounting.EntityCore.Migrations
{
    public partial class AddDeletedEntries : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "_DeletedEntries",
                columns: table => new
                {
                    DeletedEntryId = table.Column<long>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Date = table.Column<DateTime>(nullable: false),
                    Description = table.Column<string>(maxLength: 1000, nullable: true),
                    EntryId = table.Column<long>(nullable: false),
                    IsDeported = table.Column<bool>(nullable: false),
                    Number = table.Column<int>(nullable: false),
                    Type = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__DeletedEntries", x => x.DeletedEntryId);
                });

            migrationBuilder.CreateTable(
                name: "_DeletedEntryDetails",
                columns: table => new
                {
                    DeletedEntryDetailId = table.Column<long>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    AccountingManualId = table.Column<int>(nullable: false),
                    CostCenterId = table.Column<int>(nullable: true),
                    CostCenterName = table.Column<string>(maxLength: 128, nullable: true),
                    Credit = table.Column<decimal>(nullable: false),
                    Debt = table.Column<decimal>(nullable: false),
                    DocumentNumber = table.Column<string>(maxLength: 128, nullable: true),
                    EntryDetailId = table.Column<long>(nullable: false),
                    EntryId = table.Column<long>(nullable: false),
                    Notes = table.Column<string>(maxLength: 1000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__DeletedEntryDetails", x => x.DeletedEntryDetailId);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "_DeletedEntries");

            migrationBuilder.DropTable(
                name: "_DeletedEntryDetails");
        }
    }
}
