using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Almotkaml.HR.Domain;
using Almotkaml.HR.Repository;
using Microsoft.EntityFrameworkCore;

namespace Almotkaml.HR.EntityCore.Repositories
{
 public    class HistorySubsendedRepository : Repository<HistorySubsended>, iHistorySubsended
    {
        private HrDbContext Context { get; }

        internal HistorySubsendedRepository(HrDbContext context)
            : base(context)
        {
            Context = context;
        }

        public IEnumerable<HistorySubsended> GetHistorySubsendedEmployeeId(int employeeid)
        {
            return Context.HistorySubsended
                .Include(e => e.Employee)
                .Include(e => e.Salary)
                .Where(e => e.EmployeeId == employeeid);
        }
        public override IEnumerable<HistorySubsended> GetAll()
        {
            return Context.HistorySubsended
                .Include(p => p.Employee)
                .Include(s=>s.Salary);
        }
    }
}
