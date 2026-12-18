using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Metadata;

namespace Almotkaml.Accounting.EntityCore.Migrations
{
    public partial class AddDeletedBills : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "_DeletedBillBonds",
                columns: table => new
                {
                    DeletedBillBondId = table.Column<long>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    BillBondId = table.Column<long>(nullable: false),
                    BondNumber = table.Column<string>(maxLength: 128, nullable: true),
                    Date = table.Column<DateTime>(nullable: false),
                    EntryId = table.Column<long>(nullable: true),
                    IsClosed = table.Column<bool>(nullable: false),
                    IsReconciled = table.Column<bool>(nullable: false),
                    Number = table.Column<long>(nullable: false),
                    Receiver = table.Column<string>(maxLength: 128, nullable: true),
                    ToAccountingManualId = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__DeletedBillBonds", x => x.DeletedBillBondId);
                });

            migrationBuilder.CreateTable(
                name: "_DeletedBillBondDetails",
                columns: table => new
                {
                    DeletedBillBondDetailId = table.Column<long>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    AuthorizationNumber = table.Column<string>(maxLength: 128, nullable: true),
                    BillBondDetailId = table.Column<long>(nullable: false),
                    BillBondId = table.Column<long>(nullable: false),
                    CostCenterId = table.Column<int>(nullable: false),
                    DocumentNumber = table.Column<string>(maxLength: 128, nullable: true),
                    ExchangeRate = table.Column<decimal>(nullable: false),
                    FromAccountingManualId = table.Column<int>(nullable: false),
                    Notes = table.Column<string>(maxLength: 1000, nullable: true),
                    Value = table.Column<decimal>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__DeletedBillBondDetails", x => x.DeletedBillBondDetailId);
                });

            migrationBuilder.CreateTable(
                name: "_DeletedBillCashes",
                columns: table => new
                {
                    DeletedBillCashId = table.Column<long>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    BillCashId = table.Column<long>(nullable: false),
                    Date = table.Column<DateTime>(nullable: false),
                    EntryId = table.Column<long>(nullable: true),
                    IsClosed = table.Column<bool>(nullable: false),
                    Number = table.Column<long>(nullable: false),
                    Receiver = table.Column<string>(maxLength: 128, nullable: true),
                    ToAccountingManualId = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__DeletedBillCashes", x => x.DeletedBillCashId);
                });

            migrationBuilder.CreateTable(
                name: "_DeletedBillCashDetails",
                columns: table => new
                {
                    DeletedBillCashDetailId = table.Column<long>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    AuthorizationNumber = table.Column<string>(maxLength: 128, nullable: true),
                    BillCashDetailId = table.Column<long>(nullable: false),
                    BillCashId = table.Column<long>(nullable: false),
                    CostCenterId = table.Column<int>(nullable: false),
                    DocumentNumber = table.Column<string>(maxLength: 128, nullable: true),
                    ExchangeRate = table.Column<decimal>(nullable: false),
                    FromAccountingManualId = table.Column<int>(nullable: false),
                    Notes = table.Column<string>(maxLength: 1000, nullable: true),
                    Value = table.Column<decimal>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__DeletedBillCashDetails", x => x.DeletedBillCashDetailId);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "_DeletedBillBonds");

            migrationBuilder.DropTable(
                name: "_DeletedBillBondDetails");

            migrationBuilder.DropTable(
                name: "_DeletedBillCashes");

            migrationBuilder.DropTable(
                name: "_DeletedBillCashDetails");
        }
    }
}
