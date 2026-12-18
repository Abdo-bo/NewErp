namespace Almotkaml.Accounting.Domain.BillCashDetailFactory
{
    public class BillCashDetailModifier
    {
        internal BillCashDetailModifier(BillCashDetail billCashDetail)
        {
            BillCashDetail = billCashDetail;
        }
        private BillCashDetail BillCashDetail { get; }

        public BillCashDetailModifier ComeFromAccountingManual(int accountingManualId)
        {
            Check.MoreThanZero(accountingManualId, nameof(accountingManualId));
            BillCashDetail.FromAccountingManualId = accountingManualId;

            return this;
        }

        public BillCashDetailModifier ComeFromAccountingManual(AccountingManual fromAccountingManual)
        {
            Check.NotNull(fromAccountingManual, nameof(fromAccountingManual));

            BillCashDetail.FromAccountingManual = fromAccountingManual;
            BillCashDetail.FromAccountingManualId = fromAccountingManual.AccountingManualId;
            return this;
        }

        public BillCashDetailModifier CostCenter(int costCenterId)
        {
            Check.MoreThanZero(costCenterId, nameof(costCenterId));

            if (BillCashDetail.CostCenterId != costCenterId)
            {
                BillCashDetail.CostCenter = null;
                BillCashDetail.CostCenterId = costCenterId;
            }
            return this;
        }

        public BillCashDetailModifier CostCenter(CostCenter costCenter)
        {
            Check.NotNull(costCenter, nameof(costCenter));

            BillCashDetail.CostCenterId = costCenter.CostCenterId;
            BillCashDetail.CostCenter = costCenter;
            return this;
        }

        public BillCashDetailModifier Value(decimal value, decimal exchangeRate)
        {
            Check.MoreThanZero(value, nameof(value));
            Check.MoreThanZero(exchangeRate, nameof(exchangeRate));
            BillCashDetail.Value = value;
            BillCashDetail.ExchangeRate = exchangeRate;
            return this;
        }

        public BillCashDetailModifier AuthorizationNumber(string authorizationNumber)
        {
            BillCashDetail.AuthorizationNumber = authorizationNumber;
            return this;
        }

        public BillCashDetailModifier Notes()
        {
            BillCashDetail.Notes = null;
            return this;
        }

        public BillCashDetailModifier Notes(string notes)
        {
            BillCashDetail.Notes = notes;
            return this;
        }



        public BillCashDetailModifier DocumentNumber(string documentNumber)
        {
            BillCashDetail.DocumentNumber = documentNumber;
            return this;
        }
        public BillCashDetailModifier Deduction(decimal deduction)
        {
            BillCashDetail.Deduction = deduction;
            return this;
        }

        public BillCashDetail Confirm()
        {
            return BillCashDetail;
        }
    }
}