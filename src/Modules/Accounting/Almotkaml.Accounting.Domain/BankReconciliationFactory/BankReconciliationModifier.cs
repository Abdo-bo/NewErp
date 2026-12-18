using System;

namespace Almotkaml.Accounting.Domain.BankReconciliationFactory
{
    public class BankReconciliationModifier
    {
        internal BankReconciliationModifier(BankReconciliation bankReconciliation)
        {
            BankReconciliation = bankReconciliation;
        }
        private BankReconciliation BankReconciliation { get; }

        public BankReconciliationModifier FirstDurationBalance(decimal firstBalance)
        {
            BankReconciliation.FirstDurationBalance = firstBalance;
            return this;
        }

        public BankReconciliationModifier LastDurationBalance(decimal lastBalance)
        {
            BankReconciliation.LastDurationBalance = lastBalance;
            return this;
        }

        public BankReconciliationModifier FromDate(DateTime dateFrom)
        {
            Check.IsValidDate(dateFrom, nameof(dateFrom));
            BankReconciliation.DateFrom = dateFrom;
            return this;
        }

        public BankReconciliationModifier ToDate(DateTime dateTo)
        {
            Check.IsValidDate(dateTo, nameof(dateTo));
            BankReconciliation.DateTo = dateTo;
            return this;
        }

        public BankReconciliation Confirm()
        {
            if (BankReconciliation.DateTo < BankReconciliation.DateFrom)
                throw new ArgumentOutOfRangeException(nameof(BankReconciliation.DateTo), "dateTo cannot be less than dateFrom");

            return BankReconciliation;
        }
    }
}