using Almotkaml.Accounting.Domain;
using Almotkaml.Accounting.EntityCore.Resources;
using Almotkaml.Accounting.Repository;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Almotkaml.Accounting.EntityCore.Repositories
{
    public class FiscalYearsRepository : Repository<FiscalYear>, IFiscalYearRepository
    {
        private AccountingDbContext Context { get; }
        private readonly UnitOfWork _unitOfWork;

        internal FiscalYearsRepository(AccountingDbContext context, UnitOfWork unitOfWork)
            : base(context)
        {
            Context = context;
            _unitOfWork = unitOfWork;
        }

        public override IEnumerable<FiscalYear> GetAll()
            => Context.FiscalYears.OrderBy(f => f.Year);

        public bool YearExisted(int year) => Context.FiscalYears.Any(f => f.Year == year);

        public bool IsReadyToClose(int year, ISettings settings)
        {
            Check.NotNull(settings, nameof(settings));

            if (!BalanceIsZero(year, settings))
                return false;

            if (Context.Entries.Any(e => e.Date.Year == year && e.IsDeported == false))
            {
                _unitOfWork.Message = Messages.ShouldDeportEntries;
                return false;
            }

            if (Context.ReceiptBonds.Any(r => r.Date.Year == year && r.IsClosed == false))
            {
                _unitOfWork.Message = Messages.ShouldCloseReceiptBond;
                return false;
            }
            if (Context.ReceiptCashes.Any(r => r.Date.Year == year && r.IsClosed == false))
            {
                _unitOfWork.Message = Messages.ShouldCloseReceiptCash;
                return false;
            }
            if (Context.BillBonds.Any(b => b.Date.Year == year && b.IsClosed == false))
            {
                _unitOfWork.Message = Messages.ShouldCloseBillBond;
                return false;
            }
            if (Context.BillCashes.Any(b => b.Date.Year == year && b.IsClosed == false))
            {
                _unitOfWork.Message = Messages.ShouldCloseBillCash;
                return false;
            }

            if (Context.Custodies.Any(c => c.Date.Year == year && c.IsClosed == false))
            {
                _unitOfWork.Message = Messages.ShouldCloseCustodies;
                return false;
            }

            return true;
        }

        public bool IsEmpty(int year) => !Context.Entries.Any(e => e.Date.Year == year);

        public bool YearNotExistedOrClosed(int year)
            => !Context.FiscalYears.Any(f => f.Year == year && f.IsClosed == false);

        private bool BalanceIsZero(int year, ISettings settings)
        {
            var expenses = settings.Expenses;
            var revenues = settings.Revenues;

            if (expenses <= 0 || revenues <= 0)
                return true;

            var expensesAccount = Context.AccountingManuals.Find(expenses);

            if (expensesAccount == null)
                return true;

            var revenuesAccount = Context.AccountingManuals.Find(revenues);

            if (revenuesAccount == null)
                return true;

            var maxDigits = Context.AccountingLevels.OrderByDescending(l => l.Digits).First().Digits;
            var beginOfYear = new DateTime(year, 1, 1);
            var endOfYear = new DateTime(year, 12, 31);


            if (!Context.Entries.Any(e => e.Type == EntryType.Close && e.Date.Year == year))
                return true;

            var expensesAccounts = Context.AccountingManuals
                .Include(a => a.EntryDetails)
                .Where(a => a.Number.StartsWith(expensesAccount.Number) && a.Number.Length >= maxDigits);

            if (expensesAccounts.Sum(e => e.GetTotalCredit(beginOfYear, endOfYear))
                != expensesAccounts.Sum(e => e.GetTotalDebt(beginOfYear, endOfYear)))
            {
                _unitOfWork.Message = Messages.ClosingEntryShouldUpdated;
                return false;
            }

            var revenuesAccounts = Context.AccountingManuals
                .Include(a => a.EntryDetails)
                .Where(a => a.Number.StartsWith(expensesAccount.Number) && a.Number.Length >= maxDigits);

            if (revenuesAccounts.Sum(e => e.GetTotalCredit(beginOfYear, endOfYear))
                != revenuesAccounts.Sum(e => e.GetTotalDebt(beginOfYear, endOfYear)))
            {
                _unitOfWork.Message = Messages.ClosingEntryShouldUpdated;
                return false;
            }

            return true;
        }
    }
}