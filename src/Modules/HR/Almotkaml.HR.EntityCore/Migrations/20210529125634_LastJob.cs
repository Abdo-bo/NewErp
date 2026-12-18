using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Almotkaml.HR.EntityCore.Migrations
{
    public partial class LastJob : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "PreviousJobPlace",
                table: "JobInfos",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "YearsOfPreviousJob",
                table: "JobInfos",
                nullable: false,
                defaultValue: 0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PreviousJobPlace",
                table: "JobInfos");

            migrationBuilder.DropColumn(
                name: "YearsOfPreviousJob",
                table: "JobInfos");
        }
    }
}
