using System;

namespace Almotkaml.Accounting.Domain.GovernmentBillDetailFactory
{
    public class GovernmentBillDetailBuilder : IGovernmentBillHolder, IDebtAccountHolder, IStatementHolder, IValueHolder, IExtraDebtAccountHolder, IAuthorizationHolder, IBuild
    {
        internal GovernmentBillDetailBuilder() { }
        private GovernmentBillDetail GovernmentBillDetail { get; } = new GovernmentBillDetail();
        public IBuild WithDebtAccountId(int accountId)
        {
            Check.MoreThanZero(accountId, nameof(accountId));
            GovernmentBillDetail.DebtAccountId = accountId;
            return this;
        }
        public GovernmentBillDetail Biuld() => GovernmentBillDetail;
        public IBuild WithDebtAccount(AccountingManual account)
        {
            Check.NotNull(account, nameof(account));
            GovernmentBillDetail.DebtAccount = account;
            GovernmentBillDetail.DebtAccountId = account.AccountingManualId;
            return this;
        }

        public IDebtAccountHolder RelatedToGovernmentBillId(long governmentBillId)
        {
            return this;
        }

        public IDebtAccountHolder RelatedToGovernmentBill(GovernmentBill governmentBill)
        {
            return this;
        }

        IStatementHolder IDebtAccountHolder.WithDebtAccountId(int DebtAccountId)
        {
            Check.MoreThanZero(DebtAccountId, nameof(DebtAccountId));
            GovernmentBillDetail.DebtAccountId = DebtAccountId;
            return this;
        }

        IStatementHolder IDebtAccountHolder.WithDebtAccount(AccountingManual accountingManual)
        {
            Check.NotNull(accountingManual, nameof(accountingManual));
            GovernmentBillDetail.DebtAccount = accountingManual;
            GovernmentBillDetail.DebtAccountId = accountingManual.AccountingManualId;
            return this;
        }

        public IValueHolder WithStatement(decimal value)
        {
            GovernmentBillDetail.Value = value;
            return this;
        }

        public IExtraDebtAccountHolder WithValue(string statement)
        {
            GovernmentBillDetail.Statement = statement;
            return this;
        }

        public IAuthorizationHolder WithExtraDebtAccount(int accountId)
        {
            return this;
        }

        public IBuild WithAuthorization(int? Authorizationid)
        {
            GovernmentBillDetail.AuthorizationId = Authorizationid;
            return this;
        }
    }
}