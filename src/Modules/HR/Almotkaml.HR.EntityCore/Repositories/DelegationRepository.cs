using Almotkaml.HR.Domain;
using Almotkaml.HR.Repository;
using System;
using System.Linq;

namespace Almotkaml.HR.EntityCore.Repositories
{
    public class DelegationRepository : Repository<Delegation>, IDelegationRepository
    {
        private HrDbContext Context { get; }

        internal DelegationRepository(HrDbContext context) : base(context)
        {
            Context = context;
        }
        public bool GetDelegationWithEmployee(string jobNumber, DateTime dateFrom, DateTime dateTo)
             => Context.Delegations
                      .Any(v => v.JobNumber == jobNumber && (v.DateFrom.Date <= dateFrom.Date
                             && v.DateTo.Date >= dateTo.Date || (v.DateFrom.Date <= dateFrom.Date
                             && v.DateTo.Date >= dateFrom.Date) || (v.DateFrom.Date <= dateTo.Date
                             && v.DateTo.Date >= dateTo.Date) || (v.DateFrom.Date >= dateFrom.Date
                             && v.DateTo.Date <= dateTo.Date)));

    }
}