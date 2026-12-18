using System;

namespace Almotkaml.Accounting.Domain.ReceiptCashFactory
{
    public class ReceiptCashModifier
    {
        internal ReceiptCashModifier(ReceiptCash receiptCash)
        {
            ReceiptCash = receiptCash;
        }
        private ReceiptCash ReceiptCash { get; }

        public ReceiptCashModifier Date(DateTime date)
        {
            if (date < DateTime.Now.AddYears(-30))
                throw new ArgumentOutOfRangeException(nameof(date));
            ReceiptCash.Date = date;

            return this;
        }
        public ReceiptCashModifier WithStatement(string statement)
        {
            Check.NotEmpty(statement, nameof(statement));

            ReceiptCash.Statement = statement;
            return this;
        }

        public ReceiptCashModifier FromAccountingManual(int accountingManualId)
        {
            Check.MoreThanZero(accountingManualId, nameof(accountingManualId));
            ReceiptCash.FromAccountingManualId = accountingManualId;

            return this;
        }

        public ReceiptCashModifier FromAccountingManual(AccountingManual accountingManualFrom)
        {
            Check.NotNull(accountingManualFrom, nameof(accountingManualFrom));

            ReceiptCash.FromAccountingManual = accountingManualFrom;
            ReceiptCash.FromAccountingManualId = accountingManualFrom.AccountingManualId;
            return this;
        }

        public ReceiptCashModifier Receiver(string receiver)
        {
            Check.NotEmpty(receiver, nameof(receiver));
            ReceiptCash.Receiver = receiver;

            return this;
        }

        public ReceiptCash Confirm()
        {
            return ReceiptCash;
        }
    }
}