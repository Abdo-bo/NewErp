using Almotkaml.HR.Models;
using System.Collections.Generic;
using Almotkaml.HR.Abstraction;
using System.Linq;

namespace Almotkaml.HR.Business.App_Business.MainSettings
{
    public class SolidarityFundReportBusiness : Business, ISolidarityFundReportBusiness
    {
        public SolidarityFundReportBusiness(HumanResource humanResource)
            : base(humanResource)
        {
        }

        public SolidarityFundReportModel Prepare()
        {
            return new SolidarityFundReportModel();
        }

        public bool View(SolidarityFundReportModel model)
        {
            if (!ModelState.IsValid(model))
                return false;

            var salaries = UnitOfWork.Salaries.GetSalaryByMonth(model.Year, model.Month);

            var filter = UnitOfWork.Salaries.GetSalaryByMonth(model.Year, model.Month);
            if (filter.Select(p=>p.IsImportExcel).First()==true)
            {
                salaries = salaries.Where(s => (s.IsImportExcel == true) && (s.IsRealSalary == false) &&(s.IsSuspended==false)).ToList();
            }
          else
            {
                salaries = salaries.Where(s => (s.IsImportExcel == false) && (s.IsRealSalary == true) && (s.IsSuspended == false)).ToList();
            }
            if (salaries == null)
                return false;

            var grid = new HashSet<SolidarityFundReportGridRow>();

            foreach (var salary in salaries)
            {
                var row = new SolidarityFundReportGridRow()
                {
                    Name = salary.Employee?.GetFullName(),
                    JobNumber = salary.JobNumber,///////
                    TotalSalary = salary.TotalSalaryValue??0 ,
                    SolidarityFund = salary.SolidarityFundValue ??0,
                    FinancialNumber =salary.Employee ?.SalaryInfo ?.FinancialNumber ??"",
                    Date =salary .MonthDate .ToString ("yyyy-MM")
                };

                grid.Add(row);
            }

            model.Grid = grid;

            return true;
        }
    }
}