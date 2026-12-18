using System;

namespace Almotkaml.Accounting.Domain.CustodyFactory
{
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
        IBankHolder GoesToAccountingManualId(int accountingManualId);
        IBankHolder GoesToAccountingManual(AccountingManual accountingManualTo);
    }

    public interface IBankHolder : IBuild
    {
        IBuild RelatedToAccount(int? relatedToAccountId);
        IBuild RelatedToAccount(AccountingManual relatedToAccount);
    }

    public interface IBuild
    {
        Custody Biuld();
    }
}
