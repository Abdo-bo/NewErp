using Almotkaml.HR.Models;
using System.Collections.Generic;
using Almotkaml.HR.Abstraction;
using System.Linq;

namespace Almotkaml.HR.Business.App_Business.MainSettings
{
    public class TaxReportBusiness : Business, ITaxReportBusiness
    {
        public TaxReportBusiness(HumanResource humanResource)
            : base(humanResource)
        {
        }

        public TaxReportModel Prepare()
        {
            return new TaxReportModel();
        }

        public bool View(TaxReportModel model)
        {
            if (!ModelState.IsValid(model))
                return false;

            var salaries = UnitOfWork.Salaries.GetSalaryByMonth(model.Year, model.Month);
            var filter = UnitOfWork.Salaries.GetSalaryByMonth(model.Year, model.Month);
            if (filter.Select(p => p.IsImportExcel).First() == true)
            {
                salaries = salaries.Where(s => (s.IsImportExcel == true) && (s.IsRealSalary == false) && (s.IsSuspended == false)).ToList();
            }
            else
            {
                salaries = salaries.Where(s => (s.IsImportExcel == false) && (s.IsRealSalary == true) && (s.IsSuspended == false)).ToList();
            }
            if (salaries == null)
                return false;

            var grid = new HashSet<TaxReportGridRow>();

            foreach (var salary in salaries)
            {
                var row = new TaxReportGridRow()
                {
                    Name = salary.Employee?.GetFullName(),
                    JobNumber = salary.JobNumber,///////
                    TotalSalary = salary.TotalSalaryValue ??0,
                    ExemptionTax = salary.ExemptionTax(Settings),
                    IncomeTax = salary.IncomeTaxValue ??0,
                    JihadTax = salary.JihadTaxValue ??0,
                    NetSalary = salary.NetSalaryValue ??0,
                    StampTax = salary.StampTaxValue ??0,
                    SubjectSalary = salary.SubjectSalaryValue ??0,
                    TaxSum = salary.IncomeTaxValue ?? 0 + salary.JihadTaxValue ?? 0,
                    FinancialNumber =salary .Employee? .SalaryInfo? .FinancialNumber ??""

                };

                grid.Add(row);
            }

            model.Grid = grid;

            return true;
        }
    }
}