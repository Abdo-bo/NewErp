using System;

namespace Almotkaml.Accounting.Domain.ReceiptCashDetailFactory
{
    public interface IReceiptCashHolder
    {
        [Obsolete("better use the domain parameter")]
        IAccountingManualToHolder WithReceiptCashId(long receiptCashId);
        IAccountingManualToHolder WithReceiptCash(ReceiptCash receiptCash);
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
        IBondNumberStacoHolder WithDocumentNumber(string documentNumber);
    }
    public interface IBondNumberStacoHolder
    {
        IBankNameStacoHolder WithBondNumberStaco(string bondNumberStaco);
    }
    public interface IBankNameStacoHolder
    {
        IAccountNumberStacoHolder WithBankNameStaco(string bankNameStaco);
    }
    public interface IAccountNumberStacoHolder
    {
        IBankSupplyNumberStacoHolder WithAccountNumberStaco(string accountNumberStaco);
    }
    public interface IBankSupplyNumberStacoHolder
    {
        IAccountNumberListStacoHolder WithBankSupplyNumberStaco(string bankSupplyNumberStaco);
    }
    public interface IAccountNumberListStacoHolder
    {
        IOtherStacoHolder WithAccountNumberListStaco(string accountNumberListStaco);
    }
    public interface IOtherStacoHolder
    {
        IThatAboutStacoHolder WithOtherStaco(string otherStaco);
    }
    public interface IThatAboutStacoHolder
    {
        IBuild WithThatAboutStaco(string thatAboutStaco);
    }

    public interface IBuild
    {
        ReceiptCashDetail Biuld();
    }
}