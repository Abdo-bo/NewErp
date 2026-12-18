using System;

namespace Almotkaml.Accounting.Domain.CustodyFactory
{
    public class CustodyModifier
    {
        internal CustodyModifier(Custody custody)
        {
            if (custody.IsClosed)
                throw new Exception("Custody is closed");

            Custody = custody;
        }
        private Custody Custody { get; }

        public CustodyModifier Date(DateTime date)
        {
            if (date < DateTime.Now.AddYears(-30))
                throw new ArgumentOutOfRangeException(nameof(date));
            Custody.Date = date;

            return this;
        }
        public CustodyModifier WithStatement(string statement)
        {
            Check.NotEmpty(statement, nameof(statement));

            Custody.Statement = statement;
            return this;
        }


        public CustodyModifier ToAccountingManual(int accountingManualId)
        {
            Check.MoreThanZero(accountingManualId, nameof(accountingManualId));
            Custody.ToAccountingManualId = accountingManualId;
            return this;
        }


        public CustodyModifier ToAccountingManual(AccountingManual accountingManualTo)
        {
            Check.NotNull(accountingManualTo, nameof(accountingManualTo));
            Custody.ToAccountingManual = accountingManualTo;
            Custody.ToAccountingManualId = accountingManualTo.AccountingManualId;
            return this;
        }

        public CustodyModifier RelatedToAccount(int? relatedToAccountId)
        {
            if (relatedToAccountId == 0)
                relatedToAccountId = null;

            if (Custody.RelatedToAccountId == relatedToAccountId)
                return this;

            Custody.RelatedToAccount = null;
            Custody.RelatedToAccountId = relatedToAccountId;
            return this;
        }

        public CustodyModifier RelatedToAccount(AccountingManual relatedToAccount)
        {
            if (Custody.RelatedToAccount == relatedToAccount)
                return this;

            Custody.RelatedToAccount = relatedToAccount;
            Custody.RelatedToAccountId = relatedToAccount?.AccountingManualId;
            return this;
        }

        public Custody Confirm() => Custody;
    }
}