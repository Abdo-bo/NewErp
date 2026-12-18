using System;

namespace Almotkaml.Accounting.Domain.ReceiptCashFactory
{
    public class ReceiptCashBuilder : IStatementHolder, INumberHolder, IDateHolder, IAccountingManualFromHolder,
         IReceiverHolder, IBuild
    {
        internal ReceiptCashBuilder() { }

        private ReceiptCash ReceiptCash { get; } = new ReceiptCash();
        public IStatementHolder WithReceiver(string receiver)
        {
            Check.NotEmpty(receiver, nameof(receiver));
            ReceiptCash.Receiver = receiver;

            return this;
        }

        public INumberHolder WithStatement(string statement)
        {
            Check.NotEmpty(statement, nameof(statement));

            ReceiptCash.Statement = statement;
            return this;
        }

        public IDateHolder WithNumber(long number)
        {
            Check.MoreThanZero(number, nameof(number));
            ReceiptCash.Number = number;

            return this;
        }

        public IAccountingManualFromHolder WithDate(DateTime date)
        {
            if (date < DateTime.Now.AddYears(-30))
                throw new ArgumentOutOfRangeException(nameof(date));

            ReceiptCash.Date = date;

            return this;
        }

        public IBuild GoesFromAccountingManualId(int accountingManualId)
        {
            Check.MoreThanZero(accountingManualId, nameof(accountingManualId));
            ReceiptCash.FromAccountingManualId = accountingManualId;

            return this;
        }

        public IBuild GoesFromAccountingManual(AccountingManual accountingManualFrom)
        {
            Check.NotNull(accountingManualFrom, nameof(accountingManualFrom));

            ReceiptCash.FromAccountingManual = accountingManualFrom;
            ReceiptCash.FromAccountingManualId = accountingManualFrom.AccountingManualId;
            return this;
        }

        public ReceiptCash Biuld()
        {
            return ReceiptCash;
        }
    }
}