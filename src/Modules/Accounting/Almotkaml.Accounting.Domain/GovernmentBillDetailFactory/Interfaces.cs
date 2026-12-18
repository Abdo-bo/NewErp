using System;

namespace Almotkaml.Accounting.Domain.GovernmentBillDetailFactory
{
    public interface IGovernmentBillHolder
    {
        IDebtAccountHolder RelatedToGovernmentBillId(long governmentBillId);
        IDebtAccountHolder RelatedToGovernmentBill(GovernmentBill governmentBill);     
    }
    public interface IDebtAccountHolder
    {
        IStatementHolder WithDebtAccountId(int accountId);
        IStatementHolder WithDebtAccount(AccountingManual account);
       // IStatementHolder WithDebtAccount(AccountingManual account);
    }
    public interface IStatementHolder
    {
        IValueHolder WithStatement(decimal value);
    }
    public interface IValueHolder
    {
        IExtraDebtAccountHolder WithValue(string value);
    }
    public interface IExtraDebtAccountHolder 
    {
        //IDebtAccountHolder WithTaxAccoun(ISettings settings);
        //IDebtAccountHolder WithStampTaxAccoun(ISettings settings);
        //IDebtAccountHolder WithExtraDebtAccountId(int accountId, decimal value);
        //IDebtAccountHolder WithExtraDebtAccount(AccountingManual account, decimal value);
        IAuthorizationHolder WithExtraDebtAccount(int accountId);
    }
    public interface IAuthorizationHolder
    {
        IBuild WithAuthorization(int? Authorizationid);
    }
    public interface IBuild
    {
        GovernmentBillDetail Biuld();
    }
    
}
