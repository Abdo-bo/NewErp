using System;

namespace Almotkaml.Accounting.Domain.CustodyDetailFactory
{
    public class CustodyDetailBuilder : ICustodyHolder, IAccountingManualFromHolder, IValueHolder
        , INotesHolder, IDocumentNumberHolder, ICostCenterHolder, IBuild
    {
        internal CustodyDetailBuilder() { }

        private CustodyDetail CustodyDetail { get; } = new CustodyDetail();

        public IAccountingManualFromHolder WithCustodyId(long custodyId)
        {
            Check.MoreThanZero(custodyId, nameof(custodyId));
            CustodyDetail.CustodyId = custodyId;
            return this;
        }

        public IAccountingManualFromHolder WithCustody(Custody custody)
        {
            Check.NotNull(custody, nameof(custody));

            if (custody.IsClosed)
                throw new Exception("cannot modify closed document");

            CustodyDetail.Custody = custody;
            CustodyDetail.CustodyId = custody.CustodyId;
            return this;
        }

        public ICostCenterHolder ComeFromAccountingManualId(int accountingManualId)
        {
            Check.MoreThanZero(accountingManualId, nameof(accountingManualId));
            CustodyDetail.FromAccountingManualId = accountingManualId;

            return this;
        }

        public ICostCenterHolder ComeFromAccountingManual(AccountingManual fromAccountingManual)
        {
            Check.NotNull(fromAccountingManual, nameof(fromAccountingManual));

            CustodyDetail.FromAccountingManual = fromAccountingManual;
            CustodyDetail.FromAccountingManualId = fromAccountingManual.AccountingManualId;
            return this;
        }
        public IValueHolder WithCostCenterId(int costCenterId)
        {
            Check.MoreThanZero(costCenterId, nameof(costCenterId));

            CustodyDetail.CostCenterId = costCenterId;
            return this;
        }

        public IValueHolder WithCostCenter(CostCenter costCenter)
        {
            Check.NotNull(costCenter, nameof(costCenter));

            CustodyDetail.CostCenterId = costCenter.CostCenterId;
            CustodyDetail.CostCenter = costCenter;
            return this;
        }
        public INotesHolder WithValue(decimal value, decimal exchangeRate)
        {
            Check.MoreThanZero(value, nameof(value));
            Check.MoreThanZero(exchangeRate, nameof(exchangeRate));
            CustodyDetail.Value = value;
            CustodyDetail.ExchangeRate = exchangeRate;

            return this;
        }

        public IDocumentNumberHolder WithoutNotes()
        {
            CustodyDetail.Notes = null;

            return this;
        }

        public IDocumentNumberHolder WithNotes(string notes)
        {
            CustodyDetail.Notes = notes;
            return this;
        }

        public IBuild WithDocumentNumber(string documentNumber)
        {
            CustodyDetail.DocumentNumber = documentNumber;
            return this;
        }

        public CustodyDetail Biuld() => CustodyDetail;
    }
}