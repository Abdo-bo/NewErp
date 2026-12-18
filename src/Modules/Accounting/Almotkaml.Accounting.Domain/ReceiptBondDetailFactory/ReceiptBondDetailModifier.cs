namespace Almotkaml.Accounting.Domain.ReceiptBondDetailFactory
{
    public class ReceiptBondDetailModifier
    {
        internal ReceiptBondDetailModifier(ReceiptBondDetail receiptBondDetail)
        {
            ReceiptBondDetail = receiptBondDetail;
        }
        private ReceiptBondDetail ReceiptBondDetail { get; }

        public ReceiptBondDetailModifier ComeToAccountingManual(int accountingManualId)
        {
            Check.MoreThanZero(accountingManualId, nameof(accountingManualId));
            ReceiptBondDetail.ToAccountingManualId = accountingManualId;

            return this;
        }

        public ReceiptBondDetailModifier ComeToAccountingManual(AccountingManual toAccountingManual)
        {
            Check.NotNull(toAccountingManual, nameof(toAccountingManual));

            ReceiptBondDetail.ToAccountingManual = toAccountingManual;
            ReceiptBondDetail.ToAccountingManualId = toAccountingManual.AccountingManualId;
            return this;
        }

        public ReceiptBondDetailModifier CostCenter(int costCenterId)
        {
            Check.MoreThanZero(costCenterId, nameof(costCenterId));

            if (ReceiptBondDetail.CostCenterId != costCenterId)
            {
                ReceiptBondDetail.CostCenter = null;
                ReceiptBondDetail.CostCenterId = costCenterId;
            }
            return this;
        }

        public ReceiptBondDetailModifier CostCenter(CostCenter costCenter)
        {
            Check.NotNull(costCenter, nameof(costCenter));

            ReceiptBondDetail.CostCenterId = costCenter.CostCenterId;
            ReceiptBondDetail.CostCenter = costCenter;
            return this;
        }
        public ReceiptBondDetailModifier Value(decimal value, decimal exchangeRate)
        {
            Check.MoreThanZero(value, nameof(value));
            Check.MoreThanZero(exchangeRate, nameof(exchangeRate));
            ReceiptBondDetail.Value = value;
            ReceiptBondDetail.ExchangeRate = exchangeRate;

            return this;
        }

        public ReceiptBondDetailModifier AuthorizationNumber(string authorizationNumber)
        {
            ReceiptBondDetail.AuthorizationNumber = authorizationNumber;
            return this;
        }

        public ReceiptBondDetailModifier Notes()
        {
            ReceiptBondDetail.Notes = null;
            return this;
        }

        public ReceiptBondDetailModifier Notes(string notes)
        {
            ReceiptBondDetail.Notes = notes;
            return this;
        }

        public ReceiptBondDetailModifier DocumentNumber(string documentNumber)
        {
            ReceiptBondDetail.DocumentNumber = documentNumber;
            return this;
        }
        public ReceiptBondDetail Confirm()
        {
            return ReceiptBondDetail;
        }
    }
}