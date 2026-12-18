using System;

namespace Almotkaml.Accounting.Models
{
    public class EarnsAndLossesReportView
    {
        public int LevelId { get; set; }
        public string ExpenseNumber { get; set; }
        public string RevenueNumber { get; set; }
        public string ExpenseName { get; set; }
        public string RevenueName { get; set; }
        public decimal DebtBalanceExpense { get; set; }
        public decimal CreditBalanceExpense { get; set; }
        public decimal DebtBalanceRevenues { get; set; }
        public decimal CreditBalanceRevenues { get; set; }
        public decimal ExpenseResult => ResultExpense > 0 ? ResultExpense : Math.Abs(ResultExpense);
        public decimal RevenuesResult => ResultRevenues < 0 ? Math.Abs(ResultRevenues) : ResultRevenues;
        private decimal ResultRevenues => DebtBalanceRevenues - CreditBalanceRevenues;
        private decimal ResultExpense => DebtBalanceExpense - CreditBalanceExpense;
    }
}