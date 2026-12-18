namespace Almotkaml.Accounting.Domain.CustodyDetailFactory
{
    public class CustodyDetailModifier
    {
        internal CustodyDetailModifier(CustodyDetail custodyDetail)
        {
            CustodyDetail = custodyDetail;
        }
        private CustodyDetail CustodyDetail { get; }

        public CustodyDetailModifier ComeFromAccountingManual(int accountingManualId)
        {
            Check.MoreThanZero(accountingManualId, nameof(accountingManualId));
            CustodyDetail.FromAccountingManualId = accountingManualId;

            return this;
        }

        public CustodyDetailModifier ComeFromAccountingManual(AccountingManual fromAccountingManual)
        {
            Check.NotNull(fromAccountingManual, nameof(fromAccountingManual));

            CustodyDetail.FromAccountingManual = fromAccountingManual;
            CustodyDetail.FromAccountingManualId = fromAccountingManual.AccountingManualId;
            return this;
        }
        public CustodyDetailModifier CostCenter(int costCenterId)
        {
            Check.MoreThanZero(costCenterId, nameof(costCenterId));

            if (CustodyDetail.CostCenterId != costCenterId)
            {
                CustodyDetail.CostCenter = null;
                CustodyDetail.CostCenterId = costCenterId;
            }
            return this;
        }

        public CustodyDetailModifier CostCenter(CostCenter costCenter)
        {
            Check.NotNull(costCenter, nameof(costCenter));

            CustodyDetail.CostCenterId = costCenter.CostCenterId;
            CustodyDetail.CostCenter = costCenter;
            return this;
        }

        public CustodyDetailModifier Value(decimal value, decimal exchangeRate)
        {
            Check.MoreThanZero(value, nameof(value));
            Check.MoreThanZero(exchangeRate, nameof(exchangeRate));
            CustodyDetail.Value = value;
            CustodyDetail.ExchangeRate = exchangeRate;
            return this;
        }

        public CustodyDetailModifier Notes()
        {
            CustodyDetail.Notes = null;
            return this;
        }

        public CustodyDetailModifier Notes(string notes)
        {
            CustodyDetail.Notes = notes;
            return this;
        }

        public CustodyDetailModifier DocumentNumber(string documentNumber)
        {
            CustodyDetail.DocumentNumber = documentNumber;
            return this;
        }
        public CustodyDetail Confirm() => CustodyDetail;
    }
}