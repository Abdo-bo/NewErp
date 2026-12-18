using System;

namespace Almotkaml.Accounting.Domain.BillBondFactory
{
    public class BillBondModifier
    {
        internal BillBondModifier(BillBond billBond)
        {
            if (billBond.IsClosed)
                throw new Exception("billBond is closed");

            BillBond = billBond;
        }
        private BillBond BillBond { get; }

        public BillBondModifier Date(DateTime date)
        {
            if (date < DateTime.Now.AddYears(-30))
                throw new ArgumentOutOfRangeException(nameof(date));
            BillBond.Date = date;

            return this;
        }
        public BillBondModifier WithStatement(string statement)
        {
            Check.NotEmpty(statement, nameof(statement));

            BillBond.Statement = statement;
            return this;
        }


        public BillBondModifier ToAccountingManual(int accountingManualId, long bondNumber)
        {
            Check.MoreThanZero(accountingManualId, nameof(accountingManualId));
            Check.MoreThanZero(bondNumber, nameof(bondNumber));

            if (accountingManualId != BillBond.ToAccountingManualId)
                BillBond.BondNumber = bondNumber;

            BillBond.ToAccountingManualId = accountingManualId;
            return this;
        }


        public BillBondModifier ToAccountingManual(AccountingManual accountingManualTo, long bondNumber)
        {
            Check.NotNull(accountingManualTo, nameof(accountingManualTo));
            Check.MoreThanZero(bondNumber, nameof(bondNumber));

            if (accountingManualTo.AccountingManualId != BillBond.ToAccountingManualId)
                BillBond.BondNumber = bondNumber;

            BillBond.ToAccountingManual = accountingManualTo;
            BillBond.ToAccountingManualId = accountingManualTo.AccountingManualId;
            return this;
        }

        public BillBondModifier BondNumber(long bondNumber)
        {
            Check.MoreThanZero(bondNumber, nameof(bondNumber));
            BillBond.BondNumber = bondNumber;
            return this;
        }

        public BillBondModifier Receiver(string receiver)
        {
            Check.NotEmpty(receiver, nameof(receiver));
            BillBond.Receiver = receiver;

            return this;
        }

        // add by ali alherbade 3-7-2019
        public BillBondModifier AdminApproval(bool AdminApproval)
        {
            //Check.MoreThanZero(bondNumber, nameof(bondNumber));
            BillBond.AdminApproval = AdminApproval;
            return this;
        }

        public BillBondModifier ReferencesApproval(bool ReferencesApproval)
        {
            //Check.MoreThanZero(bondNumber, nameof(bondNumber));
            BillBond.ReferencesApproval = ReferencesApproval;
            return this;
        }

        public BillBondModifier TreasuryApproval(bool TreasuryApproval)
        {
            //Check.MoreThanZero(bondNumber, nameof(bondNumber));
            BillBond.ReferencesApproval = TreasuryApproval;
            return this;
        }

        //

        public BillBond Confirm()
        {
            return BillBond;
        }
    }
}