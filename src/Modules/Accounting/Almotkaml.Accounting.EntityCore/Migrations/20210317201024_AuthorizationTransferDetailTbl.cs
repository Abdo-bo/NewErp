using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Metadata;

namespace Almotkaml.Accounting.EntityCore.Migrations
{
    public partial class AuthorizationTransferDetailTbl : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<decimal>(
                name: "Value",
                table: "AuthorizationTransfers",
                type: "decimal(18,3)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,3)");

            migrationBuilder.AlterColumn<int>(
                name: "BaseAuthorizationId",
                table: "AuthorizationTransfers",
                nullable: true,
                oldClrType: typeof(int));

            migrationBuilder.AlterColumn<int>(
                name: "AuthorizationDetailToId",
                table: "AuthorizationTransfers",
                nullable: true,
                oldClrType: typeof(int));

            migrationBuilder.AlterColumn<int>(
                name: "AuthorizationDetailFromId",
                table: "AuthorizationTransfers",
                nullable: true,
                oldClrType: typeof(int));

            migrationBuilder.CreateTable(
                name: "AuthorizationTransferDetail",
                columns: table => new
                {
                    AuthorizationTransferDetailId = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    AuthorizationDetailFromId = table.Column<int>(nullable: false),
                    AuthorizationDetailToId = table.Column<int>(nullable: false),
                    AuthorizationTransferId = table.Column<int>(nullable: false),
                    BaseAuthorizationId = table.Column<int>(nullable: false),
                    Value = table.Column<decimal>(type: "decimal(18,3)", nullable: false),
                    _CreatedBy = table.Column<int>(nullable: false),
                    _DateCreated = table.Column<DateTime>(nullable: false),
                    _DateModified = table.Column<DateTime>(nullable: false),
                    _ModifiedBy = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AuthorizationTransferDetail", x => x.AuthorizationTransferDetailId);
                    table.ForeignKey(
                        name: "FK_AuthorizationTransferDetail_AuthorizationDetails_AuthorizationDetailFromId",
                        column: x => x.AuthorizationDetailFromId,
                        principalTable: "AuthorizationDetails",
                        principalColumn: "AuthorizationDetailId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AuthorizationTransferDetail_AuthorizationDetails_AuthorizationDetailToId",
                        column: x => x.AuthorizationDetailToId,
                        principalTable: "AuthorizationDetails",
                        principalColumn: "AuthorizationDetailId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AuthorizationTransferDetail_AuthorizationTransfers_AuthorizationTransferId",
                        column: x => x.AuthorizationTransferId,
                        principalTable: "AuthorizationTransfers",
                        principalColumn: "AuthorizationTransferId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AuthorizationTransferDetail_BaseAuthorizations_BaseAuthorizationId",
                        column: x => x.BaseAuthorizationId,
                        principalTable: "BaseAuthorizations",
                        principalColumn: "BaseAuthorizationId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AuthorizationTransferDetail_AuthorizationDetailFromId",
                table: "AuthorizationTransferDetail",
                column: "AuthorizationDetailFromId");

            migrationBuilder.CreateIndex(
                name: "IX_AuthorizationTransferDetail_AuthorizationDetailToId",
                table: "AuthorizationTransferDetail",
                column: "AuthorizationDetailToId");

            migrationBuilder.CreateIndex(
                name: "IX_AuthorizationTransferDetail_AuthorizationTransferId",
                table: "AuthorizationTransferDetail",
                column: "AuthorizationTransferId");

            migrationBuilder.CreateIndex(
                name: "IX_AuthorizationTransferDetail_BaseAuthorizationId",
                table: "AuthorizationTransferDetail",
                column: "BaseAuthorizationId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AuthorizationTransferDetail");

            migrationBuilder.AlterColumn<decimal>(
                name: "Value",
                table: "AuthorizationTransfers",
                type: "decimal(18,3)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,3)",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "BaseAuthorizationId",
                table: "AuthorizationTransfers",
                nullable: false,
                oldClrType: typeof(int),
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "AuthorizationDetailToId",
                table: "AuthorizationTransfers",
                nullable: false,
                oldClrType: typeof(int),
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "AuthorizationDetailFromId",
                table: "AuthorizationTransfers",
                nullable: false,
                oldClrType: typeof(int),
                oldNullable: true);
        }
    }
}
