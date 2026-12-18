using System;

namespace Almotkaml.Accounting.Domain.SaleInvoiceFactory
{
    public interface INoteHolder
    {
        IValueHolder WithNote(string note);
    }
    public interface IValueHolder
    {
        INumberHolder WithValue(decimal value);
    }
    public interface INumberHolder
    {
        ICostCenerIdHolder WithNumber(long number);
    }
    public interface ICostCenerIdHolder
    {
        ICreditAccountHolder withCostCenterId(int costcenterid);
        ICreditAccountHolder WithCostCenter(CostCenter costCenter);
    }
    public interface ICreditAccountHolder
    {
        IDeditAccountHolder WithCreditAccountId(int creditAccountId);
        IDeditAccountHolder WithCreditAccount(AccountingManual creditAccount);
    }
    public interface IDeditAccountHolder
    {
        IEntryHolder WithDebtAccountId(int debtAccount);
        IEntryHolder WithDebtAccount(AccountingManual debtAccount);
    }
    public interface IEntryHolder
    {
        IDateHolder WithExchangee_Rate(decimal Exchangee_Rate);
    }

    public interface IDateHolder
    {
        IBuild WithExchangee_Rate(DateTime DATE);
    }

    public interface IBuild
    {
        SaleInvoice Biuld();
    }
}
