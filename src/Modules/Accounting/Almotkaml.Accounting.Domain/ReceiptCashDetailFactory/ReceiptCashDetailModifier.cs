namespace Almotkaml.Accounting.Domain.ReceiptCashDetailFactory
{
    public class ReceiptCashDetailModifier
    {
        internal ReceiptCashDetailModifier(ReceiptCashDetail receiptCashDetail)
        {
            ReceiptCashDetail = receiptCashDetail;
        }
        private ReceiptCashDetail ReceiptCashDetail { get; }

        public ReceiptCashDetailModifier ComeToAccountingManual(int accountingManualId)
        {
            Check.MoreThanZero(accountingManualId, nameof(accountingManualId));
            ReceiptCashDetail.ToAccountingManualId = accountingManualId;

            return this;
        }

        public ReceiptCashDetailModifier ComeToAccountingManual(AccountingManual toAccountingManual)
        {
            Check.NotNull(toAccountingManual, nameof(toAccountingManual));

            ReceiptCashDetail.ToAccountingManual = toAccountingManual;
            ReceiptCashDetail.ToAccountingManualId = toAccountingManual.AccountingManualId;
            return this;
        }

        public ReceiptCashDetailModifier CostCenter(int costCenterId)
        {
            Check.MoreThanZero(costCenterId, nameof(costCenterId));

            if (ReceiptCashDetail.CostCenterId == costCenterId)
                return this;

            ReceiptCashDetail.CostCenter = null;
            ReceiptCashDetail.CostCenterId = costCenterId;
            return this;
        }

        public ReceiptCashDetailModifier CostCenter(CostCenter costCenter)
        {
            Check.NotNull(costCenter, nameof(costCenter));

            ReceiptCashDetail.CostCenterId = costCenter.CostCenterId;
            ReceiptCashDetail.CostCenter = costCenter;
            return this;
        }
        public ReceiptCashDetailModifier Value(decimal value, decimal exchangeRate)
        {
            Check.MoreThanZero(value, nameof(value));
            Check.MoreThanZero(exchangeRate, nameof(exchangeRate));
            ReceiptCashDetail.Value = value;
            ReceiptCashDetail.ExchangeRate = exchangeRate;

            return this;
        }

        public ReceiptCashDetailModifier AuthorizationNumber(string authorizationNumber)
        {
            ReceiptCashDetail.AuthorizationNumber = authorizationNumber;
            return this;
        }

        public ReceiptCashDetailModifier Notes()
        {
            ReceiptCashDetail.Notes = null;
            return this;
        }

        public ReceiptCashDetailModifier Notes(string notes)
        {
            ReceiptCashDetail.Notes = notes;
            return this;
        }

        public ReceiptCashDetailModifier DocumentNumber(string documentNumber)
        {
            ReceiptCashDetail.DocumentNumber = documentNumber;
            return this;
        }
        public ReceiptCashDetailModifier BondNumberStaco(string bondNumberStaco)
        {
            ReceiptCashDetail.BondNumberStaco = bondNumberStaco;
            return this;
        }

        public ReceiptCashDetailModifier BankNameStaco(string bankNameStaco)
        {
            ReceiptCashDetail.BankNameStaco = bankNameStaco;
            return this;
        }

        public ReceiptCashDetailModifier AccountNumberStaco(string accountNumberStaco)
        {
            ReceiptCashDetail.AccountNumberStaco = accountNumberStaco;
            return this;
        }

        public ReceiptCashDetailModifier BankSupplyNumberStaco(string bankSupplyNumberStaco)
        {
            ReceiptCashDetail.BankSupplyNumberStaco = bankSupplyNumberStaco;
            return this;
        }

        public ReceiptCashDetailModifier AccountNumberListStaco(string accountNumberListStaco)
        {
            ReceiptCashDetail.AccountNumberListStaco = accountNumberListStaco;
            return this;
        }

        public ReceiptCashDetailModifier OtherStaco(string otherStaco)
        {
            ReceiptCashDetail.OtherStaco = otherStaco;
            return this;
        }

        public ReceiptCashDetailModifier ThatAboutStaco(string thatAboutStaco)
        {
            ReceiptCashDetail.ThatAboutStaco = thatAboutStaco;
            return this;
        }

        public ReceiptCashDetail Confirm()
        {
            return ReceiptCashDetail;
        }
    }
}