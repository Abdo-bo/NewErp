using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Metadata;

namespace Almotkaml.HR.EntityCore.Migrations
{
    public partial class AddTblAdvancePaymentDetails : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Value",
                table: "Settings",
                nullable: true,
                oldClrType: typeof(string),
                oldMaxLength: 1000,
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "AdvancePaymentId",
                table: "SalaryPremiums",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "IsSubject",
                table: "SalaryPremiums",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "IsTemporary",
                table: "SalaryPremiums",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "DiscountValueBasicSalary",
                table: "SalaryInfos",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "ExtraValueBasicSalary",
                table: "SalaryInfos",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "Tadawl",
                table: "SalaryInfos",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<int>(
                name: "PremiumId",
                table: "Salaries",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SalaryInfoId",
                table: "Salaries",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "tadawel",
                table: "Salaries",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AlterColumn<int>(
                name: "IsTemporary",
                table: "Premiums",
                nullable: false,
                oldClrType: typeof(bool));

            migrationBuilder.AlterColumn<int>(
                name: "IsSubject",
                table: "Premiums",
                nullable: false,
                oldClrType: typeof(bool));

            migrationBuilder.AlterColumn<int>(
                name: "IsFrozen",
                table: "Premiums",
                nullable: false,
                oldClrType: typeof(bool));

            migrationBuilder.AddColumn<int>(
                name: "ISAdvanceInside",
                table: "Premiums",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "AdvancePaymentId",
                table: "EmployeePremiums",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "IsTemporary",
                table: "EmployeePremiums",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<long>(
                name: "SalaryId",
                table: "EmployeePremiums",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "AdvancePaymentDetails",
                columns: table => new
                {
                    AdvancePaymentDetailsId = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    AdvancePaymentId = table.Column<int>(nullable: false),
                    IsFrozen = table.Column<int>(nullable: false),
                    IsTemporary = table.Column<int>(nullable: false),
                    MonthDate = table.Column<DateTime>(nullable: false),
                    Value = table.Column<decimal>(nullable: false),
                    _CreatedBy = table.Column<int>(nullable: false),
                    _DateCreated = table.Column<DateTime>(nullable: false),
                    _DateModified = table.Column<DateTime>(nullable: false),
                    _ModifiedBy = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AdvancePaymentDetails", x => x.AdvancePaymentDetailsId);
                    table.ForeignKey(
                        name: "FK_AdvancePaymentDetails_AdvancePayments_AdvancePaymentId",
                        column: x => x.AdvancePaymentId,
                        principalTable: "AdvancePayments",
                        principalColumn: "AdvancePaymentId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SalaryPremiums_AdvancePaymentId",
                table: "SalaryPremiums",
                column: "AdvancePaymentId");

            migrationBuilder.CreateIndex(
                name: "IX_Salaries_PremiumId",
                table: "Salaries",
                column: "PremiumId");

            migrationBuilder.CreateIndex(
                name: "IX_Salaries_SalaryInfoId",
                table: "Salaries",
                column: "SalaryInfoId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeePremiums_AdvancePaymentId",
                table: "EmployeePremiums",
                column: "AdvancePaymentId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeePremiums_SalaryId",
                table: "EmployeePremiums",
                column: "SalaryId");

            migrationBuilder.CreateIndex(
                name: "IX_AdvancePaymentDetails_AdvancePaymentId",
                table: "AdvancePaymentDetails",
                column: "AdvancePaymentId");

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeePremiums_AdvancePayments_AdvancePaymentId",
                table: "EmployeePremiums",
                column: "AdvancePaymentId",
                principalTable: "AdvancePayments",
                principalColumn: "AdvancePaymentId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeePremiums_Salaries_SalaryId",
                table: "EmployeePremiums",
                column: "SalaryId",
                principalTable: "Salaries",
                principalColumn: "SalaryId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Salaries_Premiums_PremiumId",
                table: "Salaries",
                column: "PremiumId",
                principalTable: "Premiums",
                principalColumn: "PremiumId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Salaries_SalaryInfos_SalaryInfoId",
                table: "Salaries",
                column: "SalaryInfoId",
                principalTable: "SalaryInfos",
                principalColumn: "SalaryInfoId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_SalaryPremiums_AdvancePayments_AdvancePaymentId",
                table: "SalaryPremiums",
                column: "AdvancePaymentId",
                principalTable: "AdvancePayments",
                principalColumn: "AdvancePaymentId",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EmployeePremiums_AdvancePayments_AdvancePaymentId",
                table: "EmployeePremiums");

            migrationBuilder.DropForeignKey(
                name: "FK_EmployeePremiums_Salaries_SalaryId",
                table: "EmployeePremiums");

            migrationBuilder.DropForeignKey(
                name: "FK_Salaries_Premiums_PremiumId",
                table: "Salaries");

            migrationBuilder.DropForeignKey(
                name: "FK_Salaries_SalaryInfos_SalaryInfoId",
                table: "Salaries");

            migrationBuilder.DropForeignKey(
                name: "FK_SalaryPremiums_AdvancePayments_AdvancePaymentId",
                table: "SalaryPremiums");

            migrationBuilder.DropTable(
                name: "AdvancePaymentDetails");

            migrationBuilder.DropIndex(
                name: "IX_SalaryPremiums_AdvancePaymentId",
                table: "SalaryPremiums");

            migrationBuilder.DropIndex(
                name: "IX_Salaries_PremiumId",
                table: "Salaries");

            migrationBuilder.DropIndex(
                name: "IX_Salaries_SalaryInfoId",
                table: "Salaries");

            migrationBuilder.DropIndex(
                name: "IX_EmployeePremiums_AdvancePaymentId",
                table: "EmployeePremiums");

            migrationBuilder.DropIndex(
                name: "IX_EmployeePremiums_SalaryId",
                table: "EmployeePremiums");

            migrationBuilder.DropColumn(
                name: "AdvancePaymentId",
                table: "SalaryPremiums");

            migrationBuilder.DropColumn(
                name: "IsSubject",
                table: "SalaryPremiums");

            migrationBuilder.DropColumn(
                name: "IsTemporary",
                table: "SalaryPremiums");

            migrationBuilder.DropColumn(
                name: "DiscountValueBasicSalary",
                table: "SalaryInfos");

            migrationBuilder.DropColumn(
                name: "ExtraValueBasicSalary",
                table: "SalaryInfos");

            migrationBuilder.DropColumn(
                name: "Tadawl",
                table: "SalaryInfos");

            migrationBuilder.DropColumn(
                name: "PremiumId",
                table: "Salaries");

            migrationBuilder.DropColumn(
                name: "SalaryInfoId",
                table: "Salaries");

            migrationBuilder.DropColumn(
                name: "tadawel",
                table: "Salaries");

            migrationBuilder.DropColumn(
                name: "ISAdvanceInside",
                table: "Premiums");

            migrationBuilder.DropColumn(
                name: "AdvancePaymentId",
                table: "EmployeePremiums");

            migrationBuilder.DropColumn(
                name: "IsTemporary",
                table: "EmployeePremiums");

            migrationBuilder.DropColumn(
                name: "SalaryId",
                table: "EmployeePremiums");

            migrationBuilder.AlterColumn<string>(
                name: "Value",
                table: "Settings",
                maxLength: 1000,
                nullable: true,
                oldClrType: typeof(string),
                oldNullable: true);

            migrationBuilder.AlterColumn<bool>(
                name: "IsTemporary",
                table: "Premiums",
                nullable: false,
                oldClrType: typeof(int));

            migrationBuilder.AlterColumn<bool>(
                name: "IsSubject",
                table: "Premiums",
                nullable: false,
                oldClrType: typeof(int));

            migrationBuilder.AlterColumn<bool>(
                name: "IsFrozen",
                table: "Premiums",
                nullable: false,
                oldClrType: typeof(int));
        }
    }
}
