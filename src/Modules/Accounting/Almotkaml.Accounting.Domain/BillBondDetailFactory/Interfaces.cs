using System;

namespace Almotkaml.Accounting.Domain.BillBondDetailFactory
{

    public interface IBillBondHolder
    {
        [Obsolete("better use the domain parameter")]
        IAccountingManualFromHolder WithBillBondId(long billBondId);
        IAccountingManualFromHolder WithBillBond(BillBond billBond);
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
        BillBondDetail Biuld();
    }
}

