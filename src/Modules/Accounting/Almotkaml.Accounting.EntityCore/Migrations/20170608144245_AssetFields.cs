using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Almotkaml.Accounting.EntityCore.Migrations
{
    public partial class AssetFields : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AssetFields",
                columns: table => new
                {
                    AssetId = table.Column<int>(nullable: false),
                    AssetGroupFieldId = table.Column<int>(nullable: false),
                    Value = table.Column<string>(maxLength: 1000, nullable: true),
                    _CreatedBy = table.Column<int>(nullable: false),
                    _DateCreated = table.Column<DateTime>(nullable: false),
                    _DateModified = table.Column<DateTime>(nullable: false),
                    _ModifiedBy = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AssetFields", x => new { x.AssetId, x.AssetGroupFieldId });
                    table.ForeignKey(
                        name: "FK_AssetFields_AssetGroupFields_AssetGroupFieldId",
                        column: x => x.AssetGroupFieldId,
                        principalTable: "AssetGroupFields",
                        principalColumn: "AssetGroupFieldId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AssetFields_Assets_AssetId",
                        column: x => x.AssetId,
                        principalTable: "Assets",
                        principalColumn: "AssetId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AssetFields_AssetGroupFieldId",
                table: "AssetFields",
                column: "AssetGroupFieldId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AssetFields");
        }
    }
}
