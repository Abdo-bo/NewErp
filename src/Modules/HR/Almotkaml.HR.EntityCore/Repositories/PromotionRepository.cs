using Almotkaml.HR.Domain;
using Almotkaml.HR.Repository;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Almotkaml.HR.EntityCore.Repositories
{
    public class PromotionRepository : Repository<Promotion>, IPromotionRepository
    {
        private HrDbContext Context { get; }

        internal PromotionRepository(HrDbContext context)
            : base(context)
        {
            Context = context;
        }

        public IEnumerable<Promotion> GetPromotionByEmployeeId(int employeeid)
        {
            return Context.Promotions
                .Include(e => e.Employee)
                .ThenInclude(e => e.JobInfo)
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
                .Include(e => e.Employee)
                .ThenInclude(e => e.JobInfo)
                .ThenInclude(j => j.Job)
                .Include(e => e.PromotionSetting)
                .Include(j => j.Job)
                .Include(e => e.Employee)
                .ThenInclude(e => e.SalaryInfo)
                .Include(e => e.Employee)
                .ThenInclude(e => e.EndedServices)
                .Include(e => e.Employee)
                .ThenInclude(e => e.JobInfo)
                .ThenInclude(e => e.EmploymentValues)
                .Where(e => e.EmployeeId == employeeid);
        }

        public bool CheckPromotionBy(int employeeId, DateTime date)
        {
            return Context.Promotions
                .Include(e => e.Employee)
                .Include(e => e.Employee)
                .ThenInclude (e=>e.JobInfo )
                .Include(j => j.Job)
                .Any(e => e.EmployeeId == employeeId && e.DecisionDate.Date == date);
        }



        public IEnumerable<Promotion> GetEmployeePromotion() 
            => Context.Promotions
                .Include(e => e.Employee)
                .ThenInclude(e => e.JobInfo)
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
                .Include(e => e.Employee)
                .ThenInclude(e => e.JobInfo)
                .ThenInclude(j => j.Job)
                .Include(e => e.PromotionSetting)
                .Include(j => j.Job)
                .Where(e=> e.Employee.IsActive ==true && e.Employee.IsDeleted ==false);

             
        public override Promotion Find(object  id)
         => Context.Promotions
         .Include(e => e.Employee)
            .ThenInclude(e => e.JobInfo)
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
            .Include(e => e.Employee)
                .ThenInclude(e => e.JobInfo)
            .ThenInclude(j => j.Job)
            .Include(j => j.Job)
               .Include(e => e.PromotionSetting)
            .FirstOrDefault(e => e.PromotionId == (int)id);
   






    }
}