namespace Almotkaml.Accounting.Domain.BillBondDetailFactory
{
    public class BillBondDetailModifier
    {
        internal BillBondDetailModifier(BillBondDetail billBondDetail)
        {
            BillBondDetail = billBondDetail;
        }
        private BillBondDetail BillBondDetail { get; }

        public BillBondDetailModifier ComeFromAccountingManual(int accountingManualId)
        {
            Check.MoreThanZero(accountingManualId, nameof(accountingManualId));
            BillBondDetail.FromAccountingManualId = accountingManualId;

            return this;
        }

        public BillBondDetailModifier ComeFromAccountingManual(AccountingManual fromAccountingManual)
        {
            Check.NotNull(fromAccountingManual, nameof(fromAccountingManual));

            BillBondDetail.FromAccountingManual = fromAccountingManual;
            BillBondDetail.FromAccountingManualId = fromAccountingManual.AccountingManualId;
            return this;
        }
        public BillBondDetailModifier CostCenter(int costCenterId)
        {
            Check.MoreThanZero(costCenterId, nameof(costCenterId));

            if (BillBondDetail.CostCenterId != costCenterId)
            {
                BillBondDetail.CostCenter = null;
                BillBondDetail.CostCenterId = costCenterId;
            }
            return this;
        }

        public BillBondDetailModifier CostCenter(CostCenter costCenter)
        {
            Check.NotNull(costCenter, nameof(costCenter));

            BillBondDetail.CostCenterId = costCenter.CostCenterId;
            BillBondDetail.CostCenter = costCenter;
            return this;
        }

        public BillBondDetailModifier Value(decimal value, decimal exchangeRate)
        {
            Check.MoreThanZero(value, nameof(value));
            Check.MoreThanZero(exchangeRate, nameof(exchangeRate));
            BillBondDetail.Value = value;
            BillBondDetail.ExchangeRate = exchangeRate;
            return this;
        }

        public BillBondDetailModifier AuthorizationNumber(string authorizationNumber)
        {
            BillBondDetail.AuthorizationNumber = authorizationNumber;
            return this;
        }

        public BillBondDetailModifier Notes()
        {
            BillBondDetail.Notes = null;
            return this;
        }

        public BillBondDetailModifier Notes(string notes)
        {
            BillBondDetail.Notes = notes;
            return this;
        }

        public BillBondDetailModifier DocumentNumber(string documentNumber)
        {
            BillBondDetail.DocumentNumber = documentNumber;
            return this;
        }
        public BillBondDetailModifier WithDeduction(decimal deduction)
        {
            BillBondDetail.Deduction = deduction;
            return this;
        }

        public BillBondDetail Confirm()
        {
            return BillBondDetail;
        }
    }
}