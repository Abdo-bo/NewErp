using System;

namespace Almotkaml.Accounting.Domain.ReceiptBondFactory
{
    public class ReceiptBondBuilder : IStatementHolder, INumberHolder, IBondNumberHolder, IDateHolder, IAccountingManualFromHolder,
       IReceiverHolder, IBuild
    {
        internal ReceiptBondBuilder() { }

        private ReceiptBond ReceiptBond { get; } = new ReceiptBond();

        public IReceiverHolder WithBondNumber(string bondNumber)
        {
            Check.NotEmpty(bondNumber, nameof(bondNumber));
            ReceiptBond.BondNumber = bondNumber;

            return this;
        }
        public IStatementHolder WithReceiver(string receiver)
        {
            Check.NotEmpty(receiver, nameof(receiver));
            ReceiptBond.Receiver = receiver;

            return this;
        }
        public INumberHolder WithStatement(string statement)
        {
            Check.NotEmpty(statement, nameof(statement));

            ReceiptBond.Statement = statement;
            return this;
        }


        public IDateHolder WithNumber(long number)
        {
            Check.MoreThanZero(number, nameof(number));
            ReceiptBond.Number = number;

            return this;
        }

        public IAccountingManualFromHolder WithDate(DateTime date)
        {
            if (date < DateTime.Now.AddYears(-30))
                throw new ArgumentOutOfRangeException(nameof(date));

            ReceiptBond.Date = date;

            return this;
        }

        public IBuild GoesFromAccountingManualId(int accountingManualId)
        {
            Check.MoreThanZero(accountingManualId, nameof(accountingManualId));
            ReceiptBond.FromAccountingManualId = accountingManualId;

            return this;
        }

        public IBuild GoesFromAccountingManual(AccountingManual accountingManualFrom)
        {
            Check.NotNull(accountingManualFrom, nameof(accountingManualFrom));

            ReceiptBond.FromAccountingManual = accountingManualFrom;
            ReceiptBond.FromAccountingManualId = accountingManualFrom.AccountingManualId;
            return this;
        }
        public ReceiptBond Biuld()
        {
            return ReceiptBond;
        }
    }
}