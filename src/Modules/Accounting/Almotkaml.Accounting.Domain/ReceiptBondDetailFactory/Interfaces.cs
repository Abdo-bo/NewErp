using System;

namespace Almotkaml.Accounting.Domain.ReceiptBondDetailFactory
{
    public interface IReceiptBondHolder
    {
        [Obsolete("better use the domain parameter")]
        IAccountingManualToHolder WithReceiptBondId(long receiptBondId);
        IAccountingManualToHolder WithReceiptBond(ReceiptBond receiptBond);
    }

    public interface IAccountingManualToHolder
    {
        ICostCenterHolder ComeToAccountingManualId(int accountingManualId);
        ICostCenterHolder ComeToAccountingManual(AccountingManual toAccountingManual);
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
        IBuild WithDocumentNumber(string documentNumber);
    }

    public interface IBuild
    {
        ReceiptBondDetail Biuld();
    }
}