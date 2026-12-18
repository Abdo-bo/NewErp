using Almotkaml.Accounting.Domain;
using Almotkaml.Accounting.Repository;
using Almotkaml.Accounting.Repository.Dtos;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Almotkaml.Accounting.EntityCore.Repositories
{
    public class ReceiptBondRepository : Repository<ReceiptBond>, IReceiptBondRepository
    {
        private AccountingDbContext Context { get; }
        internal ReceiptBondRepository(AccountingDbContext context, UnitOfWork unitOfWork) : base(context)
        {
            Context = context;
        }

        public IEnumerable<ReceiptBond> GetByDate(DateTime dateFrom, DateTime dateTo) => Context.ReceiptBonds
            .Include(b => b.FromAccountingManual)
            .Include(b => b.ReceiptBondDetails)
            .ThenInclude(b => b.CostCenter)
            .Include(b => b.ReceiptBondDetails)
            .ThenInclude(b => b.ToAccountingManual)
            .Where(b => b.Date >= dateFrom && b.Date <= dateTo)
            .OrderBy(b => b.Date)
            .ThenBy(b => b.Number);

        public IEnumerable<ReceiptBond> GetBy(DateTime dateFrom, DateTime dateTo, int accountingManualId)
            => Context.ReceiptBonds
                .Include(b => b.ReceiptBondDetails)
                .Where(
                    b =>
                        b.Date.Date >= dateFrom
                        && b.Date.Date <= dateTo
                        && b.FromAccountingManualId == accountingManualId)
                .OrderBy(b => b.Date)
                .ThenBy(b => b.Number);

        public IEnumerable<ReceiptBond> GetNonReconciled(DateTime dateTo, int accountingManualId)
            => Context.ReceiptBonds
                .Include(d => d.ReceiptBondDetails)
                .Where(d => d.Date.Date <= dateTo.Date && d.IsReconciled == false && d.FromAccountingManualId == accountingManualId)
                .OrderBy(b => b.Date)
                .ThenBy(b => b.Number);

        public IEnumerable<ReceiptBond> GetByDate(DateTime date) => Context.ReceiptBonds
            .Include(b => b.FromAccountingManual)
            .Include(b => b.ReceiptBondDetails)
            .Where(b => b.Date == date.Date)
            .OrderBy(b => b.Date)
            .ThenBy(b => b.Number);

        public IEnumerable<ReceiptBond> GetReceipts() => GetReceipts(true);

        public IEnumerable<ReceiptBond> GetReceipts(bool isClosed) => Context.ReceiptBonds
            .Include(b => b.FromAccountingManual)
            .Include(b => b.Entry)
            .Include(b => b.ReceiptBondDetails)
            .Where(b => b.IsClosed == isClosed)
            .OrderBy(b => b.Date)
            .ThenBy(b => b.Number);

        public IEnumerable<ReceiptBond> GetClosedReceipts() => GetClosedReceipts(true);

        public IEnumerable<ReceiptBond> GetClosedReceipts(bool isDeported) => Context.ReceiptBonds
            .Include(b => b.FromAccountingManual)
            .Include(b => b.Entry)
            .Where(b => b.IsClosed && b.Entry.IsDeported == isDeported)
            .OrderBy(b => b.Date)
            .ThenBy(b => b.Number);

        public ReceiptBond GetWithDetailsById(long receiptBondId) => Context.ReceiptBonds
            .Include(b => b.Entry)
            .ThenInclude(e => e.EntryDetails)
            .Include(b => b.ReceiptBondDetails)
            .ThenInclude(d => d.ToAccountingManual)
            .Include(b => b.ReceiptBondDetails)
            .ThenInclude(d => d.CostCenter)
            .FirstOrDefault(b => b.ReceiptBondId == receiptBondId);

        public IEnumerable<ReceiptBond> GetBy(DocumentSearchDto searchDto)
        {
            var receiptBonds = Context.ReceiptBonds
                .Include(b => b.FromAccountingManual)
                .Include(b => b.ReceiptBondDetails)
                .ThenInclude(b => b.CostCenter)
                .Include(b => b.ReceiptBondDetails)
                .ThenInclude(b => b.ToAccountingManual)
                .Include(b => b.Entry)
                .Where(b => b.Date.Date >= searchDto.DateFrom.Date && b.Date.Date <= searchDto.DateTo.Date && b.IsClosed);

            if (searchDto.State == EntryState.All)
                return receiptBonds;

            var deported = searchDto.State == EntryState.Deported;

            return receiptBonds.Where(e => e.Entry.IsDeported == deported)
                .OrderBy(b => b.Date)
                .ThenBy(b => b.Number);
        }

        public long GetMaxNumber() => Context.ReceiptBonds.Max(b => b.Number) + 1;

        public int NewReceiptsCount() => Context.ReceiptBonds.Count(b => !b.IsClosed);

        public ReceiptBond GetByBondNumber(string bondNumber, int accountingManualId)
            =>
                Context.ReceiptBonds.SingleOrDefault(
                    r => r.BondNumber == bondNumber && r.FromAccountingManualId == accountingManualId);

        public bool BondNumberExisted(string bondNumber, long idToExcept)
            => Context.GovernmentBills
                .Any(b => b.BondNumber.ToString() == bondNumber || b.DebtBondNumber == bondNumber)
               || Context.GovernmentCustodies
                   .Any(b => b.BondNumber.ToString() == bondNumber)
               || Context.GovernmentCustodyDetails
                   .Any(b => b.BondNumber.ToString() == bondNumber)
               || Context.BillBonds
                   .Any(b => b.BondNumber.ToString() == bondNumber)
               || Context.BillBondDetails
                   .Any(b => b.BondNumber.ToString() == bondNumber)
               || Context.BillCashDetails
                   .Any(b => b.BondNumber.ToString() == bondNumber)
               || Context.ReceiptBonds
                   .Any(r => r.BondNumber == bondNumber && r.ReceiptBondId != idToExcept)
               || Context.ReceiptBondDetails
                   .Any(r => r.BondNumber == bondNumber)
               || Context.ReceiptCashDetails
                   .Any(r => r.BondNumber == bondNumber)
               || Context.PastSuspendedBonds
                   .Any(p => p.BondNumber == bondNumber)
               || Context.CanceledBondes
                   .Any(p => p.BondNumber == bondNumber)
               || Context.EntryDetails
                        .Any(e => e.BondNumber.ToString() == bondNumber);
    }
}