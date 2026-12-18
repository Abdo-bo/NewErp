using Almotkaml.Accounting.Domain;
using Almotkaml.Accounting.Repository;
using Almotkaml.Accounting.Repository.Dtos;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Almotkaml.Accounting.EntityCore.Repositories
{
    public class CustodyRepository : Repository<Custody>, ICustodyRepository
    {
        private AccountingDbContext Context { get; }
        internal CustodyRepository(AccountingDbContext context, UnitOfWork unitOfWork) : base(context)
        {
            Context = context;
        }

        public IEnumerable<Custody> GetByDate(DateTime dateFrom, DateTime dateTo) => Context.Custodies
            .Include(b => b.RelatedToAccount)
            .Include(b => b.ToAccountingManual)
            .Include(b => b.CustodyDetails)
            .ThenInclude(b => b.CostCenter)
            .Include(b => b.CustodyDetails)
            .ThenInclude(b => b.FromAccountingManual)
            .Where(b => b.Date >= dateFrom && b.Date <= dateTo)
            .OrderBy(b => b.Date)
            .ThenBy(b => b.Number);

        public IEnumerable<Custody> GetByDate(DateTime date) => Context.Custodies
            .Include(b => b.RelatedToAccount)
            .Include(b => b.ToAccountingManual)
            .Include(b => b.CustodyDetails)
            .Where(b => b.Date == date.Date)
            .OrderBy(b => b.Date)
            .ThenBy(b => b.Number);

        public IEnumerable<Custody> GetCustodies() => GetCustodies(true);

        public IEnumerable<Custody> GetCustodies(bool isClosed) => Context.Custodies
            .Include(b => b.RelatedToAccount)
            .Include(b => b.ToAccountingManual)
            .Include(b => b.CustodyDetails)
            .Include(b => b.Entry)
            .Where(b => b.IsClosed == isClosed)
            .OrderBy(b => b.Date)
            .ThenBy(b => b.Number);

        public IEnumerable<Custody> GetClosedCustodies() => GetClosedCustodies(true);

        public IEnumerable<Custody> GetClosedCustodies(bool isDeported) => Context.Custodies
            .Include(b => b.RelatedToAccount)
            .Include(b => b.ToAccountingManual)
            .Include(b => b.Entry)
            .Where(b => b.IsClosed && b.Entry.IsDeported == isDeported)
            .OrderBy(b => b.Date)
            .ThenBy(b => b.Number);

        public Custody GetWithDetailsById(long custodyId) => Context.Custodies
            .Include(b => b.Entry)
            .ThenInclude(e => e.EntryDetails)
            .Include(b => b.CustodyDetails)
            .ThenInclude(d => d.FromAccountingManual)
            .Include(b => b.CustodyDetails)
            .ThenInclude(d => d.CostCenter)
            .FirstOrDefault(b => b.CustodyId == custodyId);

        public IEnumerable<Custody> GetBy(DocumentSearchDto searchDto)
        {
            var custody = Context.Custodies
                .Include(b => b.RelatedToAccount)
                .Include(b => b.ToAccountingManual)
                .Include(b => b.CustodyDetails)
                .ThenInclude(b => b.CostCenter)
                .Include(b => b.CustodyDetails)
                .ThenInclude(b => b.FromAccountingManual)
                .Include(b => b.Entry)
                .Where(b => b.Date.Date >= searchDto.DateFrom.Date && b.Date.Date <= searchDto.DateTo.Date && b.IsClosed);

            if (searchDto.State == EntryState.All)
                return custody;

            var deported = searchDto.State == EntryState.Deported;

            return custody.Where(e => e.Entry.IsDeported == deported)
                .OrderBy(b => b.Date)
                .ThenBy(b => b.Number);
        }

        public long GetMaxNumber() => Context.Custodies.Max(b => b.Number) + 1;
        public int NewCustodiesCount() => Context.Custodies.Count(b => !b.IsClosed);

        public IEnumerable<GovernmentCustodyImage> GetWithImg(long DocId)
           => Context.GovernmentCustodyImages
            .Include(i => i.GovernmentCustody)
           .Where(i => i.GovernmentCustodyId == DocId);

    }
}