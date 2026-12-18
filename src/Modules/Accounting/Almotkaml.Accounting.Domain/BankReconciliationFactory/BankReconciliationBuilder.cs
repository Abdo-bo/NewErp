using System;

namespace Almotkaml.Accounting.Domain.BankReconciliationFactory
{
    public class BankReconciliationBuilder : IBankAccountHolder, IFirstDurationBalanceHolder, ILastDurationBalanceHolder
        , IDateFromHolder, IDateToHolder, IBuild
    {
        internal BankReconciliationBuilder() { }
        private BankReconciliation BankReconciliation { get; } = new BankReconciliation();


        public IFirstDurationBalanceHolder WithBankAccountId(int accountingManualId)
        {
            Check.MoreThanZero(accountingManualId, nameof(accountingManualId));
            BankReconciliation.BankAccountId = accountingManualId;
            return this;
        }

        public IFirstDurationBalanceHolder WithBankAccount(AccountingManual accountingManual)
        {
            Check.NotNull(accountingManual, nameof(accountingManual));
            BankReconciliation.BankAccount = accountingManual;
            BankReconciliation.BankAccountId = accountingManual.AccountingManualId;
            return this;
        }

        public ILastDurationBalanceHolder WithFirstDurationBalance(decimal firstBalance)
        {
            BankReconciliation.FirstDurationBalance = firstBalance;
            return this;
        }

        public IDateFromHolder WithLastDurationBalance(decimal lastBalance)
        {
            BankReconciliation.LastDurationBalance = lastBalance;
            return this;
        }

        public IDateToHolder FromDate(DateTime dateFrom)
        {
            Check.IsValidDate(dateFrom, nameof(dateFrom));
            BankReconciliation.DateFrom = dateFrom;
            return this;
        }

        public IBuild ToDate(DateTime dateTo)
        {
            Check.IsValidDate(dateTo, nameof(dateTo));

            if(dateTo < BankReconciliation.DateFrom)
                throw new ArgumentOutOfRangeException(nameof(dateTo), "dateTo cannot be less than dateFrom");

            BankReconciliation.DateTo = dateTo;
            return this;
        }

        public BankReconciliation Build() => BankReconciliation;
    }
}