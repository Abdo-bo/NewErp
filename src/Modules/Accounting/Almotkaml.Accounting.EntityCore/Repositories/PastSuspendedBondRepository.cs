using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using Almotkaml.Accounting.Domain;
using Almotkaml.Accounting.Repository;
using Microsoft.EntityFrameworkCore;

namespace Almotkaml.Accounting.EntityCore.Repositories
{
    public class PastSuspendedBondRepository : Repository<PastSuspendedBond>, IPastSuspendedBondRepository
    {
        private AccountingDbContext DbContext { get; }

        public PastSuspendedBondRepository(AccountingDbContext dbContext) : base(dbContext)
        {
            DbContext = dbContext;
        }

        public IEnumerable<PastSuspendedBond> GetByBankAccountId(int bankAccountId)
            => DbContext.PastSuspendedBonds
                .Include(p => p.BankAccount)
                .Where(p => p.BankAccountId == bankAccountId);

        public IEnumerable<PastSuspendedBond> GetBy(DateTime dateFrom, DateTime dateTo, int accountingManualId)
            => DbContext.PastSuspendedBonds
                .Include(b => b.BankAccount)
                .Where(
                    b =>
                        b.Date.Date >= dateFrom
                        && b.Date.Date <= dateTo
                        && b.BankAccountId == accountingManualId);

        public IEnumerable<PastSuspendedBond> GetBy( DateTime dateTo, int accountingManualId)
        {
            var ReconicelBond = DbContext.BankReconciliationDetails
                .Include(b => b.BankReconciliation)
                .Where(d => d.BankReconciliation.DateTo <= dateTo.Date);

            return DbContext.PastSuspendedBonds
                .Include(b => b.BankAccount)
                 .Where(x => !ReconicelBond.Any(e => e.BondNumber.ToString().Equals(x.BondNumber)))
                .Where(
                    d =>
                        d.Date.Date <= dateTo.Date
                        && d.BankAccountId == accountingManualId);

        }

        public IEnumerable<PastSuspendedBond> GetNonReconciled(DateTime dateTo, int accountingManualId)
        {
            var ReconicelBond = DbContext.BankReconciliationDetails
                .Include(b=>b.BankReconciliation)
                .Where(d=> d.BankReconciliation.DateTo <= dateTo.Date
                 && d.BankReconciliation.BankAccountId == accountingManualId);

            return DbContext.PastSuspendedBonds
                .Include(b => b.BankAccount)
                 .Where(x => !ReconicelBond.Any(e => e.BondNumber.ToString().Equals(x.BondNumber)))
                .Where(
                    d =>
                        d.Date.Date <= dateTo.Date
                        //&& d.IsReconciled == false
                        && d.BankAccountId == accountingManualId);
                        
        }
        public bool BondNumberExisted(string bondNumber, int idToExcept)
            => DbContext.GovernmentBills
                .Any(b => b.BondNumber.ToString() == bondNumber || b.DebtBondNumber == bondNumber)
               || DbContext.GovernmentCustodies
                   .Any(b => b.BondNumber.ToString() == bondNumber)
               || DbContext.GovernmentCustodyDetails
                   .Any(b => b.BondNumber == bondNumber)
               || DbContext.BillBonds
                   .Any(b => b.BondNumber.ToString() == bondNumber)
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
               || DbContext.CanceledBondes
                   .Any(p => p.BondNumber == bondNumber)
               || DbContext.EntryDetails
                        .Any(e => e.BondNumber.ToString() == bondNumber);
    }
}