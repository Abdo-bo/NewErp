using Almotkaml.Accounting.Domain;
using Almotkaml.Accounting.Repository;
using Almotkaml.Erp.Accounting.Domain;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Almotkaml.Accounting.EntityCore.Repositories
{
    public class CostCenterRepository : Repository<CostCenter>, ICostCenterRepository, Erp.Accounting.Repository.ICostCenterRepository
    {
        private AccountingDbContext Context { get; }
        internal CostCenterRepository(AccountingDbContext context, UnitOfWork unitOfWork) : base(context)
        {
            Context = context;
        }

        public decimal GetTransferedBalanceForCostCenter(int costCenterId, DateTime dateTime)
        {
            var debt = Context.EntryDetails
                .Where(
                    d =>
                        d.Entry.Date.Date < dateTime.Date && d.CostCenterId == costCenterId &&
                        d.Entry.IsDeported)
                .Sum(d => d.Debt);

            var credit = Context.EntryDetails
                .Where(
                    d =>
                        d.Entry.Date.Date < dateTime.Date && d.CostCenterId == costCenterId &&
                        d.Entry.IsDeported)
                .Sum(d => d.Credit);

            return debt - credit;
        }

        public IEnumerable<EntryDetail> GetDetailsByCostCenterId(int costCenterId, DateTime dateFrom, DateTime dateTo)
                         => Context.EntryDetails
                                    .Include(d => d.Entry)
                                    .Include(d => d.CostCenter)
                                    .Include(e => e.AccountingManual)
                                    .Where(
                                        d =>
                                            d.CostCenterId == costCenterId
                                            && d.Entry.IsDeported
                                            && d.Entry.Date.Date >= dateFrom.Date
                                            && d.Entry.Date.Date <= dateTo.Date
                                    );

        public bool NameIsExisted(string name) => Context.CostCenters.Any(c => c.Name == name);

        public bool NameIsExisted(string name, int idToExcept)
            => Context.CostCenters.Any(c => c.Name == name && c.CostCenterId != idToExcept);

        IEnumerable<ICostCenter> Erp.Accounting.Repository.ICostCenterRepository.GetAll()
            => GetAll();
    }
}