using Almotkaml.HR.Domain;
using Almotkaml.HR.Repository;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Almotkaml.HR.EntityCore.Repositories
{
    public class TransferRepository : Repository<Transfer>, ITransferRepository
    {
        private HrDbContext Context { get; }

        internal TransferRepository(HrDbContext context)
            : base(context)
        {
            Context = context;
        }

        public IEnumerable<Transfer> GetTransferByEmployeeId(int employeeid)
        {
            return Context.Transfers
                .Include(e => e.Employee)
                .Where(e => e.EmployeeId == employeeid);
        }
        public bool GetTransferWithEmployee(int employeeId, DateTime dateFrom, DateTime dateTo)
    => Context.Transfers
             .Include(e => e.Employee)
             .ThenInclude(e => e.JobInfo)
             .ThenInclude(j => j.Unit)
             .Include(e => e.Employee)
             .ThenInclude(e => e.JobInfo)
             .ThenInclude(u => u.Division)
             .Include(e => e.Employee)
             .ThenInclude(e => e.JobInfo)
             .ThenInclude(d => d.Department)
             .Include(e => e.Employee)
             .ThenInclude(e => e.JobInfo)
             .ThenInclude(d => d.Center)
             .Any(v => v.EmployeeId == employeeId && (v.DateFrom.Date <= dateFrom.Date
                        && v.DateTo.Date >= dateTo.Date || (v.DateFrom.Date <= dateFrom.Date
                        && v.DateTo.Date >= dateFrom.Date) || (v.DateFrom.Date <= dateTo.Date
                        && v.DateTo.Date >= dateTo.Date) || (v.DateFrom.Date >= dateFrom.Date
                        && v.DateTo.Date <= dateTo.Date)));

    }
}