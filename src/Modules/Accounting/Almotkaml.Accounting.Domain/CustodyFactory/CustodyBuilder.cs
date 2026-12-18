using System;

namespace Almotkaml.Accounting.Domain.CustodyFactory
{
    public class CustodyBuilder : IStatementHolder, INumberHolder, IDateHolder, IAccountingManualToHolder,
                 IBankHolder
    {
        internal CustodyBuilder() { }

        private Custody Custody { get; } = new Custody();

        public INumberHolder WithStatement(string statement)
        {
            Check.NotEmpty(statement, nameof(statement));

            Custody.Statement = statement;
            return this;
        }


        public IDateHolder WithNumber(long number)
        {
            Check.MoreThanZero(number, nameof(number));
            Custody.Number = number;

            return this;
        }

        public IAccountingManualToHolder WithDate(DateTime date)
        {
            if (date < DateTime.Now.AddYears(-30))
                throw new ArgumentOutOfRangeException(nameof(date));

            Custody.Date = date;

            return this;
        }

        public IBankHolder GoesToAccountingManualId(int accountingManualId)
        {
            Check.MoreThanZero(accountingManualId, nameof(accountingManualId));
            Custody.ToAccountingManualId = accountingManualId;

            return this;
        }

        public IBankHolder GoesToAccountingManual(AccountingManual accountingManualTo)
        {
            Check.NotNull(accountingManualTo, nameof(accountingManualTo));

            Custody.ToAccountingManual = accountingManualTo;
            Custody.ToAccountingManualId = accountingManualTo.AccountingManualId;
            return this;
        }

        public IBuild RelatedToAccount(int? relatedToAccountId)
        {
            if (relatedToAccountId == 0)
                relatedToAccountId = null;

            Custody.RelatedToAccountId = relatedToAccountId;
            return this;
        }

        public IBuild RelatedToAccount(AccountingManual relatedToAccount)
        {
            Custody.RelatedToAccount = relatedToAccount;
            Custody.RelatedToAccountId = relatedToAccount?.AccountingManualId;
            return this;
        }

        public Custody Biuld() => Custody;
    }
}