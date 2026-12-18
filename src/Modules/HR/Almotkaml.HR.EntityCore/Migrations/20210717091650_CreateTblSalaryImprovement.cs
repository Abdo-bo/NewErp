using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Metadata;

namespace Almotkaml.HR.EntityCore.Migrations
{
    public partial class CreateTblSalaryImprovement : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SalariesImprovements",
                columns: table => new
                {
                    SalaryImprovementId = table.Column<long>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    AbsenceValue = table.Column<decimal>(type: "decimal(18,3)", nullable: true),
                    AccumulatedValue = table.Column<decimal>(type: "decimal(18,3)", nullable: false),
                    AdvancePremiumInside = table.Column<decimal>(type: "decimal(18,3)", nullable: false),
                    AdvancePremiumOutside = table.Column<decimal>(type: "decimal(18,3)", nullable: false),
                    AlimonyValue = table.Column<decimal>(type: "decimal(18,3)", nullable: true),
                    BasicSalary = table.Column<decimal>(type: "decimal(18,3)", nullable: false),
                    ClampExtraValue = table.Column<decimal>(type: "decimal(18,3)", nullable: true),
                    CompanyShareValue = table.Column<decimal>(type: "decimal(18,3)", nullable: true),
                    DifrancessSetting = table.Column<decimal>(type: "decimal(18,3)", nullable: false),
                    EmployeeShareValue = table.Column<decimal>(type: "decimal(18,3)", nullable: true),
                    ExemptionTaxValue = table.Column<decimal>(type: "decimal(18,3)", nullable: true),
                    ExtraGeneralValue = table.Column<decimal>(type: "decimal(18,3)", nullable: false),
                    ExtraValue = table.Column<decimal>(type: "decimal(18,3)", nullable: false),
                    ExtraWorkVacationValue = table.Column<decimal>(type: "decimal(18,3)", nullable: true),
                    ExtraWorkValue = table.Column<decimal>(type: "decimal(18,3)", nullable: true),
                    FinalSalaryValue = table.Column<decimal>(type: "decimal(18,3)", nullable: true),
                    IncomeTaxValue = table.Column<decimal>(type: "decimal(18,3)", nullable: true),
                    IsImportExcel = table.Column<bool>(nullable: false),
                    IsRealSalary = table.Column<bool>(nullable: false),
                    JihadTaxValue = table.Column<decimal>(type: "decimal(18,3)", nullable: true),
                    Month = table.Column<int>(nullable: false),
                    MonthDate = table.Column<DateTime>(nullable: false),
                    NetSalaryValue = table.Column<decimal>(type: "decimal(18,3)", nullable: true),
                    PremiumBounList = table.Column<string>(nullable: true),
                    PremiumDiscountList = table.Column<string>(nullable: true),
                    PrepaidSalary = table.Column<decimal>(type: "decimal(18,3)", nullable: false),
                    Reward = table.Column<decimal>(type: "decimal(18,3)", nullable: true),
                    RewindValue = table.Column<decimal>(type: "decimal(18,3)", nullable: false),
                    SafeShareValue = table.Column<decimal>(type: "decimal(18,3)", nullable: true),
                    Sanction = table.Column<decimal>(type: "decimal(18,3)", nullable: false),
                    SickLeaveValue = table.Column<decimal>(type: "decimal(18,3)", nullable: true),
                    SickVacationValue = table.Column<decimal>(type: "decimal(18,3)", nullable: true),
                    SolidarityFundValue = table.Column<decimal>(type: "decimal(18,3)", nullable: true),
                    StampTaxValue = table.Column<decimal>(type: "decimal(18,3)", nullable: true),
                    SubjectSalaryValue = table.Column<decimal>(type: "decimal(18,3)", nullable: true),
                    SubsistenceValue = table.Column<decimal>(type: "decimal(18,3)", nullable: true),
                    TotalDiscountValue = table.Column<decimal>(type: "decimal(18,3)", nullable: true),
                    TotalSalaryValue = table.Column<decimal>(type: "decimal(18,3)", nullable: true),
                    WithoutPay = table.Column<decimal>(type: "decimal(18,3)", nullable: false),
                    Year = table.Column<int>(nullable: false),
                    _CreatedBy = table.Column<int>(nullable: false),
                    _DateCreated = table.Column<DateTime>(nullable: false),
                    _DateModified = table.Column<DateTime>(nullable: false),
                    _ModifiedBy = table.Column<int>(nullable: false),
                    Tadawel = table.Column<decimal>(type: "decimal(18,3)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SalariesImprovements", x => x.SalaryImprovementId);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SalariesImprovements");
        }
    }
}
