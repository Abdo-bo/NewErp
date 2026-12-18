using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Almotkaml.HR.EntityCore.Migrations
{
    public partial class UpdateTblTransferHistory : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TransferHistorys_Centers_CenterId",
                table: "TransferHistorys");

            migrationBuilder.DropForeignKey(
                name: "FK_TransferHistorys_Departments_DepartmentId",
                table: "TransferHistorys");

            migrationBuilder.DropForeignKey(
                name: "FK_TransferHistorys_Divisions_DivisionId",
                table: "TransferHistorys");

            migrationBuilder.DropForeignKey(
                name: "FK_TransferHistorys_Positions_PositionId",
                table: "TransferHistorys");

            migrationBuilder.DropForeignKey(
                name: "FK_TransferHistorys_Units_UnitId",
                table: "TransferHistorys");

            migrationBuilder.AlterColumn<int>(
                name: "UnitId",
                table: "TransferHistorys",
                nullable: true,
                oldClrType: typeof(int));

            migrationBuilder.AlterColumn<int>(
                name: "PositionId",
                table: "TransferHistorys",
                nullable: true,
                oldClrType: typeof(int));

            migrationBuilder.AlterColumn<int>(
                name: "DivisionId",
                table: "TransferHistorys",
                nullable: true,
                oldClrType: typeof(int));

            migrationBuilder.AlterColumn<int>(
                name: "DepartmentId",
                table: "TransferHistorys",
                nullable: true,
                oldClrType: typeof(int));

            migrationBuilder.AlterColumn<int>(
                name: "CenterId",
                table: "TransferHistorys",
                nullable: true,
                oldClrType: typeof(int));

            migrationBuilder.AddForeignKey(
                name: "FK_TransferHistorys_Centers_CenterId",
                table: "TransferHistorys",
                column: "CenterId",
                principalTable: "Centers",
                principalColumn: "CenterId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TransferHistorys_Departments_DepartmentId",
                table: "TransferHistorys",
                column: "DepartmentId",
                principalTable: "Departments",
                principalColumn: "DepartmentId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TransferHistorys_Divisions_DivisionId",
                table: "TransferHistorys",
                column: "DivisionId",
                principalTable: "Divisions",
                principalColumn: "DivisionId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TransferHistorys_Positions_PositionId",
                table: "TransferHistorys",
                column: "PositionId",
                principalTable: "Positions",
                principalColumn: "PositionId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TransferHistorys_Units_UnitId",
                table: "TransferHistorys",
                column: "UnitId",
                principalTable: "Units",
                principalColumn: "UnitId",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TransferHistorys_Centers_CenterId",
                table: "TransferHistorys");

            migrationBuilder.DropForeignKey(
                name: "FK_TransferHistorys_Departments_DepartmentId",
                table: "TransferHistorys");

            migrationBuilder.DropForeignKey(
                name: "FK_TransferHistorys_Divisions_DivisionId",
                table: "TransferHistorys");

            migrationBuilder.DropForeignKey(
                name: "FK_TransferHistorys_Positions_PositionId",
                table: "TransferHistorys");

            migrationBuilder.DropForeignKey(
                name: "FK_TransferHistorys_Units_UnitId",
                table: "TransferHistorys");

            migrationBuilder.AlterColumn<int>(
                name: "UnitId",
                table: "TransferHistorys",
                nullable: false,
                oldClrType: typeof(int),
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "PositionId",
                table: "TransferHistorys",
                nullable: false,
                oldClrType: typeof(int),
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "DivisionId",
                table: "TransferHistorys",
                nullable: false,
                oldClrType: typeof(int),
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "DepartmentId",
                table: "TransferHistorys",
                nullable: false,
                oldClrType: typeof(int),
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "CenterId",
                table: "TransferHistorys",
                nullable: false,
                oldClrType: typeof(int),
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_TransferHistorys_Centers_CenterId",
                table: "TransferHistorys",
                column: "CenterId",
                principalTable: "Centers",
                principalColumn: "CenterId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TransferHistorys_Departments_DepartmentId",
                table: "TransferHistorys",
                column: "DepartmentId",
                principalTable: "Departments",
                principalColumn: "DepartmentId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TransferHistorys_Divisions_DivisionId",
                table: "TransferHistorys",
                column: "DivisionId",
                principalTable: "Divisions",
                principalColumn: "DivisionId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TransferHistorys_Positions_PositionId",
                table: "TransferHistorys",
                column: "PositionId",
                principalTable: "Positions",
                principalColumn: "PositionId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TransferHistorys_Units_UnitId",
                table: "TransferHistorys",
                column: "UnitId",
                principalTable: "Units",
                principalColumn: "UnitId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
