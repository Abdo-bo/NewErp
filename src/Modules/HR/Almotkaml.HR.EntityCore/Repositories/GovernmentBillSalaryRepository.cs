using Almotkaml.HR.Domain;
using Almotkaml.HR.Repository;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;


namespace Almotkaml.HR.EntityCore.Repositories
{
    public class GovernmentBillSalaryRepository : Repository<GovernmentBillSalary>, IGovernmentBillSalaryRepository
    {
        private HrDbContext Context { get; }
        internal GovernmentBillSalaryRepository(HrDbContext context) : base(context)
        {
            Context = context;
        }
        public IEnumerable<GovernmentBillSalary> GetBills() => Context.GovernmentBillSalaries;
        //public IEnumerable<GovernmentBillSalary> GetBills() => GetBills(true);

        public IEnumerable<GovernmentBillSalary> GetBills(bool isClosed) => Context.GovernmentBillSalaries
            .Where(b => b.IsClosed == isClosed);
        public IEnumerable<GovernmentBillSalary> GetBills(bool isClosed,int Year) => Context.GovernmentBillSalaries
            .Where(b => b.IsClosed == isClosed && b.Date.Year == Year);

        public long GetMaxNumber()
            => Context.GovernmentBillSalaries.Max(b => b.Number) + 1;

        public string GetMaxNumber(DateTime date)
        {
            var begin = new DateTime(date.Year, date.Month, 1);
            var end = new DateTime(date.Year, date.Month, DateTime.DaysInMonth(date.Year, date.Month));
            var Month = date.Month;
            // جلب اخر قيمة في الجدول
            var LastNumber = Context.GovernmentBillSalaries
                .Where(e => e.Date >= begin && e.Date <= end)
                .Max(b => b.Number) + 1;

            return Month +"-"+ LastNumber;
        }
        public GovernmentBillSalary GetWithBillById(long BillId) => Context.GovernmentBillSalaries
            .Include(g=>g.GovernmentBillDetailSalaries)            
         .FirstOrDefault(b => b.GovernmentBillSalaryId == BillId);

        public IEnumerable<GovernmentBillSalary> GetBillsByDetails(long id) => Context.GovernmentBillSalaries
            .Include(g=>g.GovernmentBillDetailSalaries)
            .Where(g=>g.GovernmentBillSalaryId==id);
    }
}