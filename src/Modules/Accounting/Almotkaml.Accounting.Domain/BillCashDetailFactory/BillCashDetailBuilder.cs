using System;

namespace Almotkaml.Accounting.Domain.BillCashDetailFactory
{
    public class BillCashDetailBuilder : IBillCashHolder, IAccountingManualFromHolder, IValueHolder
        , IAuthorizationNumberHolder, INotesHolder, IDocumentNumberHolder, ICostCenterHolder, IDeductionHolder, IBuild
    {
        internal BillCashDetailBuilder() { }

        private BillCashDetail BillCashDetail { get; } = new BillCashDetail();

        public IAccountingManualFromHolder WithBillCashId(long billCashId)
        {
            Check.MoreThanZero(billCashId, nameof(billCashId));
            BillCashDetail.BillCashId = billCashId;
            return this;
        }

        public IAccountingManualFromHolder WithBillCash(BillCash billCash)
        {
            Check.NotNull(billCash, nameof(billCash));

            if (billCash.IsClosed)
                throw new Exception("cannot modify closed document");

            BillCashDetail.BillCash = billCash;
            BillCashDetail.BillCashId = billCash.BillCashId;
            return this;
        }

        public ICostCenterHolder ComeFromAccountingManualId(int accountingManualId)
        {
            Check.MoreThanZero(accountingManualId, nameof(accountingManualId));
            BillCashDetail.FromAccountingManualId = accountingManualId;

            return this;
        }

        public ICostCenterHolder ComeFromAccountingManual(AccountingManual fromAccountingManual)
        {
            Check.NotNull(fromAccountingManual, nameof(fromAccountingManual));

            BillCashDetail.FromAccountingManual = fromAccountingManual;
            BillCashDetail.FromAccountingManualId = fromAccountingManual.AccountingManualId;
            return this;
        }

        public IValueHolder WithCostCenterId(int costCenterId)
        {
            Check.MoreThanZero(costCenterId, nameof(costCenterId));

            BillCashDetail.CostCenterId = costCenterId;
            return this;
        }

        public IValueHolder WithCostCenter(CostCenter costCenter)
        {
            Check.NotNull(costCenter, nameof(costCenter));

            BillCashDetail.CostCenterId = costCenter.CostCenterId;
            BillCashDetail.CostCenter = costCenter;
            return this;
        }

        public IAuthorizationNumberHolder WithValue(decimal value, decimal exchangeRate)
        {
            Check.MoreThanZero(value, nameof(value));
            Check.MoreThanZero(exchangeRate, nameof(exchangeRate));
            BillCashDetail.Value = value;
            BillCashDetail.ExchangeRate = exchangeRate;

            return this;
        }

        public INotesHolder AuthorizationNumber(string authorizationNumber)
        {
            BillCashDetail.AuthorizationNumber = authorizationNumber;
            return this;
        }

        public IDocumentNumberHolder WithoutNotes()
        {
            BillCashDetail.Notes = null;
            return this;
        }

        public IDocumentNumberHolder WithNotes(string notes)
        {
            BillCashDetail.Notes = notes;
            return this;
        }

        public IDeductionHolder WithDocumentNumber(string documentNumber)
        {
            BillCashDetail.DocumentNumber = documentNumber;
            return this;
        }

        public IBuild WithDeduction(decimal deduction)
        {
            BillCashDetail.Deduction = deduction;
            return this;
        }
        public BillCashDetail Biuld()
        {
            return BillCashDetail;
        }


    }
}