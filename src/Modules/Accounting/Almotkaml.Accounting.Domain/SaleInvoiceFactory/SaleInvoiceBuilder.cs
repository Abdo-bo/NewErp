using System;

namespace Almotkaml.Accounting.Domain.SaleInvoiceFactory
{
    public class SaleInvoiceBuilder : INoteHolder, IValueHolder, INumberHolder,ICostCenerIdHolder, ICreditAccountHolder, IDeditAccountHolder
        , IEntryHolder, IDateHolder,IBuild

    {
        internal SaleInvoiceBuilder() { }

        private SaleInvoice SaleInvoice { get; } = new SaleInvoice();
        public INumberHolder WithValue(decimal value)
        {
            Check.MoreThanZero(value, nameof(value));
            SaleInvoice.Value = value;
            return this;
        }


        public ICreditAccountHolder WithCostCenter(CostCenter costCenter)
        {
            Check.NotNull(costCenter, nameof(costCenter));
            SaleInvoice.CostCenter = costCenter;
            SaleInvoice.CostCenterId = costCenter.CostCenterId;
            return this;
        }

        public ICreditAccountHolder withCostCenterId(int costcenterid)
        {
            SaleInvoice.CostCenterId = costcenterid;
            return this;
        }

        public IDeditAccountHolder WithCreditAccount(AccountingManual creditAccount)
        {
            Check.NotNull(creditAccount, nameof(creditAccount));
            SaleInvoice.CreditAccount = creditAccount;
            SaleInvoice.CreditAccountId = creditAccount.AccountingManualId;
            return this;
        }

        public IDeditAccountHolder WithCreditAccountId(int creditAccountId)
        {
            SaleInvoice.CreditAccountId = creditAccountId;
            return this;
        }

        public IEntryHolder WithDebtAccount(AccountingManual debtAccount)
        {
            Check.NotNull(debtAccount, nameof(debtAccount));
            SaleInvoice.DebtAccount = debtAccount;
            SaleInvoice.DebtAccountId = debtAccount.AccountingManualId;
            return this;
        }

        public IEntryHolder WithDebtAccountId(int debtAccount)
        {
            SaleInvoice.DebtAccountId = debtAccount;
            return this;
        }

        IDateHolder Withdate(DateTime date)
        {
            SaleInvoice.Date = date;
            return this;
        }

        public IDeditAccountHolder WithExchangee_Rate(int Exchangee_Rate)
        {
            SaleInvoice.Exchangee_Rate = Exchangee_Rate;
            return this;
        }

        public IValueHolder WithNote(string note)
        {
            //Check.NotEmpty(note, nameof(note));
            SaleInvoice.Note = note;
            return this;
        }

        public ICostCenerIdHolder WithNumber(long number)
        {
            Check.MoreThanZero(number, nameof(number));
            SaleInvoice.Number =(int) number;
            return this;
        }

        public SaleInvoice Biuld() => SaleInvoice;

     
        public IBuild WithExchangee_Rate(DateTime DATE)
        {
            SaleInvoice.Date = DATE;
            return this;
        }

        public IDateHolder WithExchangee_Rate(decimal Exchangee_Rate)
        {
            SaleInvoice.Exchangee_Rate = Exchangee_Rate;
            return this;
        }
    }
}