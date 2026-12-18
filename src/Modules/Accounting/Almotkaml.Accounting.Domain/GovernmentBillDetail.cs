using Almotkaml.Accounting.Domain.GovernmentBillDetailFactory;
using System;
using System.Collections.Generic;

namespace Almotkaml.Accounting.Domain
{
    public class GovernmentBillDetail //.: ICloseable, IReconcilable
    {
        public static IGovernmentBillHolder New() => new GovernmentBillDetailBuilder();
        internal GovernmentBillDetail() { }
      
        public int GovernmentBillDetailId { get; private set; }
        public long GovernmentBillId { get; internal set; }

        public GovernmentBill GovernmentBill { get; internal set; }

        public string Statement { get; internal set; }
     
        public decimal Value { get; internal set; }
        public int? ExtraDebtAccountId { get; internal set; }
        public AccountingManual ExtraDebtAccount { get; internal set; }

        public int DebtAccountId { get; internal set; }
        public AccountingManual DebtAccount { get; internal set; }

        public int? AuthorizationId { get; internal set; }
        public Authorization Authorization { get; internal set; }
        //    public DateTime Date { get; internal set; }
        //  public decimal? StampTax { get; set; }// ضريبة الدمغة 
        //  public int? StampTaxAccountId { get; internal set; }
        //     public AccountingManual StampTaxAccount { get; internal set; }
        //public decimal? ExtraValue { get; internal set; }
        //    public decimal? TotalExtraValue => (ExtraValue ?? 0) + (StampTax ?? 0); // add by ali alherbade 14-07-2019
        //    public decimal TotalValue => Value - (TotalExtraValue ?? 0);// edit by ali alherbade convert + to -
        //public bool IsReconciled { get; internal set; }
        //public bool DebtAccountIsReconciled { get; internal set; }
        //public void UpdateReconciled(bool reconciled) => IsReconciled = reconciled;

        //public AccountStatement GetExtraDebtStatement()
        //{
        //    decimal extraValue = 0;
        //    if (ExtraDebtAccount != null && ExtraValue != null)
        //        extraValue = ExtraValue.Value;
        //    return new AccountStatement()
        //    {
        //       // Date = Date,
        //        AccountingManualName = ExtraDebtAccount?.Name,
        //        AccountingManualNumber = ExtraDebtAccount?.Number,
        //        Notes = "",
        //      //  AuthorizationNumber = Authorization?.Number,
        //       // CostCenterName = CostCenter?.Name,
        //        ExchangeRate = 1,
        //        Value = extraValue,
        //        TotalCredit = extraValue > 0 ? 0 : Math.Abs(extraValue),
        //        TotalDebt = extraValue > 0 ? extraValue : 0
        //    };
        //}
        public GovernmentBillDetailModifier Modify()
        {
            if (GovernmentBill?.IsClosed ?? false)
                throw new Exception("cannot modify closed document");

            return new GovernmentBillDetailModifier(this);
        }
        public AccountStatement GetDebtStatement()
        {
            return new AccountStatement()
            {
               // Date = Date,
                AccountingManualName = DebtAccount?.Name,
                AccountingManualNumber = DebtAccount?.Number,
                Notes = "",
               // AuthorizationNumber = Authorization?.Number,
               // CostCenterName = CostCenter?.Name,
                ExchangeRate = 1,
                Value = Value,
                TotalDebt = Value,
            };
        }
        public void referencesApproval(long GovernmentBillDetailId)
        {
            // التحقق من ان القيمة اكبر من صفر
            Check.MoreThanZero(GovernmentBillDetailId, nameof(GovernmentBillDetailId));
        }
        /// add by ali alherbade 4-7-2019
        /// دالة اعتماد الخزينة لإذن صرف 
        public void treasuryApproval(long GovernmentBillDetailId)
        {
            // التحقق من ان القيمة اكبر من صفر
            Check.MoreThanZero(GovernmentBillDetailId, nameof(GovernmentBillDetailId));
        }
    }
}
