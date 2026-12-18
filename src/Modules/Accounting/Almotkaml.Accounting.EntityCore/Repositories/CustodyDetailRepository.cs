using Almotkaml.Accounting.Domain;
using Almotkaml.Accounting.Repository;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Almotkaml.Accounting.EntityCore.Repositories
{
    public class CustodyDetailRepository : Repository<CustodyDetail>, ICustodyDetailRepository
    {
        private AccountingDbContext Context { get; }
        internal CustodyDetailRepository(AccountingDbContext context, UnitOfWork unitOfWork) : base(context)
        {
            Context = context;
        }

        public IEnumerable<CustodyDetail> GetBy(DateTime dateFrom, DateTime dateTo, int accountingManualId)
            => Context.CustodyDetails
                .Include(d => d.Custody)
                .Where(
                    b =>
                        b.Custody.Date.Date >= dateFrom
                        && b.Custody.Date.Date <= dateTo
                        && b.FromAccountingManualId == accountingManualId);

        public IEnumerable<Custody> GetByDocumentNumber(string documentNumber)
            => GetByDocumentNumber(documentNumber, 0);

        public IEnumerable<Custody> GetByDocumentNumber(string documentNumber, long custodyDetailId)
        {
            if (string.IsNullOrWhiteSpace(documentNumber))
                return new HashSet<Custody>();

            return Context.Custodies
                .Include(c => c.CustodyDetails)
                .Where(
                    c =>
                        c.CustodyDetails.Any(
                            d => d.DocumentNumber == documentNumber && d.CustodyDetailId == custodyDetailId));
        }

        public CustodyDetail GetDetailWithHeader(long detailId)
        {
            return Context.CustodyDetails
                .Include(d => d.Custody)
                .FirstOrDefault(d => d.CustodyDetailId == detailId);
        }
    }
}