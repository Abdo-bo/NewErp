using System;

namespace Almotkaml.Accounting.Domain.BillCashDetailFactory
{

    public interface IBillCashHolder
    {
        [Obsolete("better use the domain parameter")]
        IAccountingManualFromHolder WithBillCashId(long billCashId);
        IAccountingManualFromHolder WithBillCash(BillCash billCash);
    }

    public interface IAccountingManualFromHolder
    {
        ICostCenterHolder ComeFromAccountingManualId(int accountingManualId);
        ICostCenterHolder ComeFromAccountingManual(AccountingManual fromAccountingManual);
    }
    public interface ICostCenterHolder
    {
        IValueHolder WithCostCenterId(int costCenterId);
        IValueHolder WithCostCenter(CostCenter costCenter);
    }
    public interface IValueHolder
    {
        IAuthorizationNumberHolder WithValue(decimal value, decimal exchangeRate);
    }
    public interface IAuthorizationNumberHolder
    {
        INotesHolder AuthorizationNumber(string authorizationNumber);
    }
    public interface INotesHolder
    {
        IDocumentNumberHolder WithoutNotes();
        IDocumentNumberHolder WithNotes(string notes);
    }

    public interface IDocumentNumberHolder
    {
        IDeductionHolder WithDocumentNumber(string documentNumber);
    }
    public interface IDeductionHolder
    {
        IBuild WithDeduction(decimal deduction);
    }

    public interface IBuild
    {
        BillCashDetail Biuld();
    }
}

