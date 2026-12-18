using Almotkaml.Accounting.Abstraction;
using Almotkaml.Accounting.Business.Extensions;
using Almotkaml.Accounting.Models;
using Almotkaml.Extensions;
using System.Collections.Generic;
using System.Linq;

namespace Almotkaml.Accounting.Business.App_Business.Reports
{
    public sealed class EarnsAndLossesReport : Business, IEarnsAndLossesReport
    {
        internal EarnsAndLossesReport(Accounting accounting)
            : base(accounting)
        {
        }
        private bool HavePermission(bool permission = true)
            => ApplicationUser.Permissions.EarnsAndLosses && permission;

        public EarnsAndLossesReportModel Prepare()
        {
            if (!HavePermission())
                return Null<EarnsAndLossesReportModel>(RequestState.NoPermission);

            return new EarnsAndLossesReportModel()
            {
                DateFrom = ApplicationUser.BeginOfYear.FormatToString(),
                DateTo = ApplicationUser.EndOfYear.FormatToString(),
                AccountingLevelCheckList = UnitOfWork.AccountingLevel.GetAll().ToCheckList()
            };
        }

        public bool View(EarnsAndLossesReportModel model)
        {
            if (!HavePermission())
                return Fail(RequestState.NoPermission);

            if (!ModelState.IsValid(model))
                return false;

            if (Settings.Expenses < 1 || Settings.Revenues < 1)
                return false;

            var manualExpenses = Enumerable.ToList(UnitOfWork.AccountingManuals.GetWithChildsAndEntries(Settings.Expenses).OrderBy(e => e.Number));
            var manualRevenues = Enumerable.ToList(UnitOfWork.AccountingManuals.GetWithChildsAndEntries(Settings.Revenues).OrderBy(e => e.Number));
            var grid = new List<EarnsAndLossesGridRow>();

            var max = manualExpenses.Count > manualRevenues.Count ? manualExpenses.Count : manualRevenues.Count;

            for (int i = 0; i < max; i++)
            {
                var row = new EarnsAndLossesGridRow();

                if (manualExpenses.Count > i)
                {
                    row.ExpenseNumber = manualExpenses[i].Number;
                    row.ExpenseName = manualExpenses[i].Name;
                    row.DebtBalanceExpense = manualExpenses[i].GetTotalDebt(model.DateFrom.ToDateTime(), model.DateTo.ToDateTime());
                    row.CreditBalanceExpense = manualExpenses[i].GetTotalCredit(model.DateFrom.ToDateTime(), model.DateTo.ToDateTime());
                    row.LevelId = manualExpenses[i].AccountingLevelId;
                }
                if (manualRevenues.Count > i)
                {
                    row.RevenueNumber = manualRevenues[i].Number;
                    row.RevenueName = manualRevenues[i].Name;
                    row.DebtBalanceRevenues = manualRevenues[i].GetTotalDebt(model.DateFrom.ToDateTime(), model.DateTo.ToDateTime());
                    row.CreditBalanceRevenues = manualRevenues[i].GetTotalCredit(model.DateFrom.ToDateTime(), model.DateTo.ToDateTime());
                    row.LevelId = manualRevenues[i].AccountingLevelId;
                }
                grid.Add(row);
            }


            //foreach (var accountingManual in manualExpenses)
            //{
            //    var row = new EarnsAndLossesGridRow()
            //    {
            //        ExpenseNumber = accountingManual.Number,
            //        ExpenseName = accountingManual.Name,
            //        DebtBalanceExpense = accountingManual.GetTotalDebt(model.DateFrom.ToDateTime(), model.DateTo.ToDateTime()),
            //        CreditBalanceExpense = accountingManual.GetTotalCredit(model.DateFrom.ToDateTime(), model.DateTo.ToDateTime()),
            //        LevelId = accountingManual.AccountingLevelId
            //    };

            //    grid.Add(row);
            //}
            //foreach (var accountingManual in manualRevenues)
            //{
            //    var row = new EarnsAndLossesGridRow()
            //    {
            //        RevenueNumber = accountingManual.Number,
            //        RevenueName = accountingManual.Name,
            //        DebtBalanceRevenues = accountingManual.GetTotalDebt(model.DateFrom.ToDateTime(), model.DateTo.ToDateTime()),
            //        CreditBalanceRevenues = accountingManual.GetTotalCredit(model.DateFrom.ToDateTime(), model.DateTo.ToDateTime()),
            //        LevelId = accountingManual.AccountingLevelId
            //    };

            //    grid.Add(row);
            //}

            model.EarnsAndLossesGrid = grid;

            return true;
        }

        public bool ViewGov(EarnsAndLossesReportModel model)
        {
            if (!HavePermission())
                return Fail(RequestState.NoPermission);

            if (!ModelState.IsValid(model))
                return false;
            
            var RevenuesGrid = new List<RevenuesAndExpensesGridRow>();
            var ExpensesGrid = new List<RevenuesAndExpensesGridRow>();

            ExpensesGrid.AddRange(UnitOfWork.GovernmentBills
            .GetByDate(model.DateFrom.ToDateTime(), model.DateTo.ToDateTime())
            .ToExpenseGrid());

            ExpensesGrid.AddRange(UnitOfWork.GovernmentCustodies
           .GetByDate(model.DateFrom.ToDateTime(), model.DateTo.ToDateTime())
           .ToExpenseGrid());

            RevenuesGrid.AddRange(UnitOfWork.ReceiptCashs
           .GetByDate(model.DateFrom.ToDateTime(), model.DateTo.ToDateTime())
           .ToRevenueGrid());

            RevenuesGrid.AddRange(UnitOfWork.Revenues
           .GetBy(model.DateFrom.ToDateTime(), model.DateTo.ToDateTime())
           .ToRevenueGrid());
           

            var Exgr = ExpensesGrid.OrderBy(g => g.ExpenseId).GroupBy(g => g.ExpenseId)
               .Select(f => new RevenuesAndExpensesGridRow
               {
                   ExpenseName = f.First().ExpenseName,
                   ExpenseNumber = f.First().ExpenseNumber,
                   DebtBalanceExpense = f.Sum(a => a.DebtBalanceExpense),
                   ExpenseId = f.Key,
                   BaseAccountId = UnitOfWork.AccountingManuals.GetGrandManualByChildId(f.Key??0)?.AccountingManualId ?? 0,
                   BaseAccount = UnitOfWork.AccountingManuals.GetGrandManualByChildId(f.Key??0)?.Name,
                   LevelId= f.First().LevelId,

               }).ToList();
            var Revgr = RevenuesGrid.OrderBy(g => g.RevenueId).GroupBy(g => g.RevenueId)
             .Select(f => new RevenuesAndExpensesGridRow
             {
                 RevenueName = f.First().RevenueName,
                 RevenueNumber = f.First().RevenueNumber,
                 RevenueId = f.Key,
                 CreditBalanceRevenues = f.Sum(a => a.CreditBalanceRevenues),
                 BaseAccountId = UnitOfWork.AccountingManuals.GetGrandManualByChildId(f.Key)?.AccountingManualId ?? 0,
                 BaseAccount = UnitOfWork.AccountingManuals.GetGrandManualByChildId(f.Key)?.Name,
                 LevelId = f.First().LevelId,

             }).ToList();
            var grid = new List<RevenuesAndExpensesGridRow>();

            var max = Exgr.Count() > Revgr.Count() ? Exgr.Count() : Revgr.Count();

            for (int i = 0; i < max; i++)
            {
                var row = new RevenuesAndExpensesGridRow();

                if ((Exgr.Count() - 1) >= i)
                {
                    row.ExpenseNumber = Exgr[i].ExpenseNumber;
                    row.ExpenseName = Exgr[i].ExpenseName;
                    row.DebtBalanceExpense = Exgr[i].DebtBalanceExpense;
                    row.LevelId = Exgr[i].LevelId;
                }
                if ((Revgr.Count()-1) >= i)
                {
                    row.RevenueNumber = Revgr[i].RevenueNumber;
                    row.RevenueName = Revgr[i].RevenueName;
                    row.CreditBalanceRevenues = Revgr[i].CreditBalanceRevenues;
                    row.LevelId = Revgr[i].LevelId;
                }
                grid.Add(row);
            }
            
            model.RevenuesAndExpensesGrid = grid;

            return true;
        }
    }
}