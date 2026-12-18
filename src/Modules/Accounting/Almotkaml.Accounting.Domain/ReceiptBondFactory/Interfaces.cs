using System;

namespace Almotkaml.Accounting.Domain.ReceiptBondFactory
{
    public interface IBondNumberHolder
    {
        IReceiverHolder WithBondNumber(string bondNumber);
    }
    public interface IReceiverHolder
    {
        IStatementHolder WithReceiver(string receiver);
    }
    public interface IStatementHolder
    {
        INumberHolder WithStatement(string statement);
    }

    public interface INumberHolder
    {
        IDateHolder WithNumber(long number);
    }
    public interface IDateHolder
    {
        IAccountingManualFromHolder WithDate(DateTime date);
    }
    public interface IAccountingManualFromHolder
    {
        IBuild GoesFromAccountingManualId(int accountingManualId);
        IBuild GoesFromAccountingManual(AccountingManual accountingManualFrom);
    }

    public interface IBuild
    {
        ReceiptBond Biuld();
    }
}