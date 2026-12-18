using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Almotkaml.HR.EntityCore.Migrations
{
    public partial class EditExtraWork : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TimeCount",
                table: "Extraworks");

            migrationBuilder.AddColumn<int>(
                name: "ExtraDateMonth",
                table: "Extraworks",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ExtraDateYear",
                table: "Extraworks",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ExtraWorkVacationHoursCount",
                table: "Extraworks",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ExtraworkHoursCount",
                table: "Extraworks",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "HoursCount",
                table: "Extraworks",
                nullable: false,
                defaultValue: 0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ExtraDateMonth",
                table: "Extraworks");

            migrationBuilder.DropColumn(
                name: "ExtraDateYear",
                table: "Extraworks");

            migrationBuilder.DropColumn(
                name: "ExtraWorkVacationHoursCount",
                table: "Extraworks");

            migrationBuilder.DropColumn(
                name: "ExtraworkHoursCount",
                table: "Extraworks");

            migrationBuilder.DropColumn(
                name: "HoursCount",
                table: "Extraworks");

            migrationBuilder.AddColumn<decimal>(
                name: "TimeCount",
                table: "Extraworks",
                nullable: false,
                defaultValue: 0m);
        }
    }
}
