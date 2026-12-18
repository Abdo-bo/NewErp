using Almotkaml.HR.Domain;
using Almotkaml.HR.Repository;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System;

namespace Almotkaml.HR.EntityCore.Repositories
{
    public class VacationDecisionRepository : Repository<VacationDecision>, IVacationDecisionRepository
    {
        private HrDbContext Context { get; }

        internal VacationDecisionRepository(HrDbContext context)
                : base(context)
        {
            Context = context;
        }
       
        public IEnumerable<VacationDecision> GetVacationDecisionWithEmployee(int EmployeeId)
        {
            return Context.VacationDecisions
                .Include(d => d.Employee)
                .Where(d => d.EmployeeId == EmployeeId);
        }
      

        public IEnumerable<VacationDecision> GetVacationDecisionWithEmployee()
        {
            return Context.VacationDecisions
                .Include(d => d.Employee);
        }


        public bool VacationDecisionExisted( int EmployeeId) => Context.VacationDecisions
            .Any(e =>  e.EmployeeId == EmployeeId);
        public VacationDecision FindEmployee(int id)
        {
            return Context.VacationDecisions
                .Include(e => e.Employee)
                .FirstOrDefault(e => e.EmployeeId == id);
        }
    }


}
