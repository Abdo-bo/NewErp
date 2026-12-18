using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Metadata;

namespace Almotkaml.Accounting.EntityCore.Migrations
{
    public partial class EstimatedBudget : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "EstimatedBudgets",
                columns: table => new
                {
                    EstimatedBudgetId = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Date = table.Column<DateTime>(nullable: false),
                    Title = table.Column<string>(maxLength: 128, nullable: false),
                    _CreatedBy = table.Column<int>(nullable: false),
                    _DateCreated = table.Column<DateTime>(nullable: false),
                    _DateModified = table.Column<DateTime>(nullable: false),
                    _ModifiedBy = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EstimatedBudgets", x => x.EstimatedBudgetId);
                });

            migrationBuilder.CreateTable(
                name: "EstimatedBudgetDetails",
                columns: table => new
                {
                    EstimatedBudgetDetailId = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    EstimatedBudgetId = table.Column<int>(nullable: false),
                    Field1 = table.Column<string>(maxLength: 128, nullable: true),
                    Field10 = table.Column<string>(maxLength: 128, nullable: true),
                    Field2 = table.Column<string>(maxLength: 128, nullable: true),
                    Field3 = table.Column<string>(maxLength: 128, nullable: true),
                    Field4 = table.Column<string>(maxLength: 128, nullable: true),
                    Field5 = table.Column<string>(maxLength: 128, nullable: true),
                    Field6 = table.Column<string>(maxLength: 128, nullable: true),
                    Field7 = table.Column<string>(maxLength: 128, nullable: true),
                    Field8 = table.Column<string>(maxLength: 128, nullable: true),
                    Field9 = table.Column<string>(maxLength: 128, nullable: true),
                    Rule1 = table.Column<bool>(nullable: false),
                    Rule10 = table.Column<bool>(nullable: false),
                    Rule2 = table.Column<bool>(nullable: false),
                    Rule3 = table.Column<bool>(nullable: false),
                    Rule4 = table.Column<bool>(nullable: false),
                    Rule5 = table.Column<bool>(nullable: false),
                    Rule6 = table.Column<bool>(nullable: false),
                    Rule7 = table.Column<bool>(nullable: false),
                    Rule8 = table.Column<bool>(nullable: false),
                    Rule9 = table.Column<bool>(nullable: false),
                    _CreatedBy = table.Column<int>(nullable: false),
                    _DateCreated = table.Column<DateTime>(nullable: false),
                    _DateModified = table.Column<DateTime>(nullable: false),
                    _ModifiedBy = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EstimatedBudgetDetails", x => x.EstimatedBudgetDetailId);
                    table.ForeignKey(
                        name: "FK_EstimatedBudgetDetails_EstimatedBudgets_EstimatedBudgetId",
                        column: x => x.EstimatedBudgetId,
                        principalTable: "EstimatedBudgets",
                        principalColumn: "EstimatedBudgetId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EstimatedBudgetDetails_EstimatedBudgetId",
                table: "EstimatedBudgetDetails",
                column: "EstimatedBudgetId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EstimatedBudgetDetails");

            migrationBuilder.DropTable(
                name: "EstimatedBudgets");
        }
    }
}
