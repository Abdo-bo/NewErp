using System;

namespace Almotkaml.Accounting.Domain.ReceiptBondDetailFactory
{
    public class ReceiptBondDetailBuilder : IReceiptBondHolder, IAccountingManualToHolder, IValueHolder
        , IAuthorizationNumberHolder, INotesHolder, IDocumentNumberHolder, ICostCenterHolder, IBuild
    {
        internal ReceiptBondDetailBuilder() { }

        private ReceiptBondDetail ReceiptBondDetail { get; } = new ReceiptBondDetail();

        public IAccountingManualToHolder WithReceiptBondId(long receiptBondId)
        {
            Check.MoreThanZero(receiptBondId, nameof(receiptBondId));
            ReceiptBondDetail.ReceiptBondId = receiptBondId;
            return this;
        }

        public IAccountingManualToHolder WithReceiptBond(ReceiptBond receiptBond)
        {
            Check.NotNull(receiptBond, nameof(receiptBond));

            if (receiptBond.IsClosed)
                throw new Exception("cannot modify closed document");

            ReceiptBondDetail.ReceiptBond = receiptBond;
            ReceiptBondDetail.ReceiptBondId = receiptBond.ReceiptBondId;
            return this;
        }

        public ICostCenterHolder ComeToAccountingManualId(int accountingManualId)
        {
            Check.MoreThanZero(accountingManualId, nameof(accountingManualId));
            ReceiptBondDetail.ToAccountingManualId = accountingManualId;

            return this;
        }

        public ICostCenterHolder ComeToAccountingManual(AccountingManual toAccountingManual)
        {
            Check.NotNull(toAccountingManual, nameof(toAccountingManual));

            ReceiptBondDetail.ToAccountingManual = toAccountingManual;
            ReceiptBondDetail.ToAccountingManualId = toAccountingManual.AccountingManualId;
            return this;
        }

        public IValueHolder WithCostCenterId(int costCenterId)
        {
            Check.MoreThanZero(costCenterId, nameof(costCenterId));

            ReceiptBondDetail.CostCenterId = costCenterId;
            return this;
        }

        public IValueHolder WithCostCenter(CostCenter costCenter)
        {
            Check.NotNull(costCenter, nameof(costCenter));

            ReceiptBondDetail.CostCenterId = costCenter.CostCenterId;
            ReceiptBondDetail.CostCenter = costCenter;
            return this;
        }

        public IAuthorizationNumberHolder WithValue(decimal value, decimal exchangeRate)
        {
            Check.MoreThanZero(value, nameof(value));
            Check.MoreThanZero(exchangeRate, nameof(exchangeRate));
            ReceiptBondDetail.Value = value;
            ReceiptBondDetail.ExchangeRate = exchangeRate;

            return this;
        }

        public INotesHolder AuthorizationNumber(string authorizationNumber)
        {
            ReceiptBondDetail.AuthorizationNumber = authorizationNumber;
            return this;
        }

        public IDocumentNumberHolder WithoutNotes()
        {
            ReceiptBondDetail.Notes = null;
            return this;
        }

        public IDocumentNumberHolder WithNotes(string notes)
        {
            ReceiptBondDetail.Notes = notes;
            return this;
        }

        public IBuild WithDocumentNumber(string documentNumber)
        {
            ReceiptBondDetail.DocumentNumber = documentNumber;
            return this;
        }

        public ReceiptBondDetail Biuld()
        {
            return ReceiptBondDetail;
        }
    }
}