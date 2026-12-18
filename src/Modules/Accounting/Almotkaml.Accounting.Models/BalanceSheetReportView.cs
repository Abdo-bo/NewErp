using System;

namespace Almotkaml.Accounting.Models
{
    public class BalanceSheetReportView
    {
        public int LevelId { get; set; }
        //public string AccountNumber { get; set; }
        //public string AccountName { get; set; }
        //public decimal DebtBalance { get; set; }
        //public decimal CreditBalance { get; set; }
        //public decimal finalResult => Result > 0 ? Result : Math.Abs(Result);
        //private decimal Result => DebtBalance - CreditBalance;
        public string AssetsNumber { get; set; }
        public string LiabilitiesNumber { get; set; }
        public string AssetsName { get; set; }
        public string LiabilitiesName { get; set; }
        public decimal DebtBalanceAssets { get; set; }
        public decimal CreditBalanceAssets { get; set; }
        public decimal DebtBalanceLiabilities { get; set; }
        public decimal CreditBalanceLiabilities { get; set; }
        public decimal AssetsResult => ResultAssets > 0 ? ResultAssets : Math.Abs(ResultAssets);
        public decimal LiabilitiesResult => ResultLiabilities < 0 ? Math.Abs(ResultLiabilities) : ResultLiabilities;
        private decimal ResultLiabilities => DebtBalanceLiabilities - CreditBalanceLiabilities;
        private decimal ResultAssets => DebtBalanceAssets - CreditBalanceAssets;
    }
}