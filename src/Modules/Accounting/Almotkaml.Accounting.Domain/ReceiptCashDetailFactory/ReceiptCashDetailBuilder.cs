using System;

namespace Almotkaml.Accounting.Domain.ReceiptCashDetailFactory
{
    public class ReceiptCashDetailBuilder : IReceiptCashHolder, IAccountingManualToHolder, IValueHolder
        , IAuthorizationNumberHolder, INotesHolder, IDocumentNumberHolder, ICostCenterHolder
        , IBondNumberStacoHolder, IBankNameStacoHolder, IAccountNumberStacoHolder, IBankSupplyNumberStacoHolder
        , IAccountNumberListStacoHolder, IOtherStacoHolder, IThatAboutStacoHolder, IBuild

    {
        internal ReceiptCashDetailBuilder() { }

        private ReceiptCashDetail ReceiptCashDetail { get; } = new ReceiptCashDetail();

        public IAccountingManualToHolder WithReceiptCashId(long receiptCashId)
        {
            Check.MoreThanZero(receiptCashId, nameof(receiptCashId));
            ReceiptCashDetail.ReceiptCashId = receiptCashId;
            return this;
        }

        public IAccountingManualToHolder WithReceiptCash(ReceiptCash receiptCash)
        {
            Check.NotNull(receiptCash, nameof(receiptCash));

            if (receiptCash.IsClosed)
                throw new Exception("cannot modify closed document");

            ReceiptCashDetail.ReceiptCash = receiptCash;
            ReceiptCashDetail.ReceiptCashId = receiptCash.ReceiptCashId;
            return this;
        }

        public ICostCenterHolder ComeToAccountingManualId(int accountingManualId)
        {
            Check.MoreThanZero(accountingManualId, nameof(accountingManualId));
            ReceiptCashDetail.ToAccountingManualId = accountingManualId;

            return this;
        }

        public ICostCenterHolder ComeToAccountingManual(AccountingManual toAccountingManual)
        {
            Check.NotNull(toAccountingManual, nameof(toAccountingManual));

            ReceiptCashDetail.ToAccountingManual = toAccountingManual;
            ReceiptCashDetail.ToAccountingManualId = toAccountingManual.AccountingManualId;
            return this;
        }
        public IValueHolder WithCostCenterId(int costCenterId)
        {
            Check.MoreThanZero(costCenterId, nameof(costCenterId));
            ReceiptCashDetail.CostCenterId = costCenterId;
            return this;
        }

        public IValueHolder WithCostCenter(CostCenter costCenter)
        {
            Check.NotNull(costCenter, nameof(costCenter));

            ReceiptCashDetail.CostCenterId = costCenter.CostCenterId;
            ReceiptCashDetail.CostCenter = costCenter;
            return this;
        }

        public IAuthorizationNumberHolder WithValue(decimal value, decimal exchangeRate)
        {
            Check.MoreThanZero(value, nameof(value));
            Check.MoreThanZero(exchangeRate, nameof(exchangeRate));
            ReceiptCashDetail.Value = value;
            ReceiptCashDetail.ExchangeRate = exchangeRate;

            return this;
        }

        public INotesHolder AuthorizationNumber(string authorizationNumber)
        {
            ReceiptCashDetail.AuthorizationNumber = authorizationNumber;
            return this;
        }

        public IDocumentNumberHolder WithoutNotes()
        {
            ReceiptCashDetail.Notes = null;
            return this;
        }

        public IDocumentNumberHolder WithNotes(string notes)
        {
            ReceiptCashDetail.Notes = notes;
            return this;
        }

        public IBondNumberStacoHolder WithDocumentNumber(string documentNumber)
        {
            ReceiptCashDetail.DocumentNumber = documentNumber;
            return this;
        }


        public IBankNameStacoHolder WithBondNumberStaco(string bondNumberStaco)
        {
            ReceiptCashDetail.BondNumberStaco = bondNumberStaco;
            return this;
        }

        public IAccountNumberStacoHolder WithBankNameStaco(string bankNameStaco)
        {
            ReceiptCashDetail.BankNameStaco = bankNameStaco;
            return this;
        }

        public IBankSupplyNumberStacoHolder WithAccountNumberStaco(string accountNumberStaco)
        {
            ReceiptCashDetail.AccountNumberStaco = accountNumberStaco;
            return this;
        }

        public IAccountNumberListStacoHolder WithBankSupplyNumberStaco(string bankSupplyNumberStaco)
        {
            ReceiptCashDetail.BankSupplyNumberStaco = bankSupplyNumberStaco;
            return this;
        }

        public IOtherStacoHolder WithAccountNumberListStaco(string accountNumberListStaco)
        {
            ReceiptCashDetail.AccountNumberListStaco = accountNumberListStaco;
            return this;
        }

        public IThatAboutStacoHolder WithOtherStaco(string otherStaco)
        {
            ReceiptCashDetail.OtherStaco = otherStaco;
            return this;
        }

        public IBuild WithThatAboutStaco(string thatAboutStaco)
        {
            ReceiptCashDetail.ThatAboutStaco = thatAboutStaco;
            return this;
        }

        public ReceiptCashDetail Biuld()
        {
            return ReceiptCashDetail;
        }

    }
}