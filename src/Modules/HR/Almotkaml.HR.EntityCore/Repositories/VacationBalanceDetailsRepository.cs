using Almotkaml.HR.Domain;
using Almotkaml.HR.Repository;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Almotkaml.HR.EntityCore.Repositories
{
    public class VacationBalanceDetailsRepository : Repository<VacationBalanceDetails>, IVacationBalanceDetailsRepository
    {
        private HrDbContext Context { get; }

        internal VacationBalanceDetailsRepository(HrDbContext context)
            : base(context)
        {
            Context = context;
        }

        public IEnumerable<VacationBalanceDetails> GetBalanceByEmployeeId(int employeeid)
        {
            return Context.VacationBalanceDetails
                .Include(e => e.Employee)
                .Where(e => e.EmployeeId == employeeid);
        }

    }
}