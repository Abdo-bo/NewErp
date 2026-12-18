using Almotkaml.HR.Models;
using System.Collections.Generic;
using Almotkaml.HR.Abstraction;
using Almotkaml.HR.Business.Extensions;
using System.Linq;

namespace Almotkaml.HR.Business.App_Business.MainSettings
{
    public class ClipboardBankingReportBusiness : Business, IClipboardBankingReportBusiness
    {
        public ClipboardBankingReportBusiness(HumanResource humanResource)
            : base(humanResource)
        {
        }

        public ClipboardBankingReportModel Prepare()
        {
            return new ClipboardBankingReportModel()
            {
                BankList = UnitOfWork.Banks.GetAll().ToList(),
            };
        }
        public ClipboardBankingReportModel AbstractClipboardBanking(ClipboardBankingReportModel model)
        {
            var salary = UnitOfWork.Salaries.GetOpenedSalary().ToList();
            return new ClipboardBankingReportModel()
            {

            };
        }

        public void Refresh(ClipboardBankingReportModel model)
        {
                      model.BankList = UnitOfWork.Banks.GetAll().ToList();
  
            model.BankBranchList = model.BankId > 0
            ? UnitOfWork.BankBranches.GetBankBranchWithBank(model.BankId??0).ToList()
            : new HashSet<BankBranchListItem>();



        }

        public bool View(ClipboardBankingReportModel model)
        {
            if (!ModelState.IsValid(model))
                return false;

            var salaries = UnitOfWork.Salaries.GetClipboardBanking(model.BankId??0  ,model.BankBranchId??0 ,model.Year, model.Month);
            var filter = UnitOfWork.Salaries.GetSalaryByMonth(model.Year, model.Month);
            if (filter.Select(p => p.IsImportExcel).First() == true)
            {
                salaries = salaries.Where(s => (s.IsImportExcel == true) && (s.IsRealSalary == false)).ToList();
            }
            else
            {
                salaries = salaries.Where(s => (s.IsImportExcel == false) && (s.IsRealSalary == true)).ToList();
            }
            if (salaries == null)
                return false;

            var grid = new HashSet<ClipboardBankingReportGridRow>();

            foreach (var salary in salaries)
            {
                var row = new ClipboardBankingReportGridRow()
                {

                    BankBranchName = salary.Employee?.SalaryInfo?.BankBranch?.Name,
                    BankBranchId = salary.Employee?.SalaryInfo?.BankBranchId ?? 0,
                    EmployeeName = salary.Employee?.GetFullName(),
                    FinalySalary=salary? .FinalSalaryValue??0,
                    FinancialNumber= salary.Employee?.SalaryInfo ?.FinancialNumber ??"",
                    NationalNumber =salary? .Employee?.NationalNumber??"",
                    BondNumber = salary.Employee?.SalaryInfo?.BondNumber ??"",
                    BankName  = salary.Employee?.SalaryInfo?.BankBranch?.Bank? .Name ??""


                };

                grid.Add(row);
            }

            model.Grid = grid;

            return true;
        }
    }
}