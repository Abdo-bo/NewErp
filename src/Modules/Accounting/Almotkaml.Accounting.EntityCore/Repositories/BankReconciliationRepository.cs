using System;
using System.Collections.Generic;
using System.Linq;
using Almotkaml.Accounting.Domain;
using Almotkaml.Accounting.Repository;
using Microsoft.EntityFrameworkCore;
using Almotkaml.Accounting.Resources;

namespace Almotkaml.Accounting.EntityCore.Repositories
{
    public class BankReconciliationRepository : Repository<BankReconciliation>, IBankReconciliationRepository
    {
        private readonly UnitOfWork _unitOfWork;
        public AccountingDbContext DbContext { get; }

        public BankReconciliationRepository(AccountingDbContext dbContext, UnitOfWork unitOfWork) : base(dbContext)
        {
            _unitOfWork = unitOfWork;
            DbContext = dbContext;
        }

        public IEnumerable<BankReconciliation> GetWithAccounts()
            => DbContext.BankReconciliations
                .Include(b => b.BankAccount);

        public IEnumerable<BankReconciliation> GetByBankAccountId(int bankAccountId)
            => DbContext.BankReconciliations
                .Include(b => b.BankAccount)
                .Where(b => b.BankAccountId == bankAccountId);

        public BankReconciliation GetWithDetails(int bankReconciliationId)
            => DbContext.BankReconciliations
                .Include(b => b.BankReconciliationDetails)
                .FirstOrDefault(b => b.BankReconciliationId == bankReconciliationId);

        public BankReconciliation GetLastDurationBalance(DateTime dateTo)
          => DbContext.BankReconciliations
              .Include(b => b.BankReconciliationDetails)
              .LastOrDefault(b => b.DateTo <= dateTo);

        public BankReconciliation GetLastDurationBalance(DateTime dateTo, int bankReconciliationId)
     => DbContext.BankReconciliations
         .Include(b => b.BankReconciliationDetails)
         .LastOrDefault(b => b.DateTo <= dateTo
                       && b.BankAccountId == bankReconciliationId);

        public int CountReconcilables(ISettings settings)
        {
            var accountingManuals = _unitOfWork.AccountingManuals
                .GetChildrenFromManual(settings.Banks)
                .ToList();

            return accountingManuals.Aggregate(0, (current, manual)
                => current + DbContext.BillBonds
                    .Count(d => d.ToAccountingManualId == manual.AccountingManualId)
                   + DbContext.BillBondDetails
                       .Count(d => d.FromAccountingManualId == manual.AccountingManualId)
                   + DbContext.BillCashDetails
                       .Count(d => d.FromAccountingManualId == manual.AccountingManualId)
                   + DbContext.ReceiptBonds
                       .Count(d => d.FromAccountingManualId == manual.AccountingManualId)
                   + DbContext.ReceiptBondDetails
                       .Count(d => d.ToAccountingManualId == manual.AccountingManualId)
                   + DbContext.ReceiptCashDetails
                       .Count(d => d.ToAccountingManualId == manual.AccountingManualId)
                   + DbContext.GovernmentCustodies
                       .Count(d => d.CreditAccountId == manual.AccountingManualId)
                   + DbContext.GovernmentCustodyDetails
                       .Count(d => d.DebtAccountId == manual.AccountingManualId)
                   + DbContext.GovernmentBills
                       .Count(d => d.DebtAccountId == manual.AccountingManualId)
                   + DbContext.GovernmentBills
                       .Count(d => d.CreditAccountId == manual.AccountingManualId)
                   + DbContext.PastSuspendedBonds
                       .Count(d => d.BankAccountId == manual.AccountingManualId));
        }

        public int CountUnReconciliated(ISettings settings)
        {
            var accountingManuals = _unitOfWork.AccountingManuals
                .GetChildrenFromManual(settings.Banks)
                .ToList();

            return accountingManuals.Aggregate(0, (current, manual)
                => current + DbContext.BillBonds
                    .Count(d => d.IsReconciled == false && d.ToAccountingManualId == manual.AccountingManualId)
                   + DbContext.BillBondDetails
                       .Count(d => d.IsReconciled == false && d.FromAccountingManualId == manual.AccountingManualId)
                   + DbContext.BillCashDetails
                       .Count(d => d.IsReconciled == false && d.FromAccountingManualId == manual.AccountingManualId)
                   + DbContext.ReceiptBonds
                       .Count(d => d.IsReconciled == false && d.FromAccountingManualId == manual.AccountingManualId)
                   + DbContext.ReceiptBondDetails
                       .Count(d => d.IsReconciled == false && d.ToAccountingManualId == manual.AccountingManualId)
                   + DbContext.ReceiptCashDetails
                       .Count(d => d.IsReconciled == false && d.ToAccountingManualId == manual.AccountingManualId)
                   + DbContext.GovernmentCustodies
                       .Count(d => d.IsReconciled == false && d.CreditAccountId == manual.AccountingManualId)
                   + DbContext.GovernmentCustodyDetails
                       .Count(d => d.IsReconciled == false && d.DebtAccountId == manual.AccountingManualId)
                   + DbContext.GovernmentBills
                       .Count(d => d.IsReconciled == false && d.DebtAccountId == manual.AccountingManualId)
                   + DbContext.GovernmentBills
                       .Count(d => d.IsReconciled == false && d.CreditAccountId == manual.AccountingManualId)
                   + DbContext.PastSuspendedBonds
                       .Count(d => d.IsReconciled == false && d.BankAccountId == manual.AccountingManualId));
        }

        public int CountReconcilables(int bankAccountId)
            => DbContext.BillBonds
                .Count(d => d.ToAccountingManualId == bankAccountId)
               + DbContext.BillBondDetails
                   .Count(d => d.FromAccountingManualId == bankAccountId)
               + DbContext.BillCashDetails
                   .Count(d => d.FromAccountingManualId == bankAccountId)
               + DbContext.ReceiptBonds
                   .Count(d => d.FromAccountingManualId == bankAccountId)
               + DbContext.ReceiptBondDetails
                   .Count(d => d.ToAccountingManualId == bankAccountId)
               + DbContext.ReceiptCashDetails
                   .Count(d => d.ToAccountingManualId == bankAccountId)
               + DbContext.GovernmentCustodies
                   .Count(d => d.CreditAccountId == bankAccountId)
               + DbContext.GovernmentCustodyDetails
                   .Count(d => d.DebtAccountId == bankAccountId)
               + DbContext.GovernmentBills
                   .Count(d => d.DebtAccountId == bankAccountId)
               + DbContext.GovernmentBills
                   .Count(d => d.CreditAccountId == bankAccountId)
               + DbContext.PastSuspendedBonds
                   .Count(d => d.BankAccountId == bankAccountId);

        public long GetNextBondNumber(int accountingManualId)
        {
            var maxFromBills = DbContext.GovernmentBills
                .Where(b => b.CreditAccountId == accountingManualId)
                .OrderByDescending(b => b.GovernmentBillId).FirstOrDefault()?.BondNumber ?? 0 + 1;

            var maxFromCustodies = DbContext.GovernmentCustodies
                .Where(b => b.CreditAccountId == accountingManualId)
                .OrderByDescending(b => b.GovernmentCustodyId).FirstOrDefault()?.BondNumber ?? 0 + 1;

            var max = maxFromCustodies > maxFromBills ? maxFromCustodies : maxFromBills;

            var accountingManual = DbContext.AccountingManuals.Find(accountingManualId);

            if (accountingManual == null)
                return 0;

            var bank = accountingManual.AsBank();

            var number = max < bank.BondBeginSequence ? bank.BondBeginSequence : max;
            var stringNumber = number.ToString();

            while (DbContext.GovernmentBills
                .Where(b => b.CreditAccountId == accountingManualId)
                .Any(b => b.BondNumber == number)
                   || DbContext.GovernmentCustodies
                       .Where(b => b.CreditAccountId == accountingManualId)
                       .Any(b => b.BondNumber == number)
                   || DbContext.CanceledBondes
                       .Where(c => c.AccountingManualId == accountingManualId)
                       .Any(c => c.BondNumber == stringNumber))
            {
                number++;
                stringNumber = number.ToString();
            }

            return number;
        }

        public bool BondNumberExisted(long bondNumber)
        {
            var stringBondNumber = bondNumber.ToString();

            return DbContext.GovernmentBills
                .Any(b => b.BondNumber == bondNumber || b.DebtBondNumber == stringBondNumber)
                   || DbContext.GovernmentCustodies
                       .Any(b => b.BondNumber == bondNumber)
                   || DbContext.GovernmentCustodyDetails
                       .Any(b => b.BondNumber == stringBondNumber)
                   || DbContext.BillBonds
                       .Any(b => b.BondNumber == bondNumber)
                   || DbContext.BillBondDetails
                       .Any(b => b.BondNumber == stringBondNumber)
                   || DbContext.BillCashDetails
                       .Any(b => b.BondNumber == stringBondNumber)
                   || DbContext.ReceiptBonds
                       .Any(r => r.BondNumber == stringBondNumber)
                   || DbContext.ReceiptBondDetails
                       .Any(r => r.BondNumber == stringBondNumber)
                   || DbContext.ReceiptCashDetails
                       .Any(r => r.BondNumber == stringBondNumber)
                       || DbContext.PastSuspendedBonds
                       .Any(p => p.BondNumber == stringBondNumber)
                   || DbContext.CanceledBondesTemp
                       .Any(p => p.BondNumber == stringBondNumber)
                   || DbContext.EntryDetails
                        .Any(e => e.BondNumber == bondNumber);
        }
        public string BondNumberExisted(long bondNumber,bool test)
        {
            var stringBondNumber = bondNumber.ToString();

            if (DbContext.GovernmentBills.Any(b => b.BondNumber == bondNumber || b.DebtBondNumber == stringBondNumber))
                return Titles.GovernmentBills;
            if (DbContext.GovernmentCustodies.Any(b => b.BondNumber == bondNumber))
                return Titles.GovernmentCustodies;
            if ( DbContext.GovernmentCustodyDetails.Any(b => b.BondNumber == stringBondNumber))
                return Titles.GovernmentCustodies;
            if ( DbContext.BillBonds .Any(b => b.BondNumber == bondNumber))
                return Titles.BillBonds;
            if ( DbContext.BillBondDetails .Any(b => b.BondNumber == stringBondNumber))
                return Titles.BillBonds;
            if ( DbContext.BillCashDetails.Any(b => b.BondNumber == stringBondNumber))
                return Titles.BillCashes;
            if ( DbContext.ReceiptBonds.Any(r => r.BondNumber == stringBondNumber))
                return Titles.ReceiptBonds ;
            if ( DbContext.ReceiptBondDetails .Any(r => r.BondNumber == stringBondNumber))
                return Titles.ReceiptBonds;
            if ( DbContext.ReceiptCashDetails.Any(r => r.BondNumber == stringBondNumber))
                return Titles.ReceiptCashes;
            if ( DbContext.PastSuspendedBonds .Any(p => p.BondNumber == stringBondNumber))
                return Titles.PastSuspendedBonds;
            if (DbContext.CanceledBondesTemp.Any(p => p.BondNumber == stringBondNumber))
                return Titles.CanceledBondesTemp;
            if (DbContext.EntryDetails.Any(p => p.BondNumber == bondNumber))
                return Titles.MnualEntry;

            return null;
        }
        public bool BondNumberExisted(string bondNumber)
        {
            var value = ToLong(bondNumber);

            return DbContext.GovernmentBills
                .Any(b => b.BondNumber == value || b.DebtBondNumber == bondNumber)
                   || DbContext.GovernmentCustodies
                       .Any(b => b.BondNumber == value)
                   || DbContext.GovernmentCustodyDetails
                       .Any(b => b.BondNumber == bondNumber)
                   || DbContext.BillBonds
                       .Any(b => b.BondNumber == value)
                   || DbContext.BillBondDetails
                       .Any(b => b.BondNumber == bondNumber)
                   || DbContext.BillCashDetails
                       .Any(b => b.BondNumber == bondNumber)
                   || DbContext.ReceiptBonds
                       .Any(r => r.BondNumber == bondNumber)
                   || DbContext.ReceiptBondDetails
                       .Any(r => r.BondNumber == bondNumber)
                   || DbContext.ReceiptCashDetails
                       .Any(r => r.BondNumber == bondNumber)
                   || DbContext.PastSuspendedBonds
                       .Any(p => p.BondNumber == bondNumber)
                   || DbContext.EntryDetails
                        .Any(e => e.BondNumber.ToString() == bondNumber);
        }

        public bool BondNumberExisted(string bondNumber, int idToExcept)
        {
            var value = ToLong(bondNumber);

            return DbContext.GovernmentBills
                .Any(b => b.BondNumber == value || b.DebtBondNumber == bondNumber)
                   || DbContext.GovernmentCustodies
                       .Any(b => b.BondNumber == value)
                   || DbContext.GovernmentCustodyDetails
                       .Any(b => b.BondNumber == bondNumber)
                   || DbContext.BillBonds
                       .Any(b => b.BondNumber == value)
                   || DbContext.BillBondDetails
                       .Any(b => b.BondNumber == bondNumber)
                   || DbContext.BillCashDetails
                       .Any(b => b.BondNumber == bondNumber)
                   || DbContext.ReceiptBonds
                       .Any(r => r.BondNumber == bondNumber)
                   || DbContext.ReceiptBondDetails
                       .Any(r => r.BondNumber == bondNumber)
                   || DbContext.ReceiptCashDetails
                       .Any(r => r.BondNumber == bondNumber)
                   || DbContext.PastSuspendedBonds
                       .Any(p => p.BondNumber == bondNumber && p.PastSuspendedBondId != idToExcept)
                   || DbContext.EntryDetails
                        .Any(e => e.BondNumber.ToString() == bondNumber);
        }

        public IEnumerable<IReconcilable> GetReconcilables(int bankAccountId, DateTime dateTo)
        {
            var list = new List<IReconcilable>();

            list.AddRange(DbContext.BillBonds
                .Include(d => d.BillBondDetails)
                .Where(
                    d =>
                        d.ToAccountingManualId == bankAccountId && d.Date.Date <= dateTo.Date));

            list.AddRange(DbContext.BillBondDetails
                .Where(
                    d =>
                        d.FromAccountingManualId == bankAccountId &&
                        d.BillBond.Date.Date <= dateTo.Date));

            list.AddRange(DbContext.BillCashDetails
                .Where(
                    d =>
                        d.FromAccountingManualId == bankAccountId &&
                        d.BillCash.Date.Date <= dateTo.Date));

            list.AddRange(DbContext.ReceiptBonds
                .Include(d => d.ReceiptBondDetails)
                .Where(
                    d =>
                        d.FromAccountingManualId == bankAccountId &&
                        d.Date.Date <= dateTo.Date));

            list.AddRange(DbContext.ReceiptBondDetails
                .Where(
                    d =>
                        d.ToAccountingManualId == bankAccountId &&
                        d.ReceiptBond.Date.Date <= dateTo.Date));

            list.AddRange(DbContext.ReceiptCashDetails
                .Where(
                    d =>
                        d.ToAccountingManualId == bankAccountId &&
                        d.ReceiptCash.Date.Date <= dateTo.Date));

            list.AddRange(DbContext.GovernmentCustodies
                .Include(d => d.GovernmentCustodyDetails)
                .Where(d => d.CreditAccountId == bankAccountId && d.Date.Date <= dateTo.Date));

            list.AddRange(DbContext.GovernmentCustodyDetails
                .Where(
                    d =>
                        d.DebtAccountId == bankAccountId &&
                        d.GovernmentCustody.Date.Date <= dateTo.Date));

            // to be tracked
            var governmentBills = DbContext.GovernmentBills
                .Where(d => d.DebtAccountId == bankAccountId && d.Date.Date <= dateTo.Date)
                .ToList();

            list.AddRange(governmentBills.Select(b => b.DebtPart));

            list.AddRange(DbContext.GovernmentBills
                .Where(d => d.CreditAccountId == bankAccountId && d.Date.Date <= dateTo.Date));

            list.AddRange(DbContext.PastSuspendedBonds
                .Where(d => d.BankAccountId == bankAccountId && d.Date.Date <= dateTo.Date));

            return list;
        }

        public IEnumerable<IReconcilable> GetReconcilables(int bankAccountId, DateTime dateFrom, DateTime dateTo)
        {
            var list = new List<IReconcilable>();

            list.AddRange(DbContext.BillBonds
                .Include(d => d.BillBondDetails)
                .Where(
                    d =>
                        ((d.Date.Date >= dateFrom.Date && d.IsReconciled) || (d.IsReconciled == false)) &&
                        d.ToAccountingManualId == bankAccountId && d.Date.Date <= dateTo.Date));

            list.AddRange(DbContext.BillBondDetails
                .Where(
                    d =>
                        ((d.BillBond.Date.Date >= dateFrom.Date && d.IsReconciled) || (d.IsReconciled == false)) &&
                        d.FromAccountingManualId == bankAccountId &&
                        d.BillBond.Date.Date <= dateTo.Date));

            list.AddRange(DbContext.BillCashDetails
                .Where(
                    d =>
                        ((d.BillCash.Date.Date >= dateFrom.Date && d.IsReconciled) || (d.IsReconciled == false)) &&
                        d.FromAccountingManualId == bankAccountId &&
                        d.BillCash.Date.Date <= dateTo.Date));

            list.AddRange(DbContext.ReceiptBonds
                .Include(d => d.ReceiptBondDetails)
                .Where(
                    d =>
                        ((d.Date.Date >= dateFrom.Date && d.IsReconciled) || (d.IsReconciled == false)) &&
                        d.FromAccountingManualId == bankAccountId &&
                        d.Date.Date <= dateTo.Date));

            list.AddRange(DbContext.ReceiptBondDetails
                .Where(
                    d =>
                        ((d.ReceiptBond.Date.Date >= dateFrom.Date && d.IsReconciled) || (d.IsReconciled == false)) &&
                        d.ToAccountingManualId == bankAccountId &&
                        d.ReceiptBond.Date.Date <= dateTo.Date));

            list.AddRange(DbContext.ReceiptCashDetails
                .Where(
                    d =>
                        ((d.ReceiptCash.Date.Date >= dateFrom.Date && d.IsReconciled) || (d.IsReconciled == false)) &&
                        d.ToAccountingManualId == bankAccountId &&
                        d.ReceiptCash.Date.Date <= dateTo.Date));

            list.AddRange(DbContext.GovernmentCustodies
                .Include(d => d.GovernmentCustodyDetails)
                .Where(
                    d =>
                        ((d.Date.Date >= dateFrom.Date && d.IsReconciled) || (d.IsReconciled == false)) &&
                        d.CreditAccountId == bankAccountId && d.Date.Date <= dateTo.Date));

            list.AddRange(DbContext.GovernmentCustodyDetails
                .Where(
                    d =>
                        ((d.GovernmentCustody.Date.Date >= dateFrom.Date && d.IsReconciled) || (d.IsReconciled == false)) &&
                        d.DebtAccountId == bankAccountId &&
                        d.GovernmentCustody.Date.Date <= dateTo.Date));

            // to be tracked
            var governmentBills = DbContext.GovernmentBills
                .Where(
                    d =>
                        ((d.Date.Date >= dateFrom.Date && d.IsReconciled) || (d.IsReconciled == false)) &&
                        d.DebtAccountId == bankAccountId && d.Date.Date <= dateTo.Date)
                .ToList();

            list.AddRange(governmentBills.Select(b => b.DebtPart));

            list.AddRange(DbContext.GovernmentBills
                .Where(
                    d =>
                        ((d.Date.Date >= dateFrom.Date && d.IsReconciled) || (d.IsReconciled == false)) &&
                        d.CreditAccountId == bankAccountId && d.Date.Date <= dateTo.Date));

            list.AddRange(DbContext.PastSuspendedBonds
                .Where(
                    d =>
                        ((d.Date.Date >= dateFrom.Date && d.IsReconciled) || (d.IsReconciled == false)) &&
                        d.BankAccountId == bankAccountId && d.Date.Date <= dateTo.Date));

            return list;
        }

        public IEnumerable<IReconcilable> GetByBondNumber(int bankAccountId, long? bondNumber, DateTime dateTo)
        {
            var list = new List<IReconcilable>();
            var stringBondNumber = bondNumber?.ToString();

            list.AddRange(DbContext.BillBonds
                .Include(d => d.BillBondDetails)
                .Where(
                    d =>
                        d.Date.Date <= dateTo.Date &&
                        d.ToAccountingManualId == bankAccountId && d.BondNumber == bondNumber));

            list.AddRange(DbContext.BillBondDetails
                .Where(
                    d =>
                        d.BillBond.Date.Date <= dateTo.Date &&
                        d.FromAccountingManualId == bankAccountId &&
                        d.BondNumber == stringBondNumber));

            list.AddRange(DbContext.BillCashDetails
                .Where(
                    d =>
                        d.BillCash.Date.Date <= dateTo.Date &&
                        d.FromAccountingManualId == bankAccountId && d.BondNumber == stringBondNumber));

            list.AddRange(DbContext.ReceiptBonds
                .Include(d => d.ReceiptBondDetails)
                .Where(
                    d =>
                        d.Date.Date <= dateTo.Date &&
                        d.FromAccountingManualId == bankAccountId &&
                        d.BondNumber == stringBondNumber));

            list.AddRange(DbContext.ReceiptBondDetails
                .Where(
                    d =>
                        d.ReceiptBond.Date.Date <= dateTo.Date &&
                        d.ToAccountingManualId == bankAccountId &&
                        d.BondNumber == stringBondNumber));

            list.AddRange(DbContext.ReceiptCashDetails
                .Where(
                    d =>
                        d.ReceiptCash.Date.Date <= dateTo.Date &&
                        d.ToAccountingManualId == bankAccountId && d.BondNumber == stringBondNumber));

            list.AddRange(DbContext.GovernmentCustodies
                .Include(d => d.GovernmentCustodyDetails)
                .Where(
                    d =>
                        d.Date.Date <= dateTo.Date &&
                        d.CreditAccountId == bankAccountId && d.BondNumber == bondNumber));

            list.AddRange(DbContext.GovernmentCustodyDetails
                .Where(
                    d =>
                        d.GovernmentCustody.Date.Date <= dateTo.Date &&
                        d.DebtAccountId == bankAccountId &&
                        d.BondNumber == stringBondNumber));

            // to be tracked
            var governmentBills = DbContext.GovernmentBills
                .Where(
                    d =>
                        d.Date.Date <= dateTo.Date &&
                        d.DebtAccountId == bankAccountId && d.DebtBondNumber == stringBondNumber)
                .ToList();

            list.AddRange(governmentBills.Select(b => b.DebtPart));

            list.AddRange(DbContext.GovernmentBills
                .Where(
                    d =>
                        d.Date.Date <= dateTo.Date &&
                        d.CreditAccountId == bankAccountId && d.BondNumber == bondNumber));

            list.AddRange(DbContext.PastSuspendedBonds
                .Where(
                    d =>
                        d.Date.Date <= dateTo.Date &&
                        d.BankAccountId == bankAccountId && d.BondNumber == stringBondNumber));


            list.AddRange(DbContext.CanceledBondes
                .Where(
                    d =>
                        d.Date.Date <= dateTo.Date &&
                        d.AccountingManualId == bankAccountId && d.BondNumber == stringBondNumber));

            return list;
        }

        public IEnumerable<IReconcilable> GetBondsByValue(int bankAccountId, decimal value, DateTime dateTo)
        {
            var list = new List<IReconcilable>();
            var absValue = value > 0 ? value * -1 : Math.Abs(value);

            list.AddRange(DbContext.BillBonds
                .Include(d => d.BillBondDetails)
                .Where(
                    d =>
                        d.Date.Date <= dateTo.Date &&
                        //d.IsReconciled == false &&
                        d.ToAccountingManualId == bankAccountId &&
                        (d.BillBondDetails.Sum(dd => dd.Value) == value ||
                         d.BillBondDetails.Sum(dd => dd.Value) == absValue)));

            list.AddRange(DbContext.BillBondDetails
                .Where(
                    d =>
                        d.BillBond.Date.Date <= dateTo.Date &&
                        //d.IsReconciled == false &&
                        d.FromAccountingManualId == bankAccountId &&
                        //d.BondNumber == null &&
                        (d.Value == value || d.Value == absValue)));

            list.AddRange(DbContext.BillCashDetails
                .Where(
                    d =>
                        d.BillCash.Date.Date <= dateTo.Date &&
                        //d.IsReconciled == false &&
                        d.FromAccountingManualId == bankAccountId &&
                        //d.BondNumber == null &&
                        (d.Value == value || d.Value == absValue)));

            list.AddRange(DbContext.ReceiptBonds
                .Include(d => d.ReceiptBondDetails)
                .Where(
                    d =>
                        d.Date.Date <= dateTo.Date &&
                        //d.IsReconciled == false &&
                        d.FromAccountingManualId == bankAccountId &&
                        //d.BondNumber == null &&
                        (d.ReceiptBondDetails.Sum(dd => dd.Value) == value ||
                         d.ReceiptBondDetails.Sum(dd => dd.Value) == absValue)));

            list.AddRange(DbContext.ReceiptBondDetails
                .Where(
                    d =>
                        //d.IsReconciled == false &&
                        d.ReceiptBond.Date.Date <= dateTo.Date &&
                        d.ToAccountingManualId == bankAccountId &&
                        //d.BondNumber == null &&
                        (d.Value == value || d.Value == absValue)));

            list.AddRange(DbContext.ReceiptCashDetails
                .Where(
                    d =>
                        d.ReceiptCash.Date.Date <= dateTo.Date &&
                        //d.IsReconciled == false &&
                        d.ToAccountingManualId == bankAccountId &&
                        //d.BondNumber == null &&
                        (d.Value == value || d.Value == absValue)));

            list.AddRange(DbContext.GovernmentCustodies
                .Include(d => d.GovernmentCustodyDetails)
                .Where(
                    d =>
                        d.Date.Date <= dateTo.Date &&
                        //d.IsReconciled == false &&
                        d.CreditAccountId == bankAccountId &&
                        //d.BondNumber == null &&
                        (d.GovernmentCustodyDetails.Sum(dd => dd.Value) == value ||
                         d.GovernmentCustodyDetails.Sum(dd => dd.Value) == absValue)));

            list.AddRange(DbContext.GovernmentCustodyDetails
                .Where(
                    d =>
                        d.GovernmentCustody.Date.Date <= dateTo.Date &&
                        //d.IsReconciled == false &&
                        d.DebtAccountId == bankAccountId &&
                        //d.BondNumber == null &&
                        (d.Value == value || d.Value == absValue)));

            // to be tracked
            var governmentBills = DbContext.GovernmentBills
                .Where(
                    d =>
                        d.Date.Date <= dateTo.Date &&
                        //d.DebtAccountIsReconciled == false &&
                        d.DebtAccountId == bankAccountId &&
                        //d.DebtBondNumber == null &&
                        (d.Value == value || d.Value == absValue))
                .ToList();

            list.AddRange(governmentBills.Select(b => b.DebtPart));

            list.AddRange(DbContext.GovernmentBills
                .Where(
                    d =>
                        d.Date.Date <= dateTo.Date &&
                        //d.IsReconciled == false &&
                        d.CreditAccountId == bankAccountId &&
                        //d.BondNumber == null &&
                        (d.ExtraValue != null && (d.Value + d.ExtraValue == value || d.Value + d.ExtraValue == absValue) ||
                        (d.ExtraValue == null && (d.Value == value || d.Value == absValue)))));

            list.AddRange(DbContext.PastSuspendedBonds
                .Where(
                    d =>
                        //d.IsReconciled == false &&
                        d.Date.Date <= dateTo.Date &&
                        d.BankAccountId == bankAccountId &&
                        //d.BondNumber == null &&
                        (d.Value == value || d.Value == absValue)));

            return list.FindAll(d => d.VirtualValue == value);
        }

        private static long? ToLong(string bondNumber)
        {
            long value;

            if (long.TryParse(bondNumber, out value))
                return value;

            return null;
        }
    }
}