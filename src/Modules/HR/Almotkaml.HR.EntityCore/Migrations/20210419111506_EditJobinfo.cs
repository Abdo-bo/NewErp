using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Almotkaml.HR.EntityCore.Migrations
{
    public partial class EditJobinfo : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Promotions_Jobs_JobId",
                table: "Promotions");

            migrationBuilder.DropIndex(
                name: "IX_Promotions_EmployeeId",
                table: "Promotions");

            migrationBuilder.DropColumn(
                name: "JobNumberLIC",
                table: "JobInfos");

            migrationBuilder.DropColumn(
                name: "VacationBalanceAlhaju",
                table: "JobInfos");

            migrationBuilder.DropColumn(
                name: "VacationBalanceEmergency",
                table: "JobInfos");

            migrationBuilder.DropColumn(
                name: "VacationBalanceMarriage",
                table: "JobInfos");

            migrationBuilder.DropColumn(
                name: "VacationBalanceSickNew",
                table: "JobInfos");

            migrationBuilder.AlterColumn<int>(
                name: "JobId",
                table: "Promotions",
                nullable: true,
                oldClrType: typeof(int));

            migrationBuilder.AlterColumn<int>(
                name: "Degree",
                table: "Promotions",
                nullable: true,
                oldClrType: typeof(int));

            migrationBuilder.AddColumn<int>(
                name: "Bouns",
                table: "Promotions",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Promotions_EmployeeId",
                table: "Promotions",
                column: "EmployeeId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Promotions_Jobs_JobId",
                table: "Promotions",
                column: "JobId",
                principalTable: "Jobs",
                principalColumn: "JobId",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Promotions_Jobs_JobId",
                table: "Promotions");

            migrationBuilder.DropIndex(
                name: "IX_Promotions_EmployeeId",
                table: "Promotions");

            migrationBuilder.DropColumn(
                name: "Bouns",
                table: "Promotions");

            migrationBuilder.AlterColumn<int>(
                name: "JobId",
                table: "Promotions",
                nullable: false,
                oldClrType: typeof(int),
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "Degree",
                table: "Promotions",
                nullable: false,
                oldClrType: typeof(int),
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "JobNumberLIC",
                table: "JobInfos",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "VacationBalanceAlhaju",
                table: "JobInfos",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "VacationBalanceEmergency",
                table: "JobInfos",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "VacationBalanceMarriage",
                table: "JobInfos",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "VacationBalanceSickNew",
                table: "JobInfos",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Promotions_EmployeeId",
                table: "Promotions",
                column: "EmployeeId");

            migrationBuilder.AddForeignKey(
                name: "FK_Promotions_Jobs_JobId",
                table: "Promotions",
                column: "JobId",
                principalTable: "Jobs",
                principalColumn: "JobId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
