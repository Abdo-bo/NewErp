using Almotkaml.Extensions;
using System;

//using Almotkaml.Extensions;

namespace Almotkaml.Accounting.Models
{
    public class TrialBalanceStacoReport
    {
        public int LevelId { get; set; }
        public string Number { get; set; }
        public string Name { get; set; }
        public decimal DebtFirstDurationBalance { get; set; }
        public decimal CreditFirstDurationBalance { get; set; }
        public decimal DebtBalance { get; set; }
        public decimal CreditBalance { get; set; }
        public decimal DebtResult => Result > 0 ? Result : 0;
        public decimal CreditResult => Result < 0 ? Math.Abs(Result) : 0;
        private decimal Result => DebtBalance + DebtFirstDurationBalance - (CreditBalance + CreditFirstDurationBalance);
        public string GetDebtFirstDurationBalance()
            => DebtFirstDurationBalance == 0 ? string.Empty : DebtFirstDurationBalance.ToLyd();
        public string GetCreditFirstDurationBalance()
            => CreditFirstDurationBalance == 0 ? string.Empty : CreditFirstDurationBalance.ToLyd();
        public string GetDebtBalance()
            => DebtBalance == 0 ? string.Empty : DebtBalance.ToLyd();
        public string GetCreditBalance()
            => CreditBalance == 0 ? string.Empty : CreditBalance.ToLyd();
        public string GetDebtResult()
            => DebtResult == 0 ? string.Empty : DebtResult.ToLyd();
        public string GetCreditResult()
            => CreditResult == 0 ? string.Empty : CreditResult.ToLyd();
    }
}
