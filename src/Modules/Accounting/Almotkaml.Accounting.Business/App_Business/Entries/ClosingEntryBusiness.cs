using Almotkaml.Accounting.Business.Extensions;
using Almotkaml.Accounting.Business.Resources;
using Almotkaml.Accounting.Domain;
using Almotkaml.Accounting.Models;
using System;
using System.Linq;
using Almotkaml.Accounting.Abstraction;

namespace Almotkaml.Accounting.Business.App_Business.Entries
{
    public sealed class ClosingEntryBusiness : Business, IClosingEntryBusiness
    {
        internal ClosingEntryBusiness(Accounting accounting)
            : base(accounting)
        {
        }

        private bool HavePermission(bool permission = true)
            => ApplicationUser.Permissions.ClosingEntry && permission;

        public EntryIndexModel Prepare()
        {
            if (!HavePermission())
                return Null<EntryIndexModel>(RequestState.NoPermission);

            var entries = UnitOfWork.Entries.GetByTypeAndYear(EntryType.Close, ApplicationUser.Year)
                .Union(UnitOfWork.Entries.GetByTypeAndYear(EntryType.Deport, ApplicationUser.Year));

            return new EntryIndexModel()
            {
                EntryGrid = entries.ToGrid(),
                CanCreate = ApplicationUser.Permissions.ClosingEntry_Save,
            };
        }
        public bool Save(EntryIndexModel model)
        {
            if (!HavePermission(ApplicationUser.Permissions.ClosingEntry_Save))
                return Fail(RequestState.NoPermission);

            if (LimitExceeded(UnitOfWork.Entries, RepositoryLimit.Fifty))
                return false;

            if (Settings.Revenues <= 0
                || Settings.Expenses <= 0
                || Settings.EarnsAndLosses <= 0
                || Settings.PastYearsEarnsAndLosses <= 0)
                return Fail(Messages.SpecialAccountsNotDeclared);

            var oldClosingEntries = UnitOfWork.Entries.GetByTypeAndYear(EntryType.Close, ApplicationUser.Year).ToList();

            var number = oldClosingEntries.FirstOrDefault()?.Number;

            UnitOfWork.Entries.RemoveRange(oldClosingEntries);

            var revenuesAccounts = Enumerable.ToList(UnitOfWork.AccountingManuals
                .GetWithChildsAndEntries(Settings.Revenues, Settings.SingleAnalyticalLevel));

            var expensesAccounts = Enumerable.ToList(UnitOfWork.AccountingManuals
                .GetWithChildsAndEntries(Settings.Expenses, Settings.SingleAnalyticalLevel));

            number = number ?? UnitOfWork.Entries.GetMaxNumber(ApplicationUser.EndOfYear);

            if (YearNotExistedOrClosed(ApplicationUser.Year))
                return false;

            var closingEntry = Entry.NewClosingEntry(revenuesAccounts, expensesAccounts, ApplicationUser.Year, number.Value, Settings);

            if (closingEntry == null)
                return Fail(Messages.NoDataForClosingEntry);

            UnitOfWork.Entries.Add(closingEntry);

            if (!UnitOfWork.TryComplete(n => n.ClosingEntry_Save))
                return Fail(UnitOfWork.Message);

            if (!SaveDeportEntry())
                return false;

            var entries = UnitOfWork.Entries.GetByType(EntryType.Close)
                .Union(UnitOfWork.Entries.GetByType(EntryType.Deport));

            model.EntryGrid = entries.ToGrid();

            return SuccessCreate();
        }


        private bool SaveDeportEntry()
        {
            var nextYear = ApplicationUser.Year + 1;

            if (!UnitOfWork.FiscalYears.YearExisted(nextYear))
                UnitOfWork.FiscalYears.Add(new FiscalYear(nextYear));

            if (YearNotExistedOrClosed(nextYear))
                return false;

            var oldDeportEntries = UnitOfWork.Entries.GetByTypeAndYear(EntryType.Deport, nextYear).ToList();

            var number = oldDeportEntries.FirstOrDefault()?.Number;

            UnitOfWork.Entries.RemoveRange(oldDeportEntries);

            var earnsAndLossesAccount = UnitOfWork.AccountingManuals.GetManualEntries(Settings.EarnsAndLosses);

            if (earnsAndLossesAccount == null)
                return Fail(Messages.NoDataForClosingEntry);

            var pastYearEarnsAndLossesAccount = UnitOfWork.AccountingManuals.GetManualEntries(Settings.PastYearsEarnsAndLosses);

            if (pastYearEarnsAndLossesAccount == null)
                return Fail(Messages.NoDataForClosingEntry);

            number = number ?? UnitOfWork.Entries.GetMaxNumber(new DateTime(nextYear, 1, 1));

            var deportEntry =
                Entry.NewDeportEntry(earnsAndLossesAccount, pastYearEarnsAndLossesAccount, ApplicationUser.Year, number.Value);

            if (deportEntry == null)
                return Fail(Messages.NoDataForClosingEntry);

            UnitOfWork.Entries.Add(deportEntry);

            return UnitOfWork.TryComplete(n => n.ClosingEntry_Save) || Fail(UnitOfWork.Message);
        }
    }
}