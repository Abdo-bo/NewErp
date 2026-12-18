using System;

namespace Almotkaml.Accounting.Domain.EntryDetailFactory
{
    public interface IEntryHolder
    {
        [Obsolete("better use the domain parameter")]
        IValueHolder WithEntry(long entryId);
        IValueHolder WithEntry(Entry entry);
    }
    public interface IValueHolder
    {
        IBondNumber WithValue(decimal value, AccountingType accountingType);
    }
    public interface IBondNumber
    {
        IDocumentNumberHolder WithBondNumber(long? bondNumber);
    }
    public interface IDocumentNumberHolder
    {
        INotesHolder WithDocumentNumber(string documentNumber);
    }
    public interface INotesHolder
    {
        IAccountingManualHolder WithNotes(string notes);
    }
    public interface IAccountingManualHolder
    {
        ICostCenterHolder WithAccountingManualId(int accountingManualId);
        ICostCenterHolder WithAccountingManual(AccountingManual accountingManual);
    }

    public interface ICostCenterHolder
    {
        IBuild WithCostCenterId(int costCenterId);
        IBuild WithCostCenter(CostCenter costCenter);
    }
    public interface IBuild
    {
        EntryDetail Biuld();
    }
}
