using System;

namespace Almotkaml.Accounting.Models
{
    public class IncomeStatementReportView
    {
        public int LevelId { get; set; }
        public string AccountNumber { get; set; }
        public string AccountName { get; set; }
        public string AccountRevenuesNumber { get; set; }
        public string AccountRevenuesName { get; set; }
        public decimal DebtBalance { get; set; }
        public decimal CreditBalance { get; set; }
        public decimal DebtBalanceRevenues { get; set; }
        public decimal CreditBalanceRevenues { get; set; }
        public decimal finalResult => Result > 0 ? Result : Math.Abs(Result);
        private decimal Result => DebtBalance - CreditBalance;
        public decimal finalResultRevenues => ResultRevenues > 0 ? ResultRevenues : Math.Abs(ResultRevenues);
        private decimal ResultRevenues => DebtBalanceRevenues - CreditBalanceRevenues;
    }
}