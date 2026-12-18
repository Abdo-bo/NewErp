using System;

namespace Almotkaml.Accounting.Domain.BillCashFactory
{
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
        IAccountingManualToHolder WithDate(DateTime date);
    }
    public interface IAccountingManualToHolder
    {
        IBuild GoesToAccountingManualId(int accountingManualId);
        IBuild GoesToAccountingManual(AccountingManual accountingManualTo);
    }

    public interface IBuild
    {
        BillCash Biuld();
    }
}
