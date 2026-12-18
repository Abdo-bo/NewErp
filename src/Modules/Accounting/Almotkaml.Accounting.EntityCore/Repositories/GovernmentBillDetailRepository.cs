using System;
using System.Collections.Generic;
using System.Linq;
using Almotkaml.Accounting.Domain;
using Almotkaml.Accounting.Repository;
using Microsoft.EntityFrameworkCore;

namespace Almotkaml.Accounting.EntityCore.Repositories
{
    public class GovernmentBillDetailRepository : Repository<GovernmentBillDetail>, IGovernmentBillDetailRepository
    {
        private AccountingDbContext DbContext { get; }

        internal GovernmentBillDetailRepository(AccountingDbContext dbContext, UnitOfWork unitOfWork)
            : base(dbContext)
        {
            DbContext = dbContext;
        }

        //public IEnumerable<GovernmentCustodyDetail> GetBy(DateTime dateFrom, DateTime dateTo, int accountingManualId)
        //    => DbContext.GovernmentCustodyDetails
        //        .Include(b => b.GovernmentCustody)
        //        .ThenInclude(b => b.CreditAccount)
        //        .Include(b => b.GovernmentCustody)
        //        .ThenInclude(b => b.CustodyAccount)
        //        .Include(d => d.Authorization)
        //        .Include(d => d.DebtAccount)
        //        .Where(
        //            d =>
        //                d.GovernmentCustody.Date.Date >= dateFrom
        //                && d.GovernmentCustody.Date.Date <= dateTo
        //                && d.DebtAccountId == accountingManualId);

        //public IEnumerable<GovernmentCustodyDetail> GetNonReconciled(DateTime dateTo, int accountingManualId)
        //{
        //    var ReconicelBond = DbContext.BankReconciliationDetails
        //      .Include(b => b.BankReconciliation)
        //      .Where(d => d.BankReconciliation.DateTo <= dateTo.Date
        //      && d.BankReconciliation.BankAccountId == accountingManualId);

        //    return DbContext.GovernmentCustodyDetails
        //        .Include(b => b.GovernmentCustody)
        //        .ThenInclude(b => b.CreditAccount)
        //        .Include(b => b.GovernmentCustody)
        //        .ThenInclude(b => b.CustodyAccount)
        //        .Include(d => d.Authorization)
        //        .Include(d => d.DebtAccount)
        //        .Where(
        //            d =>
        //                d.GovernmentCustody.Date.Date <= dateTo.Date && d.IsReconciled == false &&
        //                d.DebtAccountId == accountingManualId)
        //        .Where(x => !ReconicelBond.Any(e => e.BondNumber.Equals(x.BondNumber)));
        //}
      

        //public bool BondNumberExisted(string bondNumber, long idToExcept)
        //    => DbContext.GovernmentBills
        //        .Any(
        //            b =>
        //                b.BondNumber.ToString() == bondNumber ||
        //                (b.DebtBondNumber == bondNumber && b.GovernmentBillId != idToExcept))
        //       || DbContext.GovernmentCustodies
        //           .Any(b => b.BondNumber.ToString() == bondNumber)
        //       || DbContext.GovernmentCustodyDetails
        //           .Any(b => b.BondNumber.ToString() == bondNumber)
        //       || DbContext.BillBonds
        //           .Any(b => b.BondNumber.ToString() == bondNumber)
        //       || DbContext.BillBondDetails
        //           .Any(b => b.BondNumber.ToString() == bondNumber)
        //       || DbContext.BillCashDetails
        //           .Any(b => b.BondNumber.ToString() == bondNumber)
        //       || DbContext.ReceiptBonds
        //           .Any(r => r.BondNumber == bondNumber)
        //       || DbContext.ReceiptBondDetails
        //           .Any(r => r.BondNumber == bondNumber)
        //       || DbContext.ReceiptCashDetails
        //           .Any(r => r.BondNumber == bondNumber)
        //       || DbContext.PastSuspendedBonds
        //           .Any(p => p.BondNumber == bondNumber)
        //       || DbContext.PastSuspendedBonds
        //           .Any(p => p.BondNumber == bondNumber)
        //       || DbContext.EntryDetails
        //                .Any(e => e.BondNumber.ToString() == bondNumber);
    }
}