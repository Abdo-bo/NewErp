using System;

namespace Almotkaml.Accounting.Domain.BillBondFactory
{
    public class BillBondBuilder : IStatementHolder, INumberHolder, IDateHolder, IBondNumberHolder, IAccountingManualToHolder,
                 IReceiverHolder, IBuild
    {
        internal BillBondBuilder() { }

        private BillBond BillBond { get; } = new BillBond();

        public IReceiverHolder WithBondNumber(long bondNumber)
        {
            Check.MoreThanZero(bondNumber, nameof(bondNumber));
            BillBond.BondNumber = bondNumber;

            return this;
        }
        public IStatementHolder WithReceiver(string receiver)
        {
            Check.NotEmpty(receiver, nameof(receiver));
            BillBond.Receiver = receiver;

            return this;
        }
        public INumberHolder WithStatement(string statement)
        {
            Check.NotEmpty(statement, nameof(statement));

            BillBond.Statement = statement;
            return this;
        }


        public IDateHolder WithNumber(long number)
        {
            Check.MoreThanZero(number, nameof(number));
            BillBond.Number = number;

            return this;
        }

        public IAccountingManualToHolder WithDate(DateTime date)
        {
            if (date < DateTime.Now.AddYears(-30))
                throw new ArgumentOutOfRangeException(nameof(date));

            BillBond.Date = date;

            return this;
        }

        public IBuild GoesToAccountingManualId(int accountingManualId)
        {
            Check.MoreThanZero(accountingManualId, nameof(accountingManualId));
            BillBond.ToAccountingManualId = accountingManualId;

            return this;
        }

        public IBuild GoesToAccountingManual(AccountingManual accountingManualTo)
        {
            Check.NotNull(accountingManualTo, nameof(accountingManualTo));

            BillBond.ToAccountingManual = accountingManualTo;
            BillBond.ToAccountingManualId = accountingManualTo.AccountingManualId;
            return this;
        }

        public BillBond Biuld()
        {
            return BillBond;
        }
    }
}