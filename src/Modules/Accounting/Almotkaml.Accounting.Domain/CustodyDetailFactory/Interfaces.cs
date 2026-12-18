using System;

namespace Almotkaml.Accounting.Domain.CustodyDetailFactory
{

    public interface ICustodyHolder
    {
        [Obsolete("better use the domain parameter")]
        IAccountingManualFromHolder WithCustodyId(long custodyId);
        IAccountingManualFromHolder WithCustody(Custody custody);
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
        INotesHolder WithValue(decimal value, decimal exchangeRate);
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
        CustodyDetail Biuld();
    }
}

