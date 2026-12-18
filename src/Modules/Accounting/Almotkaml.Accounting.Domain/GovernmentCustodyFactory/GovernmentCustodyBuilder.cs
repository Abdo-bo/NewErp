using System;

namespace Almotkaml.Accounting.Domain.GovernmentCustodyFactory
{
    public class GovernmentCustodyBuilder : ICustodyTypeHolder, ICreditAccountHolder, IPaymentTypeHolder, IBondNumberHolder
        , IReceiverHolder, IStatementHolder, INumberHolder, IDateHolder, IRecordNumberHolder, IFundBookHolder, ICostCenterHolder
        , ICustodyAccountHolder, IBuild/*, IFakeAccountHolder*/
    {
        internal GovernmentCustodyBuilder() { }
        private GovernmentCustody GovernmentCustody { get; } = new GovernmentCustody();

        public IReceiverHolder Close()
        {
            GovernmentCustody.Type = CustodyType.Close;
            return this;
        }

        public ICreditAccountHolder Recover()
        {
            GovernmentCustody.Type = CustodyType.Recover;
            return this;
        }

        public IPaymentTypeHolder WithCreditAccount(int accountingManualId)
        {
            Check.MoreThanZero(accountingManualId, nameof(accountingManualId));
            GovernmentCustody.CreditAccountId = accountingManualId;
            return this;
        }

        public IPaymentTypeHolder WithCreditAccount(AccountingManual accountingManual)
        {
            Check.NotNull(accountingManual, nameof(accountingManual));
            GovernmentCustody.CreditAccount = accountingManual;
            GovernmentCustody.CreditAccountId = accountingManual.AccountingManualId;
            return this;
        }

        public IBondNumberHolder BillBond()
        {
            GovernmentCustody.PaymentMethod = PaymentMethod.Bond;
            return this;
        }

        public IReceiverHolder BillCash()
        {
            GovernmentCustody.PaymentMethod = PaymentMethod.Cash;
            return this;
        }

        public IFundBookHolder WithBondNumber(long bondNumber)
        {
            Check.MoreThanZero(bondNumber, nameof(bondNumber));
            GovernmentCustody.BondNumber = bondNumber;
            return this;
        }
        public IReceiverHolder InFundBook(int fundBook)
        {
            Check.MoreThanZero(fundBook, nameof(fundBook));
            GovernmentCustody.FundBook = fundBook;
            return this;
        }

        public IStatementHolder WithReceiver(string receiver)
        {
            Check.NotEmpty(receiver, nameof(receiver));
            GovernmentCustody.Receiver = receiver;
            return this;
        }

        public INumberHolder WithStatement(string statement)
        {
            Check.NotEmpty(statement, nameof(statement));
            GovernmentCustody.Statement = statement;
            return this;
        }

        public IDateHolder WithNumber(long number)
        {
            Check.MoreThanZero(number, nameof(number));
            GovernmentCustody.Number = number;
            return this;
        }

        public IRecordNumberHolder WithDate(DateTime date)
        {
            Check.IsValidDate(date, nameof(date));
            GovernmentCustody.Date = date;
            return this;
        }

        public ICostCenterHolder WithRecordNumber(int recordNumber)
        {
            Check.MoreThanZero(recordNumber, nameof(recordNumber));
            GovernmentCustody.RecordNumber = recordNumber;
            return this;
        }

        public ICustodyAccountHolder WithCostCenterId(int costCenterId)
        {
            Check.MoreThanZero(costCenterId, nameof(costCenterId));
            GovernmentCustody.CostCenterId = costCenterId;
            return this;
        }

        public ICustodyAccountHolder WithCostCenter(CostCenter costCenter)
        {
            Check.NotNull(costCenter, nameof(costCenter));
            GovernmentCustody.CostCenter = costCenter;
            GovernmentCustody.CostCenterId = costCenter.CostCenterId;
            return this;
        }
        //stop by ali and need to reviwe whith ali ismael 26-07-2019
        public IBuild /*IFakeAccountHolder*/ WithCustodyAccountId(int accountId)
        {
            Check.MoreThanZero(accountId, nameof(accountId));
            GovernmentCustody.CustodyAccountId = accountId;
            return this;
        }
        //stop by ali and need to reviwe whith ali ismael 26-07-2019
        public IBuild /*IFakeAccountHolder*/ WithCustodyAccount(AccountingManual account)
        {
            Check.NotNull(account, nameof(account));
            GovernmentCustody.CustodyAccount = account;
            GovernmentCustody.CustodyAccountId = account.AccountingManualId;
            return this;
        }

        //public IBuild WithFakeAccountId(int? accountId)
        //{
        //    if (accountId.GetValueOrDefault() == 0)
        //        accountId = null;

        //    GovernmentCustody.FakeAccountId = accountId;
        //    return this;
        //}

        //public IBuild WithFakeAccount(AccountingManual account)
        //{
        //    GovernmentCustody.FakeAccount = account;
        //    GovernmentCustody.FakeAccountId = account?.AccountingManualId;
        //    return this;
        //}

        public GovernmentCustody Biuld() => GovernmentCustody;
    }
}