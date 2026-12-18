using System;

namespace Almotkaml.Accounting.Domain.ReceiptBondFactory
{
    public class ReceiptBondModifier
    {
        internal ReceiptBondModifier(ReceiptBond receiptBond)
        {
            ReceiptBond = receiptBond;
        }
        private ReceiptBond ReceiptBond { get; }

        public ReceiptBondModifier BondNumber(string bondNumber)
        {
            Check.NotEmpty(bondNumber, nameof(bondNumber));
            ReceiptBond.BondNumber = bondNumber;

            return this;
        }
        public ReceiptBondModifier WithStatement(string statement)
        {
            Check.NotEmpty(statement, nameof(statement));

            ReceiptBond.Statement = statement;
            return this;
        }


        public ReceiptBondModifier Date(DateTime date)
        {
            if (date < DateTime.Now.AddYears(-30))
                throw new ArgumentOutOfRangeException(nameof(date));
            ReceiptBond.Date = date;

            return this;
        }

        public ReceiptBondModifier FromAccountingManual(int accountingManualId)
        {
            Check.MoreThanZero(accountingManualId, nameof(accountingManualId));
            ReceiptBond.FromAccountingManualId = accountingManualId;

            return this;
        }

        public ReceiptBondModifier FromAccountingManual(AccountingManual accountingManualFrom)
        {
            Check.NotNull(accountingManualFrom, nameof(accountingManualFrom));

            ReceiptBond.FromAccountingManual = accountingManualFrom;
            ReceiptBond.FromAccountingManualId = accountingManualFrom.AccountingManualId;
            return this;
        }

        public ReceiptBondModifier Receiver(string receiver)
        {
            Check.NotEmpty(receiver, nameof(receiver));
            ReceiptBond.Receiver = receiver;

            return this;
        }

        public ReceiptBond Confirm()
        {
            return ReceiptBond;
        }
    }
}