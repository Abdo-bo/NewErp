using System;
using System.Collections.Generic;
using System.Linq;
using Almotkaml.Accounting;
using Almotkaml.HR.Domain.AccountingDomain;
using Almotkaml.HR.Repository.AccountingRepositories;
using Microsoft.EntityFrameworkCore;

namespace Almotkaml.HR.EntityCore.Repositories
{
    public class GovernmentBillRepository : Repository<GovernmentBill>, IGovernmentBillRepository
    {
        private AccountingDbContext Context { get; }
        internal GovernmentBillRepository(AccountingDbContext context, UnitOfWork unitOfWork) : base(context)
        {
            Context = context;
        }
        public IEnumerable<GovernmentBill> GetBills() => GetBills(true);

        public IEnumerable<GovernmentBill> GetBills(bool isClosed) => Context.GovernmentBills
            .Where(b => b.IsClosed == isClosed);
        public IEnumerable<GovernmentBill> GetBills(bool isClosed,int Year) => Context.GovernmentBills
            .Where(b => b.IsClosed == isClosed && b.Date.Year == Year);

        public long GetMaxNumber()
            => Context.GovernmentBills.Max(b => b.Number) + 1;

        public string GetMaxNumber(DateTime date)
        {
            var begin = new DateTime(date.Year, date.Month, 1);
            var end = new DateTime(date.Year, date.Month, DateTime.DaysInMonth(date.Year, date.Month));
            var Month = date.Month;
            // جلب اخر قيمة في الجدول
            var LastNumber = Context.GovernmentBills
                .Where(e => e.Date >= begin && e.Date <= end)
                .Max(b => b.Number) + 1;

            return Month +"-"+ LastNumber;
        }
        public IEnumerable<GovernmentBill> GetBillsWithDetail()
        { return 
            Context.GovernmentBills;
        }
        public string GetMaxFundBook(int accountingManualId, DateTime date)
        {
            var begin = new DateTime(date.Year, date.Month, 1);
            var end = new DateTime(date.Year, date.Month, DateTime.DaysInMonth(date.Year, date.Month));

            // جلب اكبر قيمة لرقم اذن الصرف
            var maxInBills = Context.GovernmentBills
                .Where(g => g.CreditAccountId == accountingManualId
                        && g.Date >= begin && g.Date <= end)
                .Max(g => g.FundBook) + 1;

            var maxInBillsString = date.Month + "-" + maxInBills;
            //جلب اكبر قيمة لصندوق الخزينة
            var maxInCustodies = Context.GovernmentCustodies
                .Where(g => g.Type == CustodyType.Recover
                        && g.CreditAccountId == accountingManualId
                        && g.Date >= begin && g.Date <= end)
                .Max(g => g.FundBook) + 1;

            var maxInCustodiesString = date.Month + "-" + maxInBills;
            // التحقق من اذا كانت قيمة صندوق الخزنة فارغ يتم ارجاع قيمة اذن الصرف
            if (maxInCustodiesString == null)
                return maxInBillsString;

            if (maxInBills > maxInCustodies)
                return maxInBillsString;
            else
                return maxInCustodiesString;

        }
        // end 

        public int GetMaxFundBook(int accountingManualId)
        {
            var maxInBills = Context.GovernmentBills
                .Where(g => g.CreditAccountId == accountingManualId)
                .Max(g => g.FundBook) + 1;

            var maxInCustodies = Context.GovernmentCustodies
                .Where(g => g.Type == CustodyType.Recover && g.CreditAccountId == accountingManualId)
                .Max(g => g.FundBook) + 1;

            if (maxInCustodies == null)
                return maxInBills;

            return maxInBills > maxInCustodies.Value ? maxInBills : maxInCustodies.Value;
        }

    }
}