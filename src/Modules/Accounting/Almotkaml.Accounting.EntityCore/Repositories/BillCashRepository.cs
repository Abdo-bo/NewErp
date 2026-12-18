using Almotkaml.Accounting.Domain;
using Almotkaml.Accounting.Repository;
using Almotkaml.Accounting.Repository.Dtos;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Almotkaml.Accounting.EntityCore.Repositories
{
    public class BillCashRepository : Repository<BillCash>, IBillCashRepository
    {
        private AccountingDbContext Context { get; }
        internal BillCashRepository(AccountingDbContext context, UnitOfWork unitOfWork) 
            : base(context)
        {
            Context = context;
        }

        public IEnumerable<BillCash> GetByDate(DateTime dateFrom, DateTime dateTo)
        {
            return Context.BillCashes
                .Include(b => b.ToAccountingManual)
                .Include(b => b.BillCashDetails)
                .ThenInclude(b => b.CostCenter)
                .Include(b => b.BillCashDetails)
                .ThenInclude(b => b.FromAccountingManual)
                .Where(b => b.Date >= dateFrom && b.Date <= dateTo)
                .OrderBy(b => b.Date)
                .ThenBy(b => b.Number);
        }

        public IEnumerable<BillCash> GetByDate(DateTime date)
        {
            return Context.BillCashes
                .Include(b => b.ToAccountingManual)
                .Include(b => b.BillCashDetails)
                .Where(b => b.Date == date.Date)
                .OrderBy(b => b.Date)
                .ThenBy(b => b.Number);
        }

        public IEnumerable<BillCash> GetBills() => GetBills(true);

        public IEnumerable<BillCash> GetBills(bool isClosed) => Context.BillCashes
            .Include(b => b.ToAccountingManual)
            .Include(b => b.Entry)
            .Include(b => b.BillCashDetails)
            .Where(b => b.IsClosed == isClosed)
            .OrderBy(b => b.Date)
            .ThenBy(b => b.Number);

        public IEnumerable<BillCash> GetClosedBills() => GetClosedBills(true);

        public IEnumerable<BillCash> GetClosedBills(bool isDeported) => Context.BillCashes
            .Include(b => b.ToAccountingManual)
            .Include(b => b.Entry)
            .Where(b => b.IsClosed && b.Entry.IsDeported == isDeported)
            .OrderBy(b => b.Date)
            .ThenBy(b => b.Number);

        public BillCash GetWithDetailsById(long billCashId) => Context.BillCashes
            .Include(b => b.Entry)
            .ThenInclude(e => e.EntryDetails)
            .Include(b => b.BillCashDetails)
            .ThenInclude(d => d.FromAccountingManual)
            .Include(b => b.BillCashDetails)
            .ThenInclude(d => d.CostCenter)
            .FirstOrDefault(b => b.BillCashId == billCashId);

        public IEnumerable<BillCash> GetBy(DocumentSearchDto searchDto)
        {
            var billCash = Context.BillCashes
                .Include(b => b.ToAccountingManual)
                .Include(b => b.BillCashDetails)
                .ThenInclude(b => b.CostCenter)
                .Include(b => b.BillCashDetails)
                .ThenInclude(b => b.FromAccountingManual)
                .Include(b => b.Entry)
                .Where(b => b.Date.Date >= searchDto.DateFrom.Date && b.Date.Date <= searchDto.DateTo.Date && b.IsClosed);

            if (searchDto.State == EntryState.All)
                return billCash;

            var deported = searchDto.State == EntryState.Deported;

            return billCash.Where(e => e.Entry.IsDeported == deported)
                .OrderBy(b => b.Date)
                .ThenBy(b => b.Number);
        }

        public long GetMaxNumber() => Context.BillCashes.Max(b => b.Number) + 1;
        public int NewBillsCount() => Context.BillCashes.Count(b => !b.IsClosed);
    }
}