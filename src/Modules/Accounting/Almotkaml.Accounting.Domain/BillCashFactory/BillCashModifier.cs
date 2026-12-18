using System;

namespace Almotkaml.Accounting.Domain.BillCashFactory
{
    public class BillCashModifier
    {
        internal BillCashModifier(BillCash billCash)
        {
            BillCash = billCash;
        }
        private BillCash BillCash { get; }

        public BillCashModifier Date(DateTime date)
        {
            if (date < DateTime.Now.AddYears(-30))
                throw new ArgumentOutOfRangeException(nameof(date));
            BillCash.Date = date;

            return this;
        }
        public BillCashModifier WithStatement(string statement)
        {
            Check.NotEmpty(statement, nameof(statement));

            BillCash.Statement = statement;
            return this;
        }


        public BillCashModifier ToAccountingManual(int accountingManualId)
        {
            Check.MoreThanZero(accountingManualId, nameof(accountingManualId));
            BillCash.ToAccountingManualId = accountingManualId;

            return this;
        }

        public BillCashModifier ToAccountingManual(AccountingManual accountingManualTo)
        {
            Check.NotNull(accountingManualTo, nameof(accountingManualTo));

            BillCash.ToAccountingManual = accountingManualTo;
            BillCash.ToAccountingManualId = accountingManualTo.AccountingManualId;
            return this;
        }


        public BillCashModifier Receiver(string receiver)
        {
            Check.NotEmpty(receiver, nameof(receiver));
            BillCash.Receiver = receiver;

            return this;
        }

        public BillCash Confirm()
        {
            return BillCash;
        }
    }
}