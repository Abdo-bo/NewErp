namespace Almotkaml.Accounting.Domain.EntryDetailFactory
{
    public class EntryDetailModifier
    {
        internal EntryDetailModifier(EntryDetail entryDetail)
        {
            EntryDetail = entryDetail;
        }

        private EntryDetail EntryDetail { get; }

        public EntryDetailModifier Value(decimal value, AccountingType accountingType)
        {
            Check.MoreThanZero(value, nameof(value));
            Check.NotNull(accountingType, nameof(accountingType));

            if (accountingType == AccountingType.Debt)
            {
                EntryDetail.Debt = value;
                EntryDetail.Credit = 0;
            }
            if (accountingType == AccountingType.Credit)
            {
                EntryDetail.Credit = value;
                EntryDetail.Debt = 0;
            }
            return this;
        }

        public EntryDetailModifier DocumentNumber(string documentNumber)
        {
            EntryDetail.DocumentNumber = documentNumber;
            return this;
        }

        public EntryDetailModifier Notes(string notes)
        {
            EntryDetail.Notes = notes;
            return this;
        }

        public EntryDetailModifier BondNumber(long? bondNumber)
        {
            EntryDetail.BondNumber = bondNumber;
            return this;
        }

        public EntryDetailModifier AccountingManual(int accountingManualId)
        {
            Check.MoreThanZero(accountingManualId, nameof(accountingManualId));
            EntryDetail.AccountingManualId = accountingManualId;

            return this;
        }

        public EntryDetailModifier AccountingManual(AccountingManual accountingManual)
        {
            Check.NotNull(accountingManual, nameof(accountingManual));
            EntryDetail.AccountingManual = accountingManual;
            EntryDetail.AccountingManualId = accountingManual.AccountingManualId;
            return this;
        }

        public EntryDetailModifier CostCenter(int costCenterId)
        {
            Check.MoreThanZero(costCenterId, nameof(costCenterId));

            if (EntryDetail.CostCenterId != costCenterId)
            {
                EntryDetail.CostCenter = null;
                EntryDetail.CostCenterId = costCenterId;
            }
            return this;
        }
        public EntryDetailModifier CostCenter(CostCenter costCenter)
        {
            Check.NotNull(costCenter, nameof(costCenter));

            EntryDetail.CostCenter = costCenter;
            EntryDetail.CostCenterId = costCenter.CostCenterId;
            return this;
        }

        public EntryDetail Confirm()
        {
            return EntryDetail;
        }
    }
}