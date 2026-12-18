using Almotkaml.Accounting.Abstraction;
using Almotkaml.Accounting.Business.Extensions;
using Almotkaml.Accounting.Models;
using Almotkaml.Extensions;
using System.Collections.Generic;
using System.Linq;

namespace Almotkaml.Accounting.Business.App_Business.Reports
{
    public sealed class IncomeStatementReport : Business, IIncomeStatementReport
    {
        internal IncomeStatementReport(Accounting accounting)
            : base(accounting)
        {
        }
        private bool HavePermission(bool permission = true)
            => ApplicationUser.Permissions.EarnsAndLosses && permission;

        public IncomeStatementModel Prepare()
        {
            if (!HavePermission())
                return Null<IncomeStatementModel>(RequestState.NoPermission);

            return new IncomeStatementModel()
            {
                DateFrom = ApplicationUser.BeginOfYear.FormatToString(),
                DateTo = ApplicationUser.EndOfYear.FormatToString(),
                AccountingLevelCheckList = UnitOfWork.AccountingLevel.GetAll().ToCheckList()
            };
        }

        public bool View(IncomeStatementModel model)
        {
            if (!HavePermission())
                return Fail(RequestState.NoPermission);

            if (!ModelState.IsValid(model))
                return false;

            if (Settings.Expenses < 1 || Settings.Revenues < 1)
                return false;

            var manualExpenses = Enumerable.ToList(UnitOfWork.AccountingManuals.GetWithChildsAndEntries(Settings.Expenses).OrderBy(e => e.Number));
            var manualRevenues = Enumerable.ToList(UnitOfWork.AccountingManuals.GetWithChildsAndEntries(Settings.Revenues).OrderBy(e => e.Number));
            var grid = new List<IncomeStatementGridRow>();

            var max = manualExpenses.Count > manualRevenues.Count ? manualExpenses.Count : manualRevenues.Count;

            foreach (var item in manualExpenses)
            {
                var row = new IncomeStatementGridRow();
                
                    row.ExpenseNumber = item.Number;
                    row.ExpenseName = item.Name;
                    row.DebtBalanceExpense = item.GetTotalDebt(model.DateFrom.ToDateTime(), model.DateTo.ToDateTime());
                    row.CreditBalanceExpense = item.GetTotalCredit(model.DateFrom.ToDateTime(), model.DateTo.ToDateTime());
                    row.LevelId = item.AccountingLevelId;
                grid.Add(row);
            }

            foreach (var item in manualRevenues)
            {
                var row = new IncomeStatementGridRow();

                row.RevenueNumber = item.Number;
                row.RevenueName = item.Name;
                row.DebtBalanceRevenues = item.GetTotalDebt(model.DateFrom.ToDateTime(), model.DateTo.ToDateTime());
                row.CreditBalanceRevenues = item.GetTotalCredit(model.DateFrom.ToDateTime(), model.DateTo.ToDateTime());
                row.LevelId = item.AccountingLevelId;
                grid.Add(row);
            }


            model.IncomeStatementGrid = grid;

            return true;
        }

    }
}