using Almotkaml.Accounting.Domain;
using Almotkaml.Accounting.Repository;
using Almotkaml.Accounting.Repository.Dtos;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Almotkaml.Accounting.EntityCore.Repositories
{
    public class SaleInvoiceRepository : Repository<SaleInvoice>, ISaleInvoiceRepository
    {
        private AccountingDbContext Context { get; }
        internal SaleInvoiceRepository(AccountingDbContext context, UnitOfWork unitOfWork) : base(context)
        {
            Context = context;
        }

        //public IEnumerable<SaleInvoice> GetByDate(DateTime dateFrom, DateTime dateTo) => Context.SaleInvoices
        //    .Include(b => b.ToAccountingManual)
        //    .ThenInclude(b => b.CostCenter)
        //    .ThenInclude(b => b.FromAccountingManual)
        //    .Where(b => b.Date >= dateFrom && b.Date <= dateTo)
        //    .OrderBy(b => b.Date)
        //    .ThenBy(b => b.Number);

        //public IEnumerable<SaleInvoice> GetBy(DateTime dateFrom, DateTime dateTo, int accountingManualId)
        //    => Context.SaleInvoices
        //        .Where(
        //            b =>
        //                b.Date.Date >= dateFrom
        //                && b.Date.Date <= dateTo
        //                && b.ToAccountingManualId == accountingManualId)
        //        .OrderBy(b => b.Date)
        //        .ThenBy(b => b.Number);

        //public IEnumerable<SaleInvoice> GetNonReconciled(DateTime dateTo, int accountingManualId)
        //    => Context.SaleInvoices
        //            .Where(d => d.Date.Date <= dateTo.Date && d.IsReconciled == false && d.ToAccountingManualId == accountingManualId)
        //            .OrderBy(b => b.Date)
        //            .ThenBy(b => b.Number);

        //public IEnumerable<SaleInvoice> GetByDate(DateTime date) => Context.SaleInvoices
        //    .Include(b => b.ToAccountingManual)
        //    .Include(b => b.SaleInvoiceDetails)
        //    .Where(b => b.Date == date.Date)
        //    .OrderBy(b => b.Date)
        //    .ThenBy(b => b.Number);

        public IEnumerable<SaleInvoice> GetBills() => GetBills(true);

        public IEnumerable<SaleInvoice> GetBills(bool isClosed) => Context.SaleInvoices
            .Include(b => b.CreditAccount)
            .Include(b => b.DebtAccount)
            .Include(b => b.Entry)
            .Where(b => b.IsClosed == isClosed)
            .OrderBy(b => b.Date)
            .ThenBy(b => b.Number);

        public IEnumerable<SaleInvoice> GetById(long SaleInvoiceId) => Context.SaleInvoices
       .Include(b => b.CreditAccount)
      .Include(b => b.DebtAccount)
      .Include(b => b.Entry)
      .Where(b => b.saleinvoiceId == SaleInvoiceId)
      .OrderBy(b => b.Date)
      .ThenBy(b => b.Number);

        //public IEnumerable<SaleInvoice> GetClosedBills() => GetClosedBills(true);

        //public IEnumerable<SaleInvoice> GetClosedBills(bool isDeported) => Context.SaleInvoices
        //    .Include(b => b.ToAccountingManual)
        //    .Include(b => b.Entry)
        //    .Where(b => b.IsClosed && b.Entry.IsDeported == isDeported)
        //    .OrderBy(b => b.Date)
        //    .ThenBy(b => b.Number);

        public SaleInvoice GetWithDetailsById(long SaleInvoiceId) => Context.SaleInvoices
            .Include(b => b.CreditAccount)
            .Include(b => b.DebtAccount)
            .Include(b => b.Entry)
            .ThenInclude(e => e.EntryDetails)
            .ThenInclude(d => d.CostCenter)
            .FirstOrDefault(b => b.saleinvoiceId == SaleInvoiceId)
            ;

        public IEnumerable<SaleInvoice> GetBy(DocumentSearchDto searchDto)
        {

            var SaleInvoices = Context.SaleInvoices
                .Include(b => b.CreditAccount)
            .Include(b => b.DebtAccount)
            .Include(b => b.Entry)
            .ThenInclude(e => e.EntryDetails)
            .ThenInclude(d => d.CostCenter)
                .Where(b => b.Date.Date >= searchDto.DateFrom.Date && b.Date.Date <= searchDto.DateTo.Date && b.IsClosed);

            if (searchDto.AccountId > 0)
                SaleInvoices = SaleInvoices.Where(g => g.DebtAccountId == searchDto.AccountId);

            if (searchDto.State == EntryState.All)
                return SaleInvoices;

            var deported = searchDto.State == EntryState.Deported;

            return SaleInvoices.Where(e => e.Entry.IsDeported == deported)
                .OrderBy(b => b.Date)
                .ThenBy(b => b.Number);
        }

        public long GetMaxNumber() => Context.SaleInvoices.Max(b => b.Number) + 1;
        //public int NewBillsCount() => Context.SaleInvoices.Count(b => !b.IsClosed);
        //public bool BondNumberExisted(long bondNumber, long idToExcept)
        //{
        //    var stringBondNumber = bondNumber.ToString();

        //    return Context.GovernmentBills
        //        .Any(b => b.BondNumber == bondNumber || b.DebtBondNumber == stringBondNumber)
        //           || Context.GovernmentCustodies
        //               .Any(b => b.BondNumber == bondNumber)
        //           || Context.GovernmentCustodyDetails
        //               .Any(b => b.BondNumber == stringBondNumber)
        //           || Context.SaleInvoices
        //               .Any(b => b.BondNumber == bondNumber && b.SaleInvoiceId != idToExcept)
        //           || Context.SaleInvoiceDetails
        //               .Any(b => b.BondNumber == stringBondNumber)
        //           || Context.BillCashDetails
        //               .Any(b => b.BondNumber == stringBondNumber)
        //           || Context.ReceiptBonds
        //               .Any(r => r.BondNumber == stringBondNumber)
        //           || Context.ReceiptBondDetails
        //               .Any(r => r.BondNumber == stringBondNumber)
        //           || Context.ReceiptCashDetails
        //               .Any(r => r.BondNumber == stringBondNumber)
        //           || Context.PastSuspendedBonds
        //               .Any(p => p.BondNumber == stringBondNumber)
        //           || Context.CanceledBondes
        //               .Any(p => p.BondNumber == stringBondNumber)
        //           || Context.EntryDetails
        //                .Any(e => e.BondNumber == bondNumber);
        //}

        //public SaleInvoice GetByBondNumber(long bondNumber, int accountingManualId)
        //    => Context.SaleInvoices.SingleOrDefault(
        //        r => r.BondNumber == bondNumber && r.ToAccountingManualId == accountingManualId);

        //public IEnumerable<SaleInvoice> GetByBondNumberOrBankSaleInvoice(long bondNumber, int accountingManualId)
        //   => Context.SaleInvoices.Include(g => g.SaleInvoiceDetails)
        //    .Include(b => b.ToAccountingManual).Where(
        //      r => r.BondNumber == bondNumber && r.ToAccountingManualId == accountingManualId );

    }
}