using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Metadata;

namespace Almotkaml.HR.EntityCore.Migrations
{
    public partial class AddTblGovernmentBillSalary : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "GovernmentBillSalaries",
                columns: table => new
                {
                    GovernmentBillSalaryId = table.Column<long>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    AdminApproval = table.Column<int>(nullable: false),
                    AuthorizationId = table.Column<int>(nullable: true),
                    BillNumberAsString = table.Column<string>(nullable: true),
                    BondDate = table.Column<DateTime>(nullable: true),
                    BondNumber = table.Column<long>(nullable: true),
                    CostCenterId = table.Column<int>(nullable: false),
                    CreditAccountId = table.Column<int>(nullable: false),
                    Date = table.Column<DateTime>(nullable: false),
                    DebtAccountId = table.Column<int>(nullable: false),
                    DebtAccountIsReconciled = table.Column<bool>(nullable: false),
                    DebtBondNumber = table.Column<string>(nullable: true),
                    Deport = table.Column<bool>(nullable: false),
                    EntryId = table.Column<long>(nullable: true),
                    Exchangee_Rate = table.Column<decimal>(nullable: false),
                    ExtraDebtAccountId = table.Column<int>(nullable: true),
                    ExtraValue = table.Column<decimal>(nullable: true),
                    FundBook = table.Column<int>(nullable: false),
                    FundBookAsString = table.Column<string>(nullable: true),
                    IsClosed = table.Column<bool>(nullable: false),
                    IsReconciled = table.Column<bool>(nullable: false),
                    Number = table.Column<long>(nullable: false),
                    PaymentMethod = table.Column<int>(nullable: false),
                    Receiver = table.Column<string>(nullable: true),
                    RecordNumber = table.Column<int>(nullable: false),
                    ReferencesApproval = table.Column<int>(nullable: false),
                    RejectedReason = table.Column<string>(nullable: true),
                    StampTax = table.Column<decimal>(nullable: true),
                    StampTaxAccountId = table.Column<int>(nullable: true),
                    Statement = table.Column<string>(nullable: true),
                    TreasuryApproval = table.Column<int>(nullable: false),
                    Value = table.Column<decimal>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GovernmentBillSalaries", x => x.GovernmentBillSalaryId);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "GovernmentBillSalaries");
        }
    }
}
