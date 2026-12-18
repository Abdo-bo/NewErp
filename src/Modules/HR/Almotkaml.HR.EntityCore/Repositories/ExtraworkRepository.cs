using Almotkaml.HR.Domain;
using Almotkaml.HR.Repository;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Almotkaml.HR.EntityCore.Repositories
{
    public class ExtraworkRepository : Repository<Extrawork>, IExtraWorkRepository
    {
        private HrDbContext Context { get; }
        internal ExtraworkRepository(HrDbContext context) : base(context)
        {
            Context = context;
        }

        public IEnumerable<Extrawork> GetEmployeeWithExtraWork() => Context.Extraworks
            .Include(e => e.Employee);

        public IEnumerable<Extrawork> GetExtraWorkByEmployeeId(int employeeid) => Context.Extraworks
            .Include(e => e.Employee)
            .Where(e => e.EmployeeId == employeeid);

        public int HaveExtraWorkCount(DateTime date)
            => Context.Extraworks.Count(e => e.DateFrom.Date >= date.Date && e.DateTo.Date <= date.Date);

        public override Extrawork Find(object id) => Context.Extraworks
            .Include(e => e.Employee)
            .FirstOrDefault(p => p.ExtraworkId == (int)id);

        public bool GetExtraworkWithEmployee(int employeeId, DateTime dateFrom, DateTime dateTo)
           => Context.Extraworks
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

        public bool CheckSalaryMonthIsClosed(int datemonth, int dateyear, ISettings setting)
        {
            return Context.Salaries
                .Include(e => e.Employee)
                .Any(e => e.MonthDate.Month == datemonth && e.MonthDate.Year == dateyear && e.IsClose);
        }

        public bool CheckExtraDateMonth(DateTime monthDate, ISettings setting)
        {
            return Context.Salaries
                .Include(e => e.Employee)
                .Any(e => e.IsClose && monthDate < setting.Date);
        }
    }
}
