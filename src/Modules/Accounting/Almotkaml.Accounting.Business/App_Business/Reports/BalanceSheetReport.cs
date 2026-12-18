using Almotkaml.Accounting.Abstraction;
using Almotkaml.Accounting.Business.Extensions;
using Almotkaml.Accounting.Models;
using Almotkaml.Extensions;
using System.Collections.Generic;
using System.Linq;

namespace Almotkaml.Accounting.Business.App_Business.Reports
{
    public sealed class BalanceSheetReport : Business, IBalanceSheetReport
    {
        internal BalanceSheetReport(Accounting accounting)
            : base(accounting)
        {
        }
        private bool HavePermission(bool permission = true)
            => ApplicationUser.Permissions.EarnsAndLosses && permission;

        public BalanceSheetModel Prepare()
        {
            if (!HavePermission())
                return Null<BalanceSheetModel>(RequestState.NoPermission);

            return new BalanceSheetModel()
            {
                DateFrom = ApplicationUser.BeginOfYear.FormatToString(),
                DateTo = ApplicationUser.EndOfYear.FormatToString(),
                AccountingLevelCheckList = UnitOfWork.AccountingLevel.GetAll().ToCheckList()
            };
        }

        public bool View(BalanceSheetModel model)
        {
            if (!HavePermission())
                return Fail(RequestState.NoPermission);

            if (!ModelState.IsValid(model))
                return false;

            if (Settings.Assets < 1 || Settings.Liabilities < 1)
                return false;

            var assets = Enumerable.ToList(UnitOfWork.AccountingManuals.GetWithChildsAndEntries(Settings.Assets).OrderBy(e => e.Number));
            var liabilities = Enumerable.ToList(UnitOfWork.AccountingManuals.GetWithChildsAndEntries(Settings.Liabilities).OrderBy(e => e.Number));
            var grid = new List<BalanceSheetGridRow>();

            var max = assets.Count > liabilities.Count ? assets.Count : liabilities.Count;
            for (int i = 0; i < max; i++)
            {
                var row = new BalanceSheetGridRow();

                if (assets.Count > i)
                {
                    row.AssetsNumber = assets[i].Number;
                    row.AssetsName = assets[i].Name;
                    row.DebtBalanceAssets = assets[i].GetTotalDebt(model.DateFrom.ToDateTime(), model.DateTo.ToDateTime());
                    row.CreditBalanceAssets = assets[i].GetTotalCredit(model.DateFrom.ToDateTime(), model.DateTo.ToDateTime());
                    row.LevelId = assets[i].AccountingLevelId;
                }
                if (liabilities.Count > i)
                {
                    row.LiabilitiesNumber = liabilities[i].Number;
                    row.LiabilitiesName = liabilities[i].Name;
                    row.DebtBalanceLiabilities = liabilities[i].GetTotalDebt(model.DateFrom.ToDateTime(), model.DateTo.ToDateTime());
                    row.CreditBalanceLiabilities = liabilities[i].GetTotalCredit(model.DateFrom.ToDateTime(), model.DateTo.ToDateTime());
                    row.LevelId = liabilities[i].AccountingLevelId;
                }
                grid.Add(row);
            }
            
            model.BalanceSheetGrid = grid;

            return true;
        }

    }
}