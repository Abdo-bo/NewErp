using System;

namespace Almotkaml.Accounting.Domain.GovernmentCustodyFactory
{
    public interface ICustodyTypeHolder
    {
        IReceiverHolder Close();
        ICreditAccountHolder Recover();
    }

    public interface ICreditAccountHolder
    {
        IPaymentTypeHolder WithCreditAccount(int accountingManualId);
        IPaymentTypeHolder WithCreditAccount(AccountingManual accountingManual);
    }

    public interface IPaymentTypeHolder
    {
        IBondNumberHolder BillBond();
        IReceiverHolder BillCash();
    }

    public interface IBondNumberHolder
    {
        IFundBookHolder WithBondNumber(long bondNumber);
    }

    public interface IFundBookHolder
    {
        IReceiverHolder InFundBook(int fundBook);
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
        IRecordNumberHolder WithDate(DateTime date);
    }

    public interface IRecordNumberHolder
    {
        ICostCenterHolder WithRecordNumber(int recordNumber);
    }

    public interface ICostCenterHolder
    {
        ICustodyAccountHolder WithCostCenterId(int costCenterId);
        ICustodyAccountHolder WithCostCenter(CostCenter costCenter);
    }

    public interface ICustodyAccountHolder
    {
    //stop by ali and need to reviwe whith ali ismael 26-07-2019
        //IFakeAccountHolder WithCustodyAccountId(int accountId);
        //IFakeAccountHolder WithCustodyAccount(AccountingManual account);
        IBuild WithCustodyAccountId(int accountId);
        IBuild WithCustodyAccount(AccountingManual account);
    }
    //stop by ali and need to reviwe whith ali ismael 26-07-2019

    //public interface IFakeAccountHolder
    //{
    //    IBuild WithFakeAccountId(int? accountId);
    //    IBuild WithFakeAccount(AccountingManual account);
    //}

    public interface IBuild
    {
        GovernmentCustody Biuld();
    }
}
