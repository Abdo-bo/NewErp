using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Metadata;

namespace Almotkaml.Accounting.EntityCore.Migrations
{
    public partial class BaseAuthorizations : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BaseAuthorizations",
                columns: table => new
                {
                    BaseAuthorizationId = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    BaseAccountId = table.Column<int>(nullable: false),
                    Year = table.Column<int>(nullable: false),
                    _CreatedBy = table.Column<int>(nullable: false),
                    _DateCreated = table.Column<DateTime>(nullable: false),
                    _DateModified = table.Column<DateTime>(nullable: false),
                    _ModifiedBy = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BaseAuthorizations", x => x.BaseAuthorizationId);
                    table.ForeignKey(
                        name: "FK_BaseAuthorizations_AccountingManuals_BaseAccountId",
                        column: x => x.BaseAccountId,
                        principalTable: "AccountingManuals",
                        principalColumn: "AccountingManualId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "BaseAuthorizationDetails",
                columns: table => new
                {
                    BaseAuthorizationDetailId = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    AccountId = table.Column<int>(nullable: false),
                    BaseAuthorizationId = table.Column<int>(nullable: false),
                    Value = table.Column<decimal>(type: "decimal(18,3)", nullable: false),
                    _CreatedBy = table.Column<int>(nullable: false),
                    _DateCreated = table.Column<DateTime>(nullable: false),
                    _DateModified = table.Column<DateTime>(nullable: false),
                    _ModifiedBy = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BaseAuthorizationDetails", x => x.BaseAuthorizationDetailId);
                    table.ForeignKey(
                        name: "FK_BaseAuthorizationDetails_AccountingManuals_AccountId",
                        column: x => x.AccountId,
                        principalTable: "AccountingManuals",
                        principalColumn: "AccountingManualId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BaseAuthorizationDetails_BaseAuthorizations_BaseAuthorizationId",
                        column: x => x.BaseAuthorizationId,
                        principalTable: "BaseAuthorizations",
                        principalColumn: "BaseAuthorizationId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_BaseAuthorizations_BaseAccountId",
                table: "BaseAuthorizations",
                column: "BaseAccountId");

            migrationBuilder.CreateIndex(
                name: "IX_BaseAuthorizationDetails_AccountId",
                table: "BaseAuthorizationDetails",
                column: "AccountId");

            migrationBuilder.CreateIndex(
                name: "IX_BaseAuthorizationDetails_BaseAuthorizationId",
                table: "BaseAuthorizationDetails",
                column: "BaseAuthorizationId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BaseAuthorizationDetails");

            migrationBuilder.DropTable(
                name: "BaseAuthorizations");
        }
    }
}
