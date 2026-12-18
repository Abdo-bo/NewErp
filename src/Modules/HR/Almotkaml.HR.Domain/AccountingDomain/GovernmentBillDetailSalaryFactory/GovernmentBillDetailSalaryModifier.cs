using System;


namespace Almotkaml.HR.Domain.AccountingDomain.GovernmentBillDetailSalaryFactory
{
    public class GovernmentBillDetailSalaryModifier
    {
        internal GovernmentBillDetailSalaryModifier(GovernmentBillDetailSalary governmentBillDetail)
        {
            GovernmentBillDetailSalary = governmentBillDetail;
        }

        private GovernmentBillDetailSalary GovernmentBillDetailSalary { get; }

        public GovernmentBillDetailSalaryModifier Statement(string statement)
        {
            Check.NotEmpty(statement, nameof(statement));
            GovernmentBillDetailSalary.Statement = statement;
            return this;
        }

        public GovernmentBillDetailSalaryModifier Value(decimal value)
        {
            Check.MoreThanZero(value, nameof(value));
            GovernmentBillDetailSalary.Value = value;
            return this;
        }


        public GovernmentBillDetailSalaryModifier MonthDate(DateTime monthDate)
        {
   
            GovernmentBillDetailSalary.MonthDate = monthDate;
            return this;
        }


        public GovernmentBillDetailSalaryModifier ExtraDebtAccountId(int? accountId)
        {
       
         
            GovernmentBillDetailSalary.ExtraDebtAccountId = accountId;
            return this;
        }

        public GovernmentBillDetailSalaryModifier NoExtraDebtAccount()
        {
            GovernmentBillDetailSalary.ExtraDebtAccountId = null;
          
            return this;
        }
     
        public GovernmentBillDetailSalary Confirm() => GovernmentBillDetailSalary;
    }
}
