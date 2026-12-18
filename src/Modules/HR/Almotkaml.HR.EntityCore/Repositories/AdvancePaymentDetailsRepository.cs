using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Almotkaml.HR.Domain;
using Almotkaml.HR.Repository;
using Microsoft.EntityFrameworkCore;
using System;

namespace Almotkaml.HR.EntityCore.Repositories
{
    public class AdvancePaymentDetailsRepository : Repository<AdvancePaymentDetails>, IAdvancePaymentDetailsRepository
    {
        private HrDbContext Context { get; }

        internal AdvancePaymentDetailsRepository(HrDbContext context)
            : base(context)
        {
            Context = context;
        }
        public override IEnumerable<AdvancePaymentDetails> GetAll()
        {
            return Context.AdvancePaymentDetails
                  .Include(p => p.Salary)
                  .ThenInclude(s => s.SalaryInfo)
                  .Include(s => s.AdvancePayment)
                  .ThenInclude(s => s.Employee)
                    .ThenInclude(e => e.JobInfo)
                    .ThenInclude(j => j.Unit)
                    .Include(s => s.AdvancePayment)
                  .ThenInclude(s => s.Employee)
                    .ThenInclude(e => e.JobInfo)
                    .ThenInclude(u => u.Division)
                    .Include(s => s.AdvancePayment)
                  .ThenInclude(s => s.Employee)
                    .ThenInclude(e => e.JobInfo)
                    .ThenInclude(d => d.Department)
                    .Include(s => s.AdvancePayment)
                  .ThenInclude(s => s.Employee)
                    .ThenInclude(e => e.JobInfo)
                    .ThenInclude(d => d.Center)
                      .Include(s => s.AdvancePayment)
                  .ThenInclude(s => s.Premium);
        }
        public IEnumerable<AdvancePaymentDetails> GetAllByDate(DateTime dateFrom, DateTime dateTo)
        {
            return Context.AdvancePaymentDetails
                  .Include(p => p.Salary)
                  .ThenInclude(p => p.Employee)
                  .ThenInclude(s => s.SalaryInfo)
                  .ThenInclude(p => p.Employee)
                  .ThenInclude(s => s.JobInfo)
                  .Include(s => s.AdvancePayment)
                  .Where(a => a.MonthDate >= new DateTime(dateFrom.Year, dateFrom.Month, 1)
                    && a.MonthDate <= new DateTime(dateTo.Year, dateTo.Month, 1)
                   );
        }
        public IEnumerable<AdvancePaymentDetails> GetAllByMonthDate(int year, int month)
        {
            return Context.AdvancePaymentDetails
                  .Include(p => p.Salary)
                  .ThenInclude(p => p.Employee)
                  .ThenInclude(s => s.SalaryInfo)
                  .ThenInclude(p => p.Employee)
                  .ThenInclude(s => s.JobInfo)
                  .Include(s => s.AdvancePayment)
                 .Where(a => a.MonthDate.Year == year &&
                            a.MonthDate.Month == month);
        }


        public AdvancePaymentDetails GetAdvancePaymentDetailsById(int Id)
        {
            return Context.AdvancePaymentDetails
                .Include(p => p.AdvancePayment)
                .FirstOrDefault(a => a.AdvancePaymentId == Id);
        }
        public IEnumerable<AdvancePaymentDetails> GetAdvancePaymentDetailsByRepayment(int Id)
        {
            return Context.AdvancePaymentDetails
                .Include(p => p.AdvancePayment)
                .Where(a => a.AdvancePaymentId == Id && a.Repayment == true);
        }
    }
}