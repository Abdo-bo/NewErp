using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Almotkaml.HR.EntityCore.Migrations
{
    public partial class EditJobInfo2 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CenterId",
                table: "JobInfos",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DepartmentId",
                table: "JobInfos",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DivisionId",
                table: "JobInfos",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_JobInfos_CenterId",
                table: "JobInfos",
                column: "CenterId");

            migrationBuilder.CreateIndex(
                name: "IX_JobInfos_DepartmentId",
                table: "JobInfos",
                column: "DepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_JobInfos_DivisionId",
                table: "JobInfos",
                column: "DivisionId");

            migrationBuilder.AddForeignKey(
                name: "FK_JobInfos_Centers_CenterId",
                table: "JobInfos",
                column: "CenterId",
                principalTable: "Centers",
                principalColumn: "CenterId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_JobInfos_Departments_DepartmentId",
                table: "JobInfos",
                column: "DepartmentId",
                principalTable: "Departments",
                principalColumn: "DepartmentId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_JobInfos_Divisions_DivisionId",
                table: "JobInfos",
                column: "DivisionId",
                principalTable: "Divisions",
                principalColumn: "DivisionId",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_JobInfos_Centers_CenterId",
                table: "JobInfos");

            migrationBuilder.DropForeignKey(
                name: "FK_JobInfos_Departments_DepartmentId",
                table: "JobInfos");

            migrationBuilder.DropForeignKey(
                name: "FK_JobInfos_Divisions_DivisionId",
                table: "JobInfos");

            migrationBuilder.DropIndex(
                name: "IX_JobInfos_CenterId",
                table: "JobInfos");

            migrationBuilder.DropIndex(
                name: "IX_JobInfos_DepartmentId",
                table: "JobInfos");

            migrationBuilder.DropIndex(
                name: "IX_JobInfos_DivisionId",
                table: "JobInfos");

            migrationBuilder.DropColumn(
                name: "CenterId",
                table: "JobInfos");

            migrationBuilder.DropColumn(
                name: "DepartmentId",
                table: "JobInfos");

            migrationBuilder.DropColumn(
                name: "DivisionId",
                table: "JobInfos");
        }
    }
}
