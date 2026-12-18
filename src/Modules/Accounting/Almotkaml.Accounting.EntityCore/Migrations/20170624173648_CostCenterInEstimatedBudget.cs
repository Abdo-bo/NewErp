using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Almotkaml.Accounting.EntityCore.Migrations
{
    public partial class CostCenterInEstimatedBudget : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CostCenterId1",
                table: "EstimatedBudgetDetails",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CostCenterId10",
                table: "EstimatedBudgetDetails",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CostCenterId2",
                table: "EstimatedBudgetDetails",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CostCenterId3",
                table: "EstimatedBudgetDetails",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CostCenterId4",
                table: "EstimatedBudgetDetails",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CostCenterId5",
                table: "EstimatedBudgetDetails",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CostCenterId6",
                table: "EstimatedBudgetDetails",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CostCenterId7",
                table: "EstimatedBudgetDetails",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CostCenterId8",
                table: "EstimatedBudgetDetails",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CostCenterId9",
                table: "EstimatedBudgetDetails",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_EstimatedBudgetDetails_CostCenterId1",
                table: "EstimatedBudgetDetails",
                column: "CostCenterId1");

            migrationBuilder.CreateIndex(
                name: "IX_EstimatedBudgetDetails_CostCenterId10",
                table: "EstimatedBudgetDetails",
                column: "CostCenterId10");

            migrationBuilder.CreateIndex(
                name: "IX_EstimatedBudgetDetails_CostCenterId2",
                table: "EstimatedBudgetDetails",
                column: "CostCenterId2");

            migrationBuilder.CreateIndex(
                name: "IX_EstimatedBudgetDetails_CostCenterId3",
                table: "EstimatedBudgetDetails",
                column: "CostCenterId3");

            migrationBuilder.CreateIndex(
                name: "IX_EstimatedBudgetDetails_CostCenterId4",
                table: "EstimatedBudgetDetails",
                column: "CostCenterId4");

            migrationBuilder.CreateIndex(
                name: "IX_EstimatedBudgetDetails_CostCenterId5",
                table: "EstimatedBudgetDetails",
                column: "CostCenterId5");

            migrationBuilder.CreateIndex(
                name: "IX_EstimatedBudgetDetails_CostCenterId6",
                table: "EstimatedBudgetDetails",
                column: "CostCenterId6");

            migrationBuilder.CreateIndex(
                name: "IX_EstimatedBudgetDetails_CostCenterId7",
                table: "EstimatedBudgetDetails",
                column: "CostCenterId7");

            migrationBuilder.CreateIndex(
                name: "IX_EstimatedBudgetDetails_CostCenterId8",
                table: "EstimatedBudgetDetails",
                column: "CostCenterId8");

            migrationBuilder.CreateIndex(
                name: "IX_EstimatedBudgetDetails_CostCenterId9",
                table: "EstimatedBudgetDetails",
                column: "CostCenterId9");

            migrationBuilder.AddForeignKey(
                name: "FK_EstimatedBudgetDetails_CostCenters_CostCenterId1",
                table: "EstimatedBudgetDetails",
                column: "CostCenterId1",
                principalTable: "CostCenters",
                principalColumn: "CostCenterId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_EstimatedBudgetDetails_CostCenters_CostCenterId10",
                table: "EstimatedBudgetDetails",
                column: "CostCenterId10",
                principalTable: "CostCenters",
                principalColumn: "CostCenterId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_EstimatedBudgetDetails_CostCenters_CostCenterId2",
                table: "EstimatedBudgetDetails",
                column: "CostCenterId2",
                principalTable: "CostCenters",
                principalColumn: "CostCenterId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_EstimatedBudgetDetails_CostCenters_CostCenterId3",
                table: "EstimatedBudgetDetails",
                column: "CostCenterId3",
                principalTable: "CostCenters",
                principalColumn: "CostCenterId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_EstimatedBudgetDetails_CostCenters_CostCenterId4",
                table: "EstimatedBudgetDetails",
                column: "CostCenterId4",
                principalTable: "CostCenters",
                principalColumn: "CostCenterId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_EstimatedBudgetDetails_CostCenters_CostCenterId5",
                table: "EstimatedBudgetDetails",
                column: "CostCenterId5",
                principalTable: "CostCenters",
                principalColumn: "CostCenterId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_EstimatedBudgetDetails_CostCenters_CostCenterId6",
                table: "EstimatedBudgetDetails",
                column: "CostCenterId6",
                principalTable: "CostCenters",
                principalColumn: "CostCenterId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_EstimatedBudgetDetails_CostCenters_CostCenterId7",
                table: "EstimatedBudgetDetails",
                column: "CostCenterId7",
                principalTable: "CostCenters",
                principalColumn: "CostCenterId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_EstimatedBudgetDetails_CostCenters_CostCenterId8",
                table: "EstimatedBudgetDetails",
                column: "CostCenterId8",
                principalTable: "CostCenters",
                principalColumn: "CostCenterId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_EstimatedBudgetDetails_CostCenters_CostCenterId9",
                table: "EstimatedBudgetDetails",
                column: "CostCenterId9",
                principalTable: "CostCenters",
                principalColumn: "CostCenterId",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EstimatedBudgetDetails_CostCenters_CostCenterId1",
                table: "EstimatedBudgetDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_EstimatedBudgetDetails_CostCenters_CostCenterId10",
                table: "EstimatedBudgetDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_EstimatedBudgetDetails_CostCenters_CostCenterId2",
                table: "EstimatedBudgetDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_EstimatedBudgetDetails_CostCenters_CostCenterId3",
                table: "EstimatedBudgetDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_EstimatedBudgetDetails_CostCenters_CostCenterId4",
                table: "EstimatedBudgetDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_EstimatedBudgetDetails_CostCenters_CostCenterId5",
                table: "EstimatedBudgetDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_EstimatedBudgetDetails_CostCenters_CostCenterId6",
                table: "EstimatedBudgetDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_EstimatedBudgetDetails_CostCenters_CostCenterId7",
                table: "EstimatedBudgetDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_EstimatedBudgetDetails_CostCenters_CostCenterId8",
                table: "EstimatedBudgetDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_EstimatedBudgetDetails_CostCenters_CostCenterId9",
                table: "EstimatedBudgetDetails");

            migrationBuilder.DropIndex(
                name: "IX_EstimatedBudgetDetails_CostCenterId1",
                table: "EstimatedBudgetDetails");

            migrationBuilder.DropIndex(
                name: "IX_EstimatedBudgetDetails_CostCenterId10",
                table: "EstimatedBudgetDetails");

            migrationBuilder.DropIndex(
                name: "IX_EstimatedBudgetDetails_CostCenterId2",
                table: "EstimatedBudgetDetails");

            migrationBuilder.DropIndex(
                name: "IX_EstimatedBudgetDetails_CostCenterId3",
                table: "EstimatedBudgetDetails");

            migrationBuilder.DropIndex(
                name: "IX_EstimatedBudgetDetails_CostCenterId4",
                table: "EstimatedBudgetDetails");

            migrationBuilder.DropIndex(
                name: "IX_EstimatedBudgetDetails_CostCenterId5",
                table: "EstimatedBudgetDetails");

            migrationBuilder.DropIndex(
                name: "IX_EstimatedBudgetDetails_CostCenterId6",
                table: "EstimatedBudgetDetails");

            migrationBuilder.DropIndex(
                name: "IX_EstimatedBudgetDetails_CostCenterId7",
                table: "EstimatedBudgetDetails");

            migrationBuilder.DropIndex(
                name: "IX_EstimatedBudgetDetails_CostCenterId8",
                table: "EstimatedBudgetDetails");

            migrationBuilder.DropIndex(
                name: "IX_EstimatedBudgetDetails_CostCenterId9",
                table: "EstimatedBudgetDetails");

            migrationBuilder.DropColumn(
                name: "CostCenterId1",
                table: "EstimatedBudgetDetails");

            migrationBuilder.DropColumn(
                name: "CostCenterId10",
                table: "EstimatedBudgetDetails");

            migrationBuilder.DropColumn(
                name: "CostCenterId2",
                table: "EstimatedBudgetDetails");

            migrationBuilder.DropColumn(
                name: "CostCenterId3",
                table: "EstimatedBudgetDetails");

            migrationBuilder.DropColumn(
                name: "CostCenterId4",
                table: "EstimatedBudgetDetails");

            migrationBuilder.DropColumn(
                name: "CostCenterId5",
                table: "EstimatedBudgetDetails");

            migrationBuilder.DropColumn(
                name: "CostCenterId6",
                table: "EstimatedBudgetDetails");

            migrationBuilder.DropColumn(
                name: "CostCenterId7",
                table: "EstimatedBudgetDetails");

            migrationBuilder.DropColumn(
                name: "CostCenterId8",
                table: "EstimatedBudgetDetails");

            migrationBuilder.DropColumn(
                name: "CostCenterId9",
                table: "EstimatedBudgetDetails");
        }
    }
}
