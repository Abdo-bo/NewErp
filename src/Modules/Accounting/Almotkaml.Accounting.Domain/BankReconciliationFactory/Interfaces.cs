using System;

namespace Almotkaml.Accounting.Domain.BankReconciliationFactory
{
    public interface IBankAccountHolder
    {
        IFirstDurationBalanceHolder WithBankAccountId(int accountingManualId);
        IFirstDurationBalanceHolder WithBankAccount(AccountingManual accountingManual);
    }

    public interface IFirstDurationBalanceHolder
    {
        ILastDurationBalanceHolder WithFirstDurationBalance(decimal firstBalance);
    }

    public interface ILastDurationBalanceHolder
    {
        IDateFromHolder WithLastDurationBalance(decimal lastBalance);
    }

    public interface IDateFromHolder
    {
        IDateToHolder FromDate(DateTime dateFrom);
    }

    public interface IDateToHolder
    {
        IBuild ToDate(DateTime dateTo);
    }

    public interface IBuild
    {
        BankReconciliation Build();
    }
}

