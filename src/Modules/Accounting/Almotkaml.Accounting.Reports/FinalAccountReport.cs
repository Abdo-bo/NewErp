

namespace Almotkaml.Accounting.Reports
{
    public class FinalAccountReport
    {
        public string BankAccount { get; set; }
        public decimal BankAccountFirstDept { get; set; }
        public decimal BankAccountFirstCredit { get; set; }
        public int BaseAccountId { get; set; }
        public string BaseAccount { get; set; }
        public string Number { get; set; }
        public string AccountName { get; set; }
        public decimal DebtBalance { get; set; }
        public decimal CridtBalance { get; set; }
        public string ExpenseNumber { get; set; }
        public string RevenueNumber { get; set; }
        public string ExpenseName { get; set; }
        public string RevenueName { get; set; }
        public decimal DebtBalanceExpense { get; set; }
        public decimal CreditBalanceExpense { get; set; }
        public decimal DebtBalanceRevenues { get; set; }
        public decimal CreditBalanceRevenues { get; set; }
      //  public decimal ExpenseResult => ResultExpense > 0 ? ResultExpense : Math.Abs(ResultExpense);
        //public decimal RevenuesResult => ResultRevenues < 0 ? Math.Abs(ResultRevenues) : ResultRevenues;
        private decimal ResultRevenues => DebtBalanceRevenues - CreditBalanceRevenues;
        private decimal ResultExpense => DebtBalanceExpense - CreditBalanceExpense;

    }
}
