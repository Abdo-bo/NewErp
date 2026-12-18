using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Metadata;

namespace Almotkaml.Accounting.EntityCore.Migrations
{
    public partial class Authorizations : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Authorizations",
                columns: table => new
                {
                    AuthorizationId = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    BaseAuthorizationId = table.Column<int>(nullable: false),
                    MonthFrom = table.Column<int>(nullable: false),
                    MonthTo = table.Column<int>(nullable: false),
                    Number = table.Column<string>(maxLength: 128, nullable: false),
                    _CreatedBy = table.Column<int>(nullable: false),
                    _DateCreated = table.Column<DateTime>(nullable: false),
                    _DateModified = table.Column<DateTime>(nullable: false),
                    _ModifiedBy = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Authorizations", x => x.AuthorizationId);
                    table.ForeignKey(
                        name: "FK_Authorizations_BaseAuthorizations_BaseAuthorizationId",
                        column: x => x.BaseAuthorizationId,
                        principalTable: "BaseAuthorizations",
                        principalColumn: "BaseAuthorizationId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AuthorizationDetails",
                columns: table => new
                {
                    AuthorizationDetailId = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    AuthorizationId = table.Column<int>(nullable: false),
                    BaseAuthorizationDetailId = table.Column<int>(nullable: false),
                    Value = table.Column<decimal>(type: "decimal(18,3)", nullable: false),
                    _CreatedBy = table.Column<int>(nullable: false),
                    _DateCreated = table.Column<DateTime>(nullable: false),
                    _DateModified = table.Column<DateTime>(nullable: false),
                    _ModifiedBy = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AuthorizationDetails", x => x.AuthorizationDetailId);
                    table.ForeignKey(
                        name: "FK_AuthorizationDetails_Authorizations_AuthorizationId",
                        column: x => x.AuthorizationId,
                        principalTable: "Authorizations",
                        principalColumn: "AuthorizationId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AuthorizationDetails_BaseAuthorizationDetails_BaseAuthorizationDetailId",
                        column: x => x.BaseAuthorizationDetailId,
                        principalTable: "BaseAuthorizationDetails",
                        principalColumn: "BaseAuthorizationDetailId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_GovernmentBills_AuthorizationId",
                table: "GovernmentBills",
                column: "AuthorizationId");

            migrationBuilder.CreateIndex(
                name: "IX_Authorizations_BaseAuthorizationId",
                table: "Authorizations",
                column: "BaseAuthorizationId");

            migrationBuilder.CreateIndex(
                name: "IX_AuthorizationDetails_AuthorizationId",
                table: "AuthorizationDetails",
                column: "AuthorizationId");

            migrationBuilder.CreateIndex(
                name: "IX_AuthorizationDetails_BaseAuthorizationDetailId",
                table: "AuthorizationDetails",
                column: "BaseAuthorizationDetailId");

            migrationBuilder.AddForeignKey(
                name: "FK_GovernmentBills_Authorizations_AuthorizationId",
                table: "GovernmentBills",
                column: "AuthorizationId",
                principalTable: "Authorizations",
                principalColumn: "AuthorizationId",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_GovernmentBills_Authorizations_AuthorizationId",
                table: "GovernmentBills");

            migrationBuilder.DropTable(
                name: "AuthorizationDetails");

            migrationBuilder.DropTable(
                name: "Authorizations");

            migrationBuilder.DropIndex(
                name: "IX_GovernmentBills_AuthorizationId",
                table: "GovernmentBills");
        }
    }
}
