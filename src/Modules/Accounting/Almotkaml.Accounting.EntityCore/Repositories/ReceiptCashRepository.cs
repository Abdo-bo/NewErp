using Almotkaml.Accounting.Domain;
using Almotkaml.Accounting.Repository;
using Almotkaml.Accounting.Repository.Dtos;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Almotkaml.Accounting.EntityCore.Repositories
{
    public class ReceiptCashRepository : Repository<ReceiptCash>, IReceiptCashRepository
    {
        private AccountingDbContext Context { get; }
        internal ReceiptCashRepository(AccountingDbContext context, UnitOfWork unitOfWork) : base(context)
        {
            Context = context;
        }

        public IEnumerable<ReceiptCash> GetByDate(DateTime dateFrom, DateTime dateTo) => Context.ReceiptCashes
            .Include(b => b.FromAccountingManual)
            .Include(b => b.ReceiptCashDetails)
            .ThenInclude(b => b.CostCenter)
            .Include(b => b.ReceiptCashDetails)
            .ThenInclude(b => b.ToAccountingManual)
            .Where(b => b.Date >= dateFrom && b.Date <= dateTo)
            .OrderBy(b => b.Date)
            .ThenBy(b => b.Number);

        public IEnumerable<ReceiptCash> GetByDate(DateTime date) => Context.ReceiptCashes
            .Include(b => b.FromAccountingManual)
            .Include(b => b.ReceiptCashDetails)
            .Where(b => b.Date == date.Date)
            .OrderBy(b => b.Date)
            .ThenBy(b => b.Number);

        public IEnumerable<ReceiptCash> GetReceipts() => GetReceipts(true);

        public IEnumerable<ReceiptCash> GetReceipts(bool isClosed) => Context.ReceiptCashes
            .Include(b => b.FromAccountingManual)
            .Include(b => b.ReceiptCashDetails)
            .Include(b => b.Entry)
            .Where(b => b.IsClosed == isClosed)
            .OrderBy(b => b.Date)
            .ThenBy(b => b.Number);

        public IEnumerable<ReceiptCash> GetClosedReceipts() => GetClosedReceipts(true);

        public IEnumerable<ReceiptCash> GetClosedReceipts(bool isDeported) => Context.ReceiptCashes
            .Include(b => b.FromAccountingManual)
            .Include(b => b.Entry)
            .Where(b => b.IsClosed && b.Entry.IsDeported == isDeported)
            .OrderBy(b => b.Date)
            .ThenBy(b => b.Number);

        public ReceiptCash GetWithDetailsById(long receiptCashId) => Context.ReceiptCashes
            .Include(b => b.Entry)
            .ThenInclude(e => e.EntryDetails)
            .Include(b => b.ReceiptCashDetails)
            .ThenInclude(d => d.ToAccountingManual)
            .Include(b => b.ReceiptCashDetails)
            .ThenInclude(d => d.CostCenter)
            .FirstOrDefault(b => b.ReceiptCashId == receiptCashId);

        public IEnumerable<ReceiptCash> GetBy(DocumentSearchDto searchDto)
        {
            var receiptCash = Context.ReceiptCashes
                .Include(b => b.FromAccountingManual)
                .Include(b => b.ReceiptCashDetails)
                .ThenInclude(b => b.CostCenter)
                .Include(b => b.ReceiptCashDetails)
                .ThenInclude(b => b.ToAccountingManual)
                .Include(b => b.Entry)
                .Where(b => b.Date.Date >= searchDto.DateFrom.Date && b.Date.Date <= searchDto.DateTo.Date && b.IsClosed);

            if (searchDto.State == EntryState.All)
                return receiptCash;

            var deported = searchDto.State == EntryState.Deported;

            return receiptCash.Where(e => e.Entry.IsDeported == deported)
                .OrderBy(b => b.Date)
                .ThenBy(b => b.Number);
        }

        public long GetMaxNumber() => Context.ReceiptCashes.Max(b => b.Number) + 1;
        public int NewReceiptsCount() => Context.ReceiptCashes.Count(b => !b.IsClosed);
    }
}