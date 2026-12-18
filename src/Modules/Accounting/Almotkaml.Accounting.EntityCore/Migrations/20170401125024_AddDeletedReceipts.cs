using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Metadata;

namespace Almotkaml.Accounting.EntityCore.Migrations
{
    public partial class AddDeletedReceipts : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "_DeletedReceiptBonds",
                columns: table => new
                {
                    DeletedReceiptBondId = table.Column<long>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    BondNumber = table.Column<string>(maxLength: 128, nullable: true),
                    Date = table.Column<DateTime>(nullable: false),
                    EntryId = table.Column<long>(nullable: true),
                    FromAccountingManualId = table.Column<int>(nullable: false),
                    IsClosed = table.Column<bool>(nullable: false),
                    IsReconciled = table.Column<bool>(nullable: false),
                    Number = table.Column<long>(nullable: false),
                    ReceiptBondId = table.Column<long>(nullable: false),
                    Receiver = table.Column<string>(maxLength: 128, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__DeletedReceiptBonds", x => x.DeletedReceiptBondId);
                });

            migrationBuilder.CreateTable(
                name: "_DeletedReceiptBondDetails",
                columns: table => new
                {
                    DeletedReceiptBondDetailId = table.Column<long>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    AuthorizationNumber = table.Column<string>(maxLength: 128, nullable: true),
                    CostCenterId = table.Column<int>(nullable: false),
                    DocumentNumber = table.Column<string>(maxLength: 128, nullable: true),
                    ExchangeRate = table.Column<decimal>(nullable: false),
                    Notes = table.Column<string>(maxLength: 1000, nullable: true),
                    ReceiptBondDetailId = table.Column<long>(nullable: false),
                    ReceiptBondId = table.Column<long>(nullable: false),
                    ToAccountingManualId = table.Column<int>(nullable: false),
                    Value = table.Column<decimal>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__DeletedReceiptBondDetails", x => x.DeletedReceiptBondDetailId);
                });

            migrationBuilder.CreateTable(
                name: "_DeletedReceiptCashes",
                columns: table => new
                {
                    DeletedReceiptCashId = table.Column<long>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Date = table.Column<DateTime>(nullable: false),
                    EntryId = table.Column<long>(nullable: true),
                    FromAccountingManualId = table.Column<int>(nullable: false),
                    IsClosed = table.Column<bool>(nullable: false),
                    Number = table.Column<long>(nullable: false),
                    ReceiptCashId = table.Column<long>(nullable: false),
                    Receiver = table.Column<string>(maxLength: 128, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__DeletedReceiptCashes", x => x.DeletedReceiptCashId);
                });

            migrationBuilder.CreateTable(
                name: "_DeletedReceiptCashDetails",
                columns: table => new
                {
                    DeletedReceiptCashDetailId = table.Column<long>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    AuthorizationNumber = table.Column<string>(maxLength: 128, nullable: true),
                    CostCenterId = table.Column<int>(nullable: false),
                    DocumentNumber = table.Column<string>(maxLength: 128, nullable: true),
                    ExchangeRate = table.Column<decimal>(nullable: false),
                    Notes = table.Column<string>(maxLength: 1000, nullable: true),
                    ReceiptCashDetailId = table.Column<long>(nullable: false),
                    ReceiptCashId = table.Column<long>(nullable: false),
                    ToAccountingManualId = table.Column<int>(nullable: false),
                    Value = table.Column<decimal>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__DeletedReceiptCashDetails", x => x.DeletedReceiptCashDetailId);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "_DeletedReceiptBonds");

            migrationBuilder.DropTable(
                name: "_DeletedReceiptBondDetails");

            migrationBuilder.DropTable(
                name: "_DeletedReceiptCashes");

            migrationBuilder.DropTable(
                name: "_DeletedReceiptCashDetails");
        }
    }
}
