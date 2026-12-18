using System;

namespace Almotkaml.Accounting.Domain.BillBondDetailFactory
{
    public class BillBondDetailBuilder : IBillBondHolder, IAccountingManualFromHolder, IValueHolder
        , IAuthorizationNumberHolder, INotesHolder, IDocumentNumberHolder, ICostCenterHolder, IDeductionHolder,
         IBuild
    {
        internal BillBondDetailBuilder() { }

        private BillBondDetail BillBondDetail { get; } = new BillBondDetail();

        public IAccountingManualFromHolder WithBillBondId(long billBondId)
        {
            Check.MoreThanZero(billBondId, nameof(billBondId));
            BillBondDetail.BillBondId = billBondId;
            return this;
        }

        public IAccountingManualFromHolder WithBillBond(BillBond billBond)
        {
            Check.NotNull(billBond, nameof(billBond));

            if (billBond.IsClosed)
                throw new Exception("cannot modify closed document");

            BillBondDetail.BillBond = billBond;
            BillBondDetail.BillBondId = billBond.BillBondId;
            return this;
        }

        public ICostCenterHolder ComeFromAccountingManualId(int accountingManualId)
        {
            Check.MoreThanZero(accountingManualId, nameof(accountingManualId));
            BillBondDetail.FromAccountingManualId = accountingManualId;

            return this;
        }

        public ICostCenterHolder ComeFromAccountingManual(AccountingManual fromAccountingManual)
        {
            Check.NotNull(fromAccountingManual, nameof(fromAccountingManual));

            BillBondDetail.FromAccountingManual = fromAccountingManual;
            BillBondDetail.FromAccountingManualId = fromAccountingManual.AccountingManualId;
            return this;
        }
        public IValueHolder WithCostCenterId(int costCenterId)
        {
            Check.MoreThanZero(costCenterId, nameof(costCenterId));

            BillBondDetail.CostCenterId = costCenterId;
            return this;
        }

        public IValueHolder WithCostCenter(CostCenter costCenter)
        {
            Check.NotNull(costCenter, nameof(costCenter));

            BillBondDetail.CostCenterId = costCenter.CostCenterId;
            BillBondDetail.CostCenter = costCenter;
            return this;
        }
        public IAuthorizationNumberHolder WithValue(decimal value, decimal exchangeRate)
        {
            Check.MoreThanZero(value, nameof(value));
            Check.MoreThanZero(exchangeRate, nameof(exchangeRate));
            BillBondDetail.Value = value;
            BillBondDetail.ExchangeRate = exchangeRate;

            return this;
        }

        public INotesHolder AuthorizationNumber(string authorizationNumber)
        {
            //Check.NotEmpty(authorizationNumber, nameof(authorizationNumber));
            BillBondDetail.AuthorizationNumber = authorizationNumber;

            return this;
        }

        public IDocumentNumberHolder WithoutNotes()
        {
            BillBondDetail.Notes = null;

            return this;
        }

        public IDocumentNumberHolder WithNotes(string notes)
        {
            BillBondDetail.Notes = notes;
            return this;
        }

        public IDeductionHolder WithDocumentNumber(string documentNumber)
        {
            BillBondDetail.DocumentNumber = documentNumber;
            return this;
        }
        public IBuild WithDeduction(decimal deduction)
        {
            BillBondDetail.Deduction = deduction;
            return this;
        }

        public BillBondDetail Biuld()
        {
            return BillBondDetail;
        }

    }
}