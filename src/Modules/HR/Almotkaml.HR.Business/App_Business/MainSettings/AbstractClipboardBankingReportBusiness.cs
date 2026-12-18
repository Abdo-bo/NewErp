using Almotkaml.HR.Models;
using System.Collections.Generic;
using Almotkaml.HR.Abstraction;
using Almotkaml.HR.Business.Extensions;
using System.Linq;

namespace Almotkaml.HR.Business.App_Business.MainSettings
{
    public class AbstractClipboardBankingReportBusiness : Business, IAbstractClipboardBankingReportBusiness
    {
        public AbstractClipboardBankingReportBusiness(HumanResource humanResource)
            : base(humanResource)
        {
        }

        public AbstractClipboardBankingReportModel Prepare()
        {
            return new AbstractClipboardBankingReportModel()
            {
                BankList = UnitOfWork.Banks.GetAll().ToList(),
            };
        }
       

        public void Refresh(AbstractClipboardBankingReportModel model)
        {
                      model.BankList = UnitOfWork.Banks.GetAll().ToList();
  
            model.BankBranchList = model.BankId > 0
            ? UnitOfWork.BankBranches.GetBankBranchWithBank(model.BankId??0).ToList()
            : new HashSet<BankBranchListItem>();



        }

        public bool View(AbstractClipboardBankingReportModel model)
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

            var grid = new HashSet<AbstractClipboardBankingReportGridRow>();

            foreach (var salary in salaries)
            {
                var row = new AbstractClipboardBankingReportGridRow()
                {

                    BankBranchName = salary.Employee?.SalaryInfo?.BankBranch?.Name,
                    BankBranchId = salary.Employee?.SalaryInfo?.BankBranchId ?? 0,
                    EmployeeName = salary.Employee?.GetFullName(),
                    FinalySalary=salary? .FinalSalary(Settings)??0,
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