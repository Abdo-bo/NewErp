using System;

namespace Almotkaml.Accounting.Domain.GovernmentCustodyFactory
{
    public class GovernmentCustodyModifier
    {
        internal GovernmentCustodyModifier(GovernmentCustody governmentCustody)
        {
            GovernmentCustody = governmentCustody;
        }
        private GovernmentCustody GovernmentCustody { get; }

        public GovernmentCustodyModifier Close()
        {
            GovernmentCustody.Type = CustodyType.Close;
            GovernmentCustody.BondNumber = null;
            GovernmentCustody.CreditAccountId = null;
            GovernmentCustody.CreditAccount = null;
            GovernmentCustody.FundBook = null;
            GovernmentCustody.PaymentMethod = null;
            return this;
        }

        public GovernmentCustodyModifier CashRecover(int accountingManualId, int fundBook)
        {
            Check.MoreThanZero(accountingManualId, nameof(accountingManualId));
            Check.MoreThanZero(fundBook, nameof(fundBook));

            GovernmentCustody.Type = CustodyType.Recover;
            GovernmentCustody.PaymentMethod = PaymentMethod.Cash;
            GovernmentCustody.BondNumber = null;

            if (accountingManualId == GovernmentCustody.CreditAccountId.GetValueOrDefault())
                return this;

            GovernmentCustody.CreditAccount = null;
            GovernmentCustody.CreditAccountId = accountingManualId;
            GovernmentCustody.FundBook = fundBook;
            return this;
        }
        public GovernmentCustodyModifier CashRecover(AccountingManual accountingManual, int fundBook)
        {
            Check.NotNull(accountingManual, nameof(accountingManual));
            Check.MoreThanZero(fundBook, nameof(fundBook));

            GovernmentCustody.Type = CustodyType.Recover;
            GovernmentCustody.PaymentMethod = PaymentMethod.Cash;
            GovernmentCustody.BondNumber = null;

            GovernmentCustody.CreditAccount = accountingManual;
            GovernmentCustody.CreditAccountId = accountingManual.AccountingManualId;
            GovernmentCustody.FundBook = fundBook;
            return this;
        }

        public GovernmentCustodyModifier BondRecover(int accountingManualId, long newbondnumber, int fundBook)
        {
            Check.MoreThanZero(accountingManualId, nameof(accountingManualId));
            Check.MoreThanZero(newbondnumber, nameof(newbondnumber));
            Check.MoreThanZero(fundBook, nameof(fundBook));

            GovernmentCustody.Type = CustodyType.Recover;
            GovernmentCustody.PaymentMethod = PaymentMethod.Bond;
            GovernmentCustody.BondNumber = newbondnumber;

            if (accountingManualId == GovernmentCustody.CreditAccountId.GetValueOrDefault())
                return this;

            GovernmentCustody.CreditAccount = null;
            GovernmentCustody.CreditAccountId = accountingManualId;
            GovernmentCustody.FundBook = fundBook;
            return this;
        }
        public GovernmentCustodyModifier BondRecover(AccountingManual accountingManual, long bondNumber, int fundBook)
        {
            Check.NotNull(accountingManual, nameof(accountingManual));
            Check.MoreThanZero(bondNumber, nameof(bondNumber));
            Check.MoreThanZero(fundBook, nameof(fundBook));

            GovernmentCustody.Type = CustodyType.Recover;
            GovernmentCustody.PaymentMethod = PaymentMethod.Bond;
            GovernmentCustody.BondNumber = bondNumber;

            GovernmentCustody.CreditAccount = accountingManual;
            GovernmentCustody.CreditAccountId = accountingManual.AccountingManualId;
            GovernmentCustody.FundBook = fundBook;
            return this;
        }

        public GovernmentCustodyModifier Receiver(string receiver)
        {
            Check.NotEmpty(receiver, nameof(receiver));
            GovernmentCustody.Receiver = receiver;
            return this;
        }

        public GovernmentCustodyModifier Statement(string statement)
        {
            Check.NotEmpty(statement, nameof(statement));
            GovernmentCustody.Statement = statement;
            return this;
        }

        public GovernmentCustodyModifier Date(DateTime date)
        {
            Check.IsValidDate(date, nameof(date));
            GovernmentCustody.Date = date;
            return this;
        }

        public GovernmentCustodyModifier CostCenter(int costCenterId)
        {
            Check.MoreThanZero(costCenterId, nameof(costCenterId));

            if (GovernmentCustody.CostCenterId == costCenterId)
                return this;

            GovernmentCustody.CostCenter = null;
            GovernmentCustody.CostCenterId = costCenterId;
            return this;
        }

        public GovernmentCustodyModifier CostCenter(CostCenter costCenter)
        {
            Check.NotNull(costCenter, nameof(costCenter));
            GovernmentCustody.CostCenter = costCenter;
            GovernmentCustody.CostCenterId = costCenter.CostCenterId;
            return this;
        }

        public GovernmentCustodyModifier CustodyAccount(int accountId)
        {
            Check.MoreThanZero(accountId, nameof(accountId));

            if (GovernmentCustody.CustodyAccountId == accountId)
                return this;

            GovernmentCustody.CustodyAccount = null;
            GovernmentCustody.CustodyAccountId = accountId;
            return this;
        }

        public GovernmentCustodyModifier CustodyAccount(AccountingManual account)
        {
            Check.NotNull(account, nameof(account));
            GovernmentCustody.CustodyAccount = account;
            GovernmentCustody.CustodyAccountId = account.AccountingManualId;
            return this;
        }
        //public GovernmentCustodyModifier FakeAccount(int? accountId)
        //{
        //    if (accountId.GetValueOrDefault() == 0)
        //        accountId = null;

        //    if (GovernmentCustody.FakeAccountId == accountId)
        //        return this;

        //    GovernmentCustody.FakeAccount = null;
        //    GovernmentCustody.FakeAccountId = accountId;
        //    return this;
        //}

        //public GovernmentCustodyModifier FakeAccount(AccountingManual account)
        //{
        //    GovernmentCustody.FakeAccount = account;
        //    GovernmentCustody.FakeAccountId = account?.AccountingManualId;
        //    return this;
        //}

        public GovernmentCustody Confirm() => GovernmentCustody;
    }
}