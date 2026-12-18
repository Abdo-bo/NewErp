using Almotkaml.HR.Domain;
using Almotkaml.HR.Repository;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Almotkaml.HR.EntityCore.Repositories
{
    public class SanctionRepository : Repository<Sanction>, ISanctionRepository
    {
        private HrDbContext Context { get; }

        internal SanctionRepository(HrDbContext context)
            : base(context)
        {
            Context = context;
        }

        public IEnumerable<Sanction> GetSanctionByEmployeeId(int employeeid)
        {
            return Context.Sanctions
                .Include(e => e.Employee)
                .Include(s => s.SanctionType)
                .Where(e => e.EmployeeId == employeeid);
        }

        public IEnumerable<Sanction> GetSanctionEmployeesBy(DateTime dateFrom, DateTime dateTo)
        {
            return Context.Sanctions
                .Include(s => s.SanctionType)
                .Include(e => e.Employee)
                .ThenInclude(s => s.SalaryInfo)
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
                .Where(e => e.Date.Date >= dateFrom.Date
                        && e.Date.Date <= dateTo.Date);
        }

    }
}