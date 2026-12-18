using Almotkaml.Erp.Accounting.Domain;
using System;
using System.Collections.Generic;

namespace Almotkaml.Accounting.Domain
{
    public class ExpensesWithoutNotice // مصروفات وايداعات بدون اشعار
    {
        public static ExpensesWithoutNotice New(DateTime month, decimal expenses, decimal deposits,int bankAccountId)
        {

            var ExpensesWithoutNotices = new ExpensesWithoutNotice()
            {
                MonthDate = month,
                Expenses = expenses,
                Deposits = deposits,
                BankAccountId= bankAccountId,
            };

            return ExpensesWithoutNotices;
        }
        private ExpensesWithoutNotice() { }

        // ReSharper disable once UnusedAutoPropertyAccessor.Local
        public int ExpensesWithoutNoticeId { get; private set; }
        public int BankAccountId { get; internal set; }
        public AccountingManual BankAccount { get; internal set; }
        public DateTime MonthDate { get; private set; }// الشهر
        public decimal Expenses { get; private set; }// مصروفات
        public decimal Deposits { get; private set; } //ايداعات
        public ICollection<EntryDetail> EntryDetails { get; } = new HashSet<EntryDetail>();
        public void Modify(DateTime month ,decimal expenses, decimal deposits)
        {
            
            Expenses = expenses;
            Deposits = deposits;
        }
    }
}