namespace Almotkaml.Accounting.Domain.AccountingManualFactory
{
    public interface INameHolder
    {
        INumberHolder WithName(string name);
    }

    public interface INumberHolder
    {
        ILevelHolder WithNumber(string number);
    }

    public interface ILevelHolder
    {
        IParentHolder OnLevelOf(AccountingLevel level);
        IParentHolder OnLevelId(short levelId);
    }

    public interface IParentHolder
    {
        IBalanceHolder HaveNoParent();
        IBalanceHolder HaveAParentId(int? parentId);
        IBalanceHolder HaveAParent(AccountingManual parent);
    }

    public interface IBalanceHolder
    {
        IOldNumberHolder WithNoBalance();
        IOldNumberHolder WithBalance(decimal balance);
    }

    public interface IOldNumberHolder
    {
        IYearHolder WithNoOldNumber();
        IYearHolder WithOldNumber(string oldNumber);
    }

    public interface IYearHolder
    {
        IDebtOrCreditHolder InYear(int year);
    }

    public interface IDebtOrCreditHolder
    {
        IBuild DebtOrCredit(AccountingType debtOrCredit);
    }

    public interface IBuild
    {
        AccountingManual Build();
    }
}