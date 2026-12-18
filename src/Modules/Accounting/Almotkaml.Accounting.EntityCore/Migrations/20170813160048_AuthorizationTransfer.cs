using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Metadata;

namespace Almotkaml.Accounting.EntityCore.Migrations
{
    public partial class AuthorizationTransfer : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AuthorizationTransfers",
                columns: table => new
                {
                    AuthorizationTransferId = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    AuthorizationDetailFromId = table.Column<int>(nullable: false),
                    AuthorizationDetailToId = table.Column<int>(nullable: false),
                    BaseAuthorizationId = table.Column<int>(nullable: false),
                    Date = table.Column<DateTime>(nullable: false),
                    Number = table.Column<int>(nullable: false),
                    Statement = table.Column<string>(maxLength: 1000, nullable: false),
                    Value = table.Column<decimal>(type: "decimal(18,3)", nullable: false),
                    _CreatedBy = table.Column<int>(nullable: false),
                    _DateCreated = table.Column<DateTime>(nullable: false),
                    _DateModified = table.Column<DateTime>(nullable: false),
                    _ModifiedBy = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AuthorizationTransfers", x => x.AuthorizationTransferId);
                    table.ForeignKey(
                        name: "FK_AuthorizationTransfers_AuthorizationDetails_AuthorizationDetailFromId",
                        column: x => x.AuthorizationDetailFromId,
                        principalTable: "AuthorizationDetails",
                        principalColumn: "AuthorizationDetailId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AuthorizationTransfers_AuthorizationDetails_AuthorizationDetailToId",
                        column: x => x.AuthorizationDetailToId,
                        principalTable: "AuthorizationDetails",
                        principalColumn: "AuthorizationDetailId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AuthorizationTransfers_BaseAuthorizations_BaseAuthorizationId",
                        column: x => x.BaseAuthorizationId,
                        principalTable: "BaseAuthorizations",
                        principalColumn: "BaseAuthorizationId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AuthorizationTransfers_AuthorizationDetailFromId",
                table: "AuthorizationTransfers",
                column: "AuthorizationDetailFromId");

            migrationBuilder.CreateIndex(
                name: "IX_AuthorizationTransfers_AuthorizationDetailToId",
                table: "AuthorizationTransfers",
                column: "AuthorizationDetailToId");

            migrationBuilder.CreateIndex(
                name: "IX_AuthorizationTransfers_BaseAuthorizationId",
                table: "AuthorizationTransfers",
                column: "BaseAuthorizationId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AuthorizationTransfers");
        }
    }
}
