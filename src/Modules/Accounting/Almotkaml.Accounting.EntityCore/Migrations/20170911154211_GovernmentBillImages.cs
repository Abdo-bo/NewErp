using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Metadata;

namespace Almotkaml.Accounting.EntityCore.Migrations
{
    public partial class GovernmentBillImages : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "GovernmentBillImages",
                columns: table => new
                {
                    GovernmentBillImageId = table.Column<long>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    GovernmentBillId = table.Column<long>(nullable: false),
                    Image = table.Column<byte[]>(nullable: false),
                    _CreatedBy = table.Column<int>(nullable: false),
                    _DateCreated = table.Column<DateTime>(nullable: false),
                    _DateModified = table.Column<DateTime>(nullable: false),
                    _ModifiedBy = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GovernmentBillImages", x => x.GovernmentBillImageId);
                    table.ForeignKey(
                        name: "FK_GovernmentBillImages_GovernmentBills_GovernmentBillId",
                        column: x => x.GovernmentBillId,
                        principalTable: "GovernmentBills",
                        principalColumn: "GovernmentBillId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "GovernmentCustodyImages",
                columns: table => new
                {
                    GovernmentCustodyImageId = table.Column<long>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    GovernmentCustodyId = table.Column<long>(nullable: false),
                    Image = table.Column<byte[]>(nullable: false),
                    _CreatedBy = table.Column<int>(nullable: false),
                    _DateCreated = table.Column<DateTime>(nullable: false),
                    _DateModified = table.Column<DateTime>(nullable: false),
                    _ModifiedBy = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GovernmentCustodyImages", x => x.GovernmentCustodyImageId);
                    table.ForeignKey(
                        name: "FK_GovernmentCustodyImages_GovernmentCustodies_GovernmentCustodyId",
                        column: x => x.GovernmentCustodyId,
                        principalTable: "GovernmentCustodies",
                        principalColumn: "GovernmentCustodyId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_GovernmentBillImages_GovernmentBillId",
                table: "GovernmentBillImages",
                column: "GovernmentBillId");

            migrationBuilder.CreateIndex(
                name: "IX_GovernmentCustodyImages_GovernmentCustodyId",
                table: "GovernmentCustodyImages",
                column: "GovernmentCustodyId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "GovernmentBillImages");

            migrationBuilder.DropTable(
                name: "GovernmentCustodyImages");
        }
    }
}
