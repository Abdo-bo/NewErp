using System;

namespace Almotkaml.Accounting.Domain.EntryDetailFactory
{
    public class EntryDetailBuilder : IEntryHolder, IValueHolder, IBondNumber, IDocumentNumberHolder, INotesHolder,
        IAccountingManualHolder, ICostCenterHolder, IBuild
    {
        internal EntryDetailBuilder() { }

        private EntryDetail EntryDetail { get; } = new EntryDetail();

        public IValueHolder WithEntry(long entryId)
        {
            Check.MoreThanZero(entryId, nameof(entryId));

            EntryDetail.EntryId = entryId;
            return this;
        }

        public IValueHolder WithEntry(Entry entry)
        {
            Check.NotNull(entry, nameof(entry));

            if (entry.IsDeported)
                throw new Exception("cannot modify deported entry");

            EntryDetail.Entry = entry;
            EntryDetail.EntryId = entry.EntryId;
            return this;
        }

        public IBondNumber WithValue(decimal value, AccountingType accountingType)
        {
            Check.MoreThanZero(value, nameof(value));
            Check.NotNull(accountingType, nameof(accountingType));

            if (accountingType == AccountingType.Debt)
                EntryDetail.Debt = value;

            if (accountingType == AccountingType.Credit)
                EntryDetail.Credit = value;

            return this;
        }
        public IDocumentNumberHolder WithBondNumber(long? bondNumber)
        {
            EntryDetail.BondNumber = bondNumber;

            return this;
        }
       
        public INotesHolder WithDocumentNumber(string documentNumber)
        {
            EntryDetail.DocumentNumber = documentNumber;
            return this;
        }

        public IAccountingManualHolder WithNotes(string notes)
        {
            EntryDetail.Notes = notes;
            return this;
        }

        public ICostCenterHolder WithAccountingManualId(int accountingManualId)
        {
            Check.MoreThanZero(accountingManualId, nameof(accountingManualId));
            EntryDetail.AccountingManualId = accountingManualId;

            return this;
        }

        public ICostCenterHolder WithAccountingManual(AccountingManual accountingManual)
        {
            Check.NotNull(accountingManual, nameof(accountingManual));
            EntryDetail.AccountingManual = accountingManual;
            EntryDetail.AccountingManualId = accountingManual.AccountingManualId;
            return this;
        }

        public IBuild WithCostCenterId(int costCenterId)
        {
            //Check.MoreThanZero(costCenterId, nameof(costCenterId));

            EntryDetail.CostCenterId = costCenterId;
            return this;
        }

        public IBuild WithCostCenter(CostCenter costCenter)
        {
            //Check.NotNull(costCenter, nameof(costCenter));

            EntryDetail.CostCenter = costCenter;
            EntryDetail.CostCenterId = costCenter.CostCenterId;
            return this;
        }

        public IBuild WithBondNumber(long bondNumber)
        {
            Check.MoreThanZero(bondNumber, nameof(bondNumber));
            EntryDetail.BondNumber = bondNumber;
            return this;
        }

        public EntryDetail Biuld()
        {
            return EntryDetail;
        }
    }
}