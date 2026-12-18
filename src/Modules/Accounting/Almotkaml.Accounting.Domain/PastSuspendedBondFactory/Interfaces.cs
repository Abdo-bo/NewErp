using System;

namespace Almotkaml.Accounting.Domain.PastSuspendedBondFactory
{
    public interface IBankAccountHolder
    {
        IBondNumberHolder WithBankAccountId(int bankAccountId);
        IBondNumberHolder WithBankAccount(AccountingManual bankAccount);
    }

    public interface IBondNumberHolder
    {
        IValueHolder WithBondNumber(string bondNumber);
    }

    public interface IValueHolder
    {
        IDateHolder WithValue(decimal value);
    }

    public interface IDateHolder
    {
        INoteHolder OnDate(DateTime date);
    }

    public interface INoteHolder
    {
        IBuild WithNote(string note);
    }

    public interface IBuild
    {
        PastSuspendedBond Build();
    }
}
