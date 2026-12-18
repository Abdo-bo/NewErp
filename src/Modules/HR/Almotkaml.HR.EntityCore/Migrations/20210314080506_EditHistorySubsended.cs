using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Almotkaml.HR.EntityCore.Migrations
{
    public partial class EditHistorySubsended : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
              name: "HistorySubsended");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
           
        }
    }
}
