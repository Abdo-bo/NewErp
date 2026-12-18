using System;

namespace Almotkaml.Accounting.Domain.BillCashFactory
{
    public class BillCashBuilder : IStatementHolder, INumberHolder, IDateHolder, IAccountingManualToHolder,
                   IReceiverHolder, IBuild
    {
        internal BillCashBuilder() { }

        private BillCash BillCash { get; } = new BillCash();

        public IStatementHolder WithReceiver(string receiver)
        {
            Check.NotEmpty(receiver, nameof(receiver));
            BillCash.Receiver = receiver;

            return this;
        }
        public INumberHolder WithStatement(string statement)
        {
            Check.NotEmpty(statement, nameof(statement));

            BillCash.Statement = statement;
            return this;
        }


        public IDateHolder WithNumber(long number)
        {
            Check.MoreThanZero(number, nameof(number));
            BillCash.Number = number;

            return this;
        }

        public IAccountingManualToHolder WithDate(DateTime date)
        {
            if (date < DateTime.Now.AddYears(-30))
                throw new ArgumentOutOfRangeException(nameof(date));

            BillCash.Date = date;

            return this;
        }

        public IBuild GoesToAccountingManualId(int accountingManualId)
        {
            Check.MoreThanZero(accountingManualId, nameof(accountingManualId));
            BillCash.ToAccountingManualId = accountingManualId;

            return this;
        }

        public IBuild GoesToAccountingManual(AccountingManual accountingManualTo)
        {
            Check.NotNull(accountingManualTo, nameof(accountingManualTo));

            BillCash.ToAccountingManual = accountingManualTo;
            BillCash.ToAccountingManualId = accountingManualTo.AccountingManualId;
            return this;
        }

        public BillCash Biuld()
        {
            return BillCash;
        }
    }
}