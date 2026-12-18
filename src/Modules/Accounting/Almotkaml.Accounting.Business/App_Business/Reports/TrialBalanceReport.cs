using Almotkaml.Accounting.Abstraction;
using Almotkaml.Accounting.Business.Extensions;
using Almotkaml.Accounting.Models;
using Almotkaml.Extensions;
using System.Collections.Generic;
using System.Linq;

namespace Almotkaml.Accounting.Business.App_Business.Reports
{
    public sealed class TrialBalanceReport : Business, ITrialBalanceReport
    {
        internal TrialBalanceReport(Accounting accounting)
            : base(accounting)
        {
        }
        private bool HavePermission(bool permission = true)
            => ApplicationUser.Permissions.TrialBalance && permission;

        public TrialBalanceReportModel Prepare()
        {
            if (!HavePermission())
                return Null<TrialBalanceReportModel>(RequestState.NoPermission);
            var model = new TrialBalanceReportModel();
            model.ManualForm.Grid = UnitOfWork.AccountingManuals.GetManualsWithLevels().ToGrid();
                model.DateFrom = ApplicationUser.BeginOfYear.FormatToString();
                model.DateTo = ApplicationUser.EndOfYear.FormatToString();
                model.AccountingLevelCheckList = UnitOfWork.AccountingLevel.GetAll().ToCheckList();

            return model;

        }

        public void Refresh(TrialBalanceReportModel model)
        {
            //if (!HavePermission())
            //    return Null<TrialBalanceReportModel>(RequestState.NoPermission);
          
            model.ManualForm.Grid = UnitOfWork.AccountingManuals.GetAll().ToGrid();
            //model.DateFrom = ApplicationUser.BeginOfYear.FormatToString();
            //model.DateTo = ApplicationUser.EndOfYear.FormatToString();
            //model.AccountingLevelCheckList = UnitOfWork.AccountingLevel.GetAll().ToCheckList();

          //  return model;

        }
        public bool View(TrialBalanceReportModel model)
        {
            if (!HavePermission())
                return Fail(RequestState.NoPermission);

            if (!ModelState.IsValid(model))
                return Fail(ModelState.ValidationMessages);
            model.ManualForm.Grid = UnitOfWork.AccountingManuals.GetAll().ToGrid();
            var manuals = Enumerable.ToList(UnitOfWork.AccountingManuals.GetWithChildsAndEntries(model.ManualForm?.AccountingManualId??0));
            var grid = new List<TrialBalanceGridRow>();
            foreach (var accountingManual in manuals)//.Where(a => a.AccountingManualId == Settings.Expenses || a.AccountingManualId == Settings.Revenues))
            {
                var childManuals = UnitOfWork
                    .AccountingManuals.GetChildrenFromManual(accountingManual.AccountingManualId)
                    .ToList();

                var row = new TrialBalanceGridRow()
                {
                    Number = accountingManual.Number,
                    Name = accountingManual.Name,
                    CreditFirstDurationBalance =
                        accountingManual.GetFirstDurationTotalCredit(model.DateFrom.ToDateTime(), model.DateTo.ToDateTime()),

                    DebtFirstDurationBalance =
                        accountingManual.GetFirstDurationTotalDebt(model.DateFrom.ToDateTime(), model.DateTo.ToDateTime()),
                    // update by ali alherbade Êã ÇÖÇÝÉ ÑÞã ÇáÍÓÇÈ 
                    DebtBalance = UnitOfWork.AuthorizationTransfers.GetTotalDebt(
                                                                                accountingManual.AccountingManualId,
                                                                                model.DateFrom.ToDateTime(),
                                                                                model.DateTo.ToDateTime()),
                    //accountingManual.GetTotalDebt1(accountingManual.AccountingManualId,model.DateFrom.ToDateTime(), model.DateTo.ToDateTime()),
                    CreditBalance = UnitOfWork.AuthorizationTransfers.GetTotalCredit(
                                                                                accountingManual.AccountingManualId,
                                                                                model.DateFrom.ToDateTime(),
                                                                                model.DateTo.ToDateTime()),
                    //accountingManual.GetTotalCredit(model.DateFrom.ToDateTime(), model.DateTo.ToDateTime()),
                    LevelId = accountingManual.AccountingLevelId
                };

                grid.Add(row);
            }

            if (model.ManualForm?.AccountingManualNumber != null)
                model.TrialBalanceGrid = grid.OrderBy(t => t.Number).Where(d => d.Number.Contains(model.ManualForm?.AccountingManualNumber));
            else
                model.TrialBalanceGrid = grid.OrderBy(t => t.Number);
            //  model.TrialBalanceGrid = grid.OrderBy(t => t.Number);

            return true;
        }

        public TrialBalanceReportModel Report(TrialBalanceReportModel model)
        {
            if (!HavePermission())
                return Null<TrialBalanceReportModel>(RequestState.NoPermission);

            var manuals = Enumerable.ToList(UnitOfWork.AccountingManuals.GetAllWithEntries());

            var trialBalanceGrid = manuals.Select(a => new TrialBalanceGridRow()
            {
                Number = a.Number,
                Name = a.Name,
                CreditFirstDurationBalance = a.GetFirstDurationTotalCredit(model.DateFrom.ToDateTime(), model.DateTo.ToDateTime()),
                DebtFirstDurationBalance = a.GetFirstDurationTotalDebt(model.DateFrom.ToDateTime(), model.DateTo.ToDateTime()),
                // update by ali alherbade 28-10-2019 Êã ÇÖÇÝÉ ÑÞã ÇáÍÓÇÈ
                DebtBalance = a.GetTotalDebt(model.DateFrom.ToDateTime(), model.DateTo.ToDateTime()),
                CreditBalance = a.GetTotalCredit(model.DateFrom.ToDateTime(), model.DateTo.ToDateTime()),
                LevelId = a.AccountingLevelId
            }).OrderBy(t => t.Number);

            return new TrialBalanceReportModel()
            {
                TrialBalanceGrid = trialBalanceGrid,
                DateFrom = model.DateFrom,
                DateTo = model.DateTo,
            };
        }
    }
}