using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Metadata;

namespace Almotkaml.Accounting.EntityCore.Migrations
{
    public partial class DeletedGovernmentCustody : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "_DeletedGovernmentCustodies",
                columns: table => new
                {
                    DeletedGovernmentCustodyId = table.Column<long>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    BondNumber = table.Column<long>(nullable: true),
                    CostCenterId = table.Column<int>(nullable: false),
                    CreditAccountId = table.Column<int>(nullable: true),
                    CustodyAccountId = table.Column<int>(nullable: false),
                    Date = table.Column<DateTime>(nullable: false),
                    EntryId = table.Column<long>(nullable: true),
                    FundBook = table.Column<int>(nullable: true),
                    GovernmentCustodyId = table.Column<long>(nullable: false),
                    IsClosed = table.Column<bool>(nullable: false),
                    IsReconciled = table.Column<bool>(nullable: false),
                    Number = table.Column<long>(nullable: false),
                    PaymentMethod = table.Column<int>(nullable: true),
                    Receiver = table.Column<string>(maxLength: 128, nullable: true),
                    RecordNumber = table.Column<int>(nullable: false),
                    Statement = table.Column<string>(maxLength: 1000, nullable: true),
                    Type = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__DeletedGovernmentCustodies", x => x.DeletedGovernmentCustodyId);
                });

            migrationBuilder.CreateTable(
                name: "_DeletedGovernmentCustodyDetails",
                columns: table => new
                {
                    DeletedGovernmentCustodyDetailId = table.Column<long>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    AuthorizationId = table.Column<int>(nullable: true),
                    DebtAccountId = table.Column<int>(nullable: false),
                    GovernmentCustodyDetailId = table.Column<long>(nullable: false),
                    GovernmentCustodyId = table.Column<long>(nullable: false),
                    IsReconciled = table.Column<bool>(nullable: false),
                    Note = table.Column<string>(maxLength: 128, nullable: true),
                    Value = table.Column<decimal>(type: "decimal(18,3)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__DeletedGovernmentCustodyDetails", x => x.DeletedGovernmentCustodyDetailId);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "_DeletedGovernmentCustodies");

            migrationBuilder.DropTable(
                name: "_DeletedGovernmentCustodyDetails");
        }
    }
}
