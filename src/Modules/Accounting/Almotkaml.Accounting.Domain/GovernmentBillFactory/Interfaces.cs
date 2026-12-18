using System;

namespace Almotkaml.Accounting.Domain.GovernmentBillFactory
{
    public interface IPaymentTypeHolder
    {
        IBondNumberHolder BillBond();
        IReceiverHolder BillCash();
    }
    public interface IBondNumberHolder
    {
        IReceiverHolder WithBondNumber(long bondNumber);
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
        IDateHolder WithNumber(long number, string BillAsString);
    }

    public interface IDateHolder
    {
        IBondDateHolder WithDate(DateTime date);
    }
    public interface IBondDateHolder
    {
        IRecordNumberHolder WithBondDate(DateTime? date);
    }

    public interface IRecordNumberHolder
    {
        IFundBookHolder WithRecordNumber(int recordNumber);
    }

    public interface IFundBookHolder
    {
        ICostCenterHolder InFundBook(int fundBook, string fundBookString);
        ICostCenterHolder WithAuthorizationId(int? authorizationId);
        ICostCenterHolder WithAuthorization(Authorization authorization);
    }

    //public interface IAuthorizationHolder
    //{
    //    ICostCenterHolder WithAuthorizationId(int? authorizationId);
    //    ICostCenterHolder WithAuthorization(Authorization authorization);
    //}

    public interface ICostCenterHolder : IDebtAccountHolder
    {
        ICreditAccountHolder WithCostCenterId(int costCenterId);
        ICreditAccountHolder WithCostCenter(CostCenter costCenter);
    }
    public interface ICreditAccountHolder
    {
        IExtraDebtAccountHolder WithCreditAccountId(int accountId);
        IExtraDebtAccountHolder WithCreditAccount(AccountingManual account);

    }
    public interface IExtraDebtAccountHolder : IDebtAccountHolder
    {
        IDebtAccountHolder WithTaxAccoun(ISettings settings);
        IDebtAccountHolder WithStampTaxAccoun(ISettings settings);
    }
    public interface IDebtAccountHolder
    {
        IBuild WithDebtAccountId(int accountId);
        IBuild WithDebtAccount(AccountingManual account);
    }



    public interface IBuild
    {
        GovernmentBill Biuld();
    }
}
