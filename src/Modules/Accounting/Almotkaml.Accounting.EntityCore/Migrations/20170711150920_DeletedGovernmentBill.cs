using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Metadata;

namespace Almotkaml.Accounting.EntityCore.Migrations
{
    public partial class DeletedGovernmentBill : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "_DeletedGovernmentBills",
                columns: table => new
                {
                    DeletedGovernmentBillId = table.Column<long>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    AuthorizationId = table.Column<int>(nullable: false),
                    BondNumber = table.Column<long>(nullable: true),
                    CostCenterId = table.Column<int>(nullable: false),
                    CreditAccountId = table.Column<int>(nullable: false),
                    Date = table.Column<DateTime>(nullable: false),
                    DebtAccountId = table.Column<int>(nullable: false),
                    EntryId = table.Column<long>(nullable: true),
                    ExtraCreditAccountId = table.Column<int>(nullable: true),
                    ExtraValue = table.Column<decimal>(nullable: true),
                    FundBook = table.Column<int>(nullable: false),
                    GovernmentBillId = table.Column<long>(nullable: false),
                    IsClosed = table.Column<bool>(nullable: false),
                    IsReconciled = table.Column<bool>(nullable: false),
                    Number = table.Column<long>(nullable: false),
                    PaymentMethod = table.Column<int>(nullable: false),
                    Receiver = table.Column<string>(maxLength: 128, nullable: true),
                    RecordNumber = table.Column<int>(nullable: false),
                    Statement = table.Column<string>(maxLength: 1000, nullable: true),
                    Value = table.Column<decimal>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__DeletedGovernmentBills", x => x.DeletedGovernmentBillId);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "_DeletedGovernmentBills");
        }
    }
}
