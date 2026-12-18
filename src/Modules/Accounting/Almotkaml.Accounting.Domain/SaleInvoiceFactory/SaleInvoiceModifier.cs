using System;

namespace Almotkaml.Accounting.Domain.SaleInvoiceFactory
{
    public class SaleInvoiceModifier
    {
        internal SaleInvoiceModifier(SaleInvoice SaleInvoice)
        {
            SaleInvoice = SaleInvoice;
        }

        private SaleInvoice SaleInvoice { get; }           
        public SaleInvoiceModifier Note(string note)
        {
            Check.NotEmpty(note, nameof(note));
            SaleInvoice.Note = note;

            return this;
        }
        public SaleInvoiceModifier Value(decimal value)
        {
            Check.MoreThanZero(value, nameof(value));
            SaleInvoice.Value = value;
            return this;
        }
        public SaleInvoiceModifier Date(DateTime date)
        {
            if (date < DateTime.Now.AddYears(-30))
                throw new ArgumentOutOfRangeException(nameof(date));

            SaleInvoice.Date = date;
            return this;
        }       
        public SaleInvoiceModifier Number(int number)
        {
            Check.MoreThanZero(number, nameof(number));
            SaleInvoice.Number = number;
            return this;
        }      
        public SaleInvoiceModifier CostCenter(int costCenterId)
        {
            Check.MoreThanZero(costCenterId, nameof(costCenterId));

            if (SaleInvoice.CostCenterId == costCenterId)
                return this;

            SaleInvoice.CostCenter = null;
            SaleInvoice.CostCenterId = costCenterId;
            return this;
        }
        public SaleInvoiceModifier CostCenter(CostCenter costCenter)
        {
            Check.NotNull(costCenter, nameof(costCenter));
            SaleInvoice.CostCenter = costCenter;
            SaleInvoice.CostCenterId = costCenter.CostCenterId;
            return this;
        }
        public SaleInvoiceModifier CreditAccount(int accountId, decimal value, int fundBook, string _fundBookString)
        {
            Check.MoreThanZero(accountId, nameof(accountId));
            Check.MoreThanZero(value, nameof(value));
            Check.NotEmpty(_fundBookString, nameof(_fundBookString));

            if (SaleInvoice.CreditAccountId == accountId)
                return this;

            SaleInvoice.CreditAccount = null;
            SaleInvoice.CreditAccountId = accountId;
            return this;
        }
        public SaleInvoiceModifier CreditAccount(AccountingManual account, decimal value, int fundBook)
        {
            Check.NotNull(account, nameof(account));
            Check.MoreThanZero(value, nameof(value));
            SaleInvoice.Value = value;

            if (account.AccountingManualId == SaleInvoice.CreditAccountId)
                return this;

            SaleInvoice.CreditAccount = account;
            SaleInvoice.CreditAccountId = account.AccountingManualId;
            return this;
        }
        public SaleInvoiceModifier DebtAccount(int accountId)
        {
            Check.MoreThanZero(accountId, nameof(accountId));

            if (SaleInvoice.DebtAccountId == accountId)
                return this;

            SaleInvoice.DebtAccount = null;
            SaleInvoice.DebtAccountId = accountId;
            return this;
        }
        public SaleInvoiceModifier DebtAccount(AccountingManual account)
        {
            Check.NotNull(account, nameof(account));
            SaleInvoice.DebtAccount = account;
            SaleInvoice.DebtAccountId = account.AccountingManualId;
            return this;
        }
    }
}