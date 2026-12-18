using Almotkaml.Accounting.Business.Resources;
using Almotkaml.Accounting.Domain;
using Almotkaml.Accounting.Models;
using Almotkaml.Extensions;
using System.Collections.Generic;
using System.Linq;

namespace Almotkaml.Accounting.Business.Extensions
{
    internal static class RevenuesAndExpensesExtensions
    {
        public static IList<RevenuesAndExpensesGridRow> ToExpenseGrid(this IEnumerable<GovernmentBill> governmentBills)
            => governmentBills.Select(y => new RevenuesAndExpensesGridRow()
            {
                ExpenseNumber =  y.DebtAccount?.Parent?.ParentId != null ?  y.DebtAccount?.Parent?.Number : y.DebtAccount?.Number,
                ExpenseName = y.DebtAccount?.Parent?.ParentId != null ? y.DebtAccount?.Parent?.Name : y.DebtAccount?.Name,
                ExpenseId = y.DebtAccount?.Parent?.ParentId != null ? y.DebtAccount?.ParentId : y.DebtAccountId ,
                DebtBalanceExpense = y.Value,
                LevelId = y.DebtAccount?.Parent?.ParentId != null ? y.DebtAccount?.Parent?.AccountingLevelId : y.DebtAccount?.AccountingLevelId,
            }).ToList();

        public static IList<RevenuesAndExpensesGridRow> ToExpenseGrid(this IEnumerable<GovernmentCustody> governmentCustody)
            => governmentCustody.Select(y => new RevenuesAndExpensesGridRow()
            {
                ExpenseNumber = y.CustodyAccount?.Parent?.Number,
                ExpenseName =y.CustodyAccount?.Parent?.Name,
                ExpenseId = y.CustodyAccount?.ParentId,
                DebtBalanceExpense = y.GovernmentCustodyDetails.Sum(e => e.Value),
                LevelId = y.CustodyAccount?.Parent?.AccountingLevelId ?? 0,
            }).ToList();

        public static IList<RevenuesAndExpensesGridRow> ToRevenueGrid(this IEnumerable<ReceiptCash> receiptCash)
            => receiptCash.Select(y => new RevenuesAndExpensesGridRow()
            {
                RevenueNumber = y.FromAccountingManual?.Number,
                RevenueName = y.FromAccountingManual?.Name,
                RevenueId = y.FromAccountingManual?.ParentId ?? 0,
                CreditBalanceRevenues = y.ReceiptCashDetails.Sum(e => e.Value),
                LevelId = y.FromAccountingManual?.AccountingLevelId ?? 0,
            }).ToList();

        public static IList<RevenuesAndExpensesGridRow> ToRevenueGrid(this IEnumerable<Revenue> revenues)
           => revenues.Select(y => new RevenuesAndExpensesGridRow()
           {
               RevenueNumber = y.CreditAccount?.Number,
               RevenueName = y.CreditAccount?.Name,
               RevenueId = y.CreditAccountId ??0,
               CreditBalanceRevenues = y.Value,
               LevelId = y.CreditAccount?.AccountingLevelId ?? 0
           }).ToList();
    }

}