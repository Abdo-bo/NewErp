using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Metadata;

namespace Almotkaml.Accounting.EntityCore.Migrations
{
    public partial class RemoveAuthorizationTransaction : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AuthorizationTransactionDetails");

            migrationBuilder.DropTable(
                name: "AuthorizationTransactions");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AuthorizationTransactions",
                columns: table => new
                {
                    AuthorizationTransactionId = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    AuthorizationId = table.Column<int>(nullable: false),
                    Date = table.Column<DateTime>(nullable: false),
                    IsConfirmed = table.Column<bool>(nullable: false),
                    Number = table.Column<int>(nullable: true),
                    Statement = table.Column<string>(maxLength: 1000, nullable: false),
                    _CreatedBy = table.Column<int>(nullable: false),
                    _DateCreated = table.Column<DateTime>(nullable: false),
                    _DateModified = table.Column<DateTime>(nullable: false),
                    _ModifiedBy = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AuthorizationTransactions", x => x.AuthorizationTransactionId);
                    table.ForeignKey(
                        name: "FK_AuthorizationTransactions_Authorizations_AuthorizationId",
                        column: x => x.AuthorizationId,
                        principalTable: "Authorizations",
                        principalColumn: "AuthorizationId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AuthorizationTransactionDetails",
                columns: table => new
                {
                    AuthorizationTransactionDetailId = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    AuthorizationDetailId = table.Column<int>(nullable: false),
                    AuthorizationTransactionId = table.Column<int>(nullable: false),
                    Credit = table.Column<decimal>(type: "decimal(18,3)", nullable: false),
                    Debt = table.Column<decimal>(type: "decimal(18,3)", nullable: false),
                    Note = table.Column<string>(maxLength: 1000, nullable: true),
                    _CreatedBy = table.Column<int>(nullable: false),
                    _DateCreated = table.Column<DateTime>(nullable: false),
                    _DateModified = table.Column<DateTime>(nullable: false),
                    _ModifiedBy = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AuthorizationTransactionDetails", x => x.AuthorizationTransactionDetailId);
                    table.ForeignKey(
                        name: "FK_AuthorizationTransactionDetails_AuthorizationDetails_AuthorizationDetailId",
                        column: x => x.AuthorizationDetailId,
                        principalTable: "AuthorizationDetails",
                        principalColumn: "AuthorizationDetailId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AuthorizationTransactionDetails_AuthorizationTransactions_AuthorizationTransactionId",
                        column: x => x.AuthorizationTransactionId,
                        principalTable: "AuthorizationTransactions",
                        principalColumn: "AuthorizationTransactionId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AuthorizationTransactions_AuthorizationId",
                table: "AuthorizationTransactions",
                column: "AuthorizationId");

            migrationBuilder.CreateIndex(
                name: "IX_AuthorizationTransactionDetails_AuthorizationDetailId",
                table: "AuthorizationTransactionDetails",
                column: "AuthorizationDetailId");

            migrationBuilder.CreateIndex(
                name: "IX_AuthorizationTransactionDetails_AuthorizationTransactionId",
                table: "AuthorizationTransactionDetails",
                column: "AuthorizationTransactionId");
        }
    }
}
