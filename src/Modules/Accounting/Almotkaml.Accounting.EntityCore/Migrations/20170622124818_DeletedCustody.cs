using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Metadata;

namespace Almotkaml.Accounting.EntityCore.Migrations
{
    public partial class DeletedCustody : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "_DeletedCustodies",
                columns: table => new
                {
                    DeletedCustodyId = table.Column<long>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    CustodyId = table.Column<long>(nullable: false),
                    Date = table.Column<DateTime>(nullable: false),
                    EntryId = table.Column<long>(nullable: true),
                    IsClosed = table.Column<bool>(nullable: false),
                    Number = table.Column<long>(nullable: false),
                    Receiver = table.Column<string>(maxLength: 128, nullable: true),
                    RelatedToAccountId = table.Column<int>(nullable: true),
                    ToAccountingManualId = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__DeletedCustodies", x => x.DeletedCustodyId);
                });

            migrationBuilder.CreateTable(
                name: "_DeletedCustodyDetails",
                columns: table => new
                {
                    DeletedCustodyDetailId = table.Column<long>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    AuthorizationNumber = table.Column<string>(maxLength: 128, nullable: true),
                    CostCenterId = table.Column<int>(nullable: false),
                    CustodyDetailId = table.Column<long>(nullable: false),
                    CustodyId = table.Column<long>(nullable: false),
                    DocumentNumber = table.Column<string>(maxLength: 128, nullable: true),
                    ExchangeRate = table.Column<decimal>(type: "decimal(18,3)", nullable: false),
                    FromAccountingManualId = table.Column<int>(nullable: false),
                    Notes = table.Column<string>(maxLength: 128, nullable: true),
                    Value = table.Column<decimal>(type: "decimal(18,3)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__DeletedCustodyDetails", x => x.DeletedCustodyDetailId);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "_DeletedCustodies");

            migrationBuilder.DropTable(
                name: "_DeletedCustodyDetails");
        }
    }
}
