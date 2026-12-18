using Almotkaml.Accounting.Domain;
using Almotkaml.Accounting.Repository;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Almotkaml.Accounting.EntityCore.Repositories
{
    public class EntryDetailRepository : Repository<EntryDetail>, IEntryDetailRepository
    {
        private AccountingDbContext Context { get; }
        public UnitOfWork UnitOfWork { get; }

        internal EntryDetailRepository(AccountingDbContext context, UnitOfWork unitOfWork) : base(context)
        {
            Context = context;
            UnitOfWork = unitOfWork;
        }

        public EntryDetail GetDetailWithHeader(long detailId)
        {
            return Context.EntryDetails
                .Include(d => d.Entry)
                .Include(d => d.CostCenter)
                .FirstOrDefault(d => d.EntryDetailId == detailId);
        }

        public decimal GetTransferedBalanceForManual(int accountingManualId, DateTime dateTime)
        {
            if (IsAnalyticalAccount(accountingManualId))
                return PrivateGetTransferedBalanceForManual(accountingManualId, dateTime);

            var accounts = UnitOfWork.AccountingManuals.GetChildrenFromManual(accountingManualId).ToList();

            decimal debt = 0;
            decimal credit = 0;

            foreach (var account in accounts)
            {
                debt += Context.EntryDetails
                    .Where(
                        d =>
                            d.Entry.Date.Date < dateTime.Date && d.AccountingManualId == account.AccountingManualId &&
                            d.Entry.IsDeported)
                    .Sum(d => d.Debt);

                credit += Context.EntryDetails
                    .Where(
                        d =>
                            d.Entry.Date.Date < dateTime.Date && d.AccountingManualId == account.AccountingManualId &&
                            d.Entry.IsDeported)
                    .Sum(d => d.Credit);
            }

            return debt - credit;
        }

        public IEnumerable<EntryDetail> GetDetailsByManualId(int accountingManualId, DateTime dateFrom, DateTime dateTo)
            => GetDetailsByManualId(accountingManualId, dateFrom, dateTo, EntryType.Unknown);

        public IEnumerable<EntryDetail> GetDetailsByManualId(int accountingManualId, DateTime dateFrom, DateTime dateTo, EntryType type)
        {
            if (IsAnalyticalAccount(accountingManualId))
                return PrivateGetDetailsByManualId(accountingManualId, dateFrom, dateTo, type);

            var childManuals = UnitOfWork.AccountingManuals.GetChildrenFromManual(accountingManualId).ToList();

            var entryDetails = new List<EntryDetail>();

            foreach (var childManual in childManuals)
            {
                var details = PrivateGetDetailsByManualId(childManual.AccountingManualId, dateFrom, dateTo, type);
                entryDetails.AddRange(details);
            }

            return entryDetails.OrderBy(d => d.Entry.Date)
                .ThenBy(d => d.Entry.Number)
                .ThenBy(d => d.EntryDetailId);
        }

        //private IEnumerable<AccountingManual> GetAnalyticalAccounts(int accountingManualId)
        //{
        //    var accountingManual = Context.AccountingManuals.Find(accountingManualId);

        //    var maxDigits = Context.AccountingLevels.Max(l => l.Digits);

        //    return Context.AccountingManuals
        //        .Where(a => a.Number.StartsWith(accountingManual.Number) && a.Number.Length >= maxDigits)
        //        .ToList();
        //}

        public IEnumerable<EntryDetail> GetNonReconciled(DateTime dateTo, int accountingManualId)
        {
            var ReconicelBond = Context.BankReconciliationDetails
             .Include(b => b.BankReconciliation)
             .Where(d => d.BankReconciliation.DateTo <= dateTo.Date
             && d.BankReconciliation.BankAccountId == accountingManualId);

            return Context.EntryDetails
                .Include(b => b.Entry)
                .Include(b => b.AccountingManual)
                .Where(
                    d =>
                        d.Entry.Date.Date <= dateTo.Date
                    && d.AccountingManualId == accountingManualId).Where(x => !ReconicelBond.Any(e => e.BondNumber.Equals(x.BondNumber)));
        }

        public bool DocumentNumberExisted(string documentNumber) => Context.EntryDetails
            .Any(d => d.DocumentNumber == documentNumber);

        public bool DocumentNumberExisted(string documentNumber, long entryDetailId) => Context.EntryDetails
            .Any(d => d.DocumentNumber == documentNumber && d.EntryDetailId != entryDetailId);


        private IEnumerable<EntryDetail> PrivateGetDetailsByManualId(int accountingManualId, DateTime dateFrom, DateTime dateTo, EntryType type)
        {
            var entryDetails = Context.EntryDetails
                .Include(d => d.Entry)
                .Include(d => d.CostCenter)
                .Include(e => e.AccountingManual)
                .Where(
                    d =>
                        d.AccountingManualId == accountingManualId
                        && d.Entry.IsDeported
                        && d.Entry.Date.Date >= dateFrom.Date
                        && d.Entry.Date.Date <= dateTo.Date
                );

            return type != EntryType.Unknown ? entryDetails.Where(d => d.Entry.Type == type) : entryDetails;
        }
        private decimal PrivateGetTransferedBalanceForManual(int accountingManualId, DateTime dateTime)
        {
            var debt = Context.EntryDetails
                .Where(
                    d =>
                        d.Entry.Date.Date < dateTime.Date && d.AccountingManualId == accountingManualId &&
                        d.Entry.IsDeported)
                .Sum(d => d.Debt);

            var credit = Context.EntryDetails
                .Where(
                    d =>
                        d.Entry.Date.Date < dateTime.Date && d.AccountingManualId == accountingManualId &&
                        d.Entry.IsDeported)
                .Sum(d => d.Credit);

            return debt - credit;
        }

        public bool IsAnalyticalAccount(int accountingManualId)
        {
            var level = Context.AccountingLevels.OrderByDescending(l => l.Digits).First();

            var manual = Context.AccountingManuals.Find(accountingManualId);
            // add by ali alherbade 22-10-2019
            // ÌáÈ ÍÓÇÈÇÊ ÇáÇÈäÇÁ
            var childManuals = UnitOfWork.AccountingManuals.GetChildrenFromManual(accountingManualId).ToList();
            // ÇáÊÍÞÞ ãä Çäå ÍÓÇÈ ÊÍáíáí æáÇ íæÌÏ áÏíå ÍÓÇÈÇÊ ÇÈäÇÁ
            if (childManuals.Count == 0)
                return true;
            //
            return manual?.AccountingLevelId == level.AccountingLevelId;
        }
        public bool BondNumberExisted(long bondNumber, long idToExcept)
        {
            var stringBondNumber = bondNumber.ToString();

            return Context.EntryDetails
                        .Any(b =>
                        (b.BondNumber == bondNumber && b.AccountingManualId != idToExcept) )
                    || Context.GovernmentBills
                    .Any(b =>
                        (b.BondNumber == bondNumber) ||
                        b.DebtBondNumber == stringBondNumber)
                   || Context.GovernmentCustodies
                       .Any(b => b.BondNumber == bondNumber)
                   || Context.GovernmentCustodyDetails
                       .Any(b => b.BondNumber == stringBondNumber)
                   || Context.BillBonds
                       .Any(b => b.BondNumber == bondNumber)
                   || Context.BillBondDetails
                       .Any(b => b.BondNumber == stringBondNumber)
                   || Context.BillCashDetails
                       .Any(b => b.BondNumber == stringBondNumber)
                   || Context.ReceiptBonds
                       .Any(r => r.BondNumber == stringBondNumber)
                   || Context.ReceiptBondDetails
                       .Any(r => r.BondNumber == stringBondNumber)
                   || Context.ReceiptCashDetails
                       .Any(r => r.BondNumber == stringBondNumber)
                   || Context.PastSuspendedBonds
                       .Any(p => p.BondNumber == stringBondNumber)
                   || Context.CanceledBondes
                       .Any(p => p.BondNumber == stringBondNumber);
        }
    }
}