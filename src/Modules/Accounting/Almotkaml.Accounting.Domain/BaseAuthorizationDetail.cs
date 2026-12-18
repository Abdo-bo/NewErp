using System.Collections.Generic;

namespace Almotkaml.Accounting.Domain
{
    public class BaseAuthorizationDetail
    {
        public BaseAuthorizationDetail(int authorizationId, int accountId, decimal value)
        {
            Check.MoreThanZero(authorizationId, nameof(authorizationId));
            Check.MoreThanZero(accountId, nameof(accountId));
            Check.ZeroOrMore(value, nameof(value));

            BaseAuthorizationId = authorizationId;
            AccountId = accountId;
            Value = value;
        }

        public BaseAuthorizationDetail(BaseAuthorization authorization, AccountingManual account, decimal value)
        {
            Check.NotNull(authorization, nameof(authorization));
            Check.NotNull(account, nameof(account));
            Check.ZeroOrMore(value, nameof(value));

            BaseAuthorization = authorization;
            BaseAuthorizationId = authorization.BaseAuthorizationId;
            Account = account;
            AccountId = account.AccountingManualId;
            Value = value;
        }

        private BaseAuthorizationDetail()
        {

        }

        public int BaseAuthorizationDetailId { get; private set; }
        public int BaseAuthorizationId { get; private set; }
        public BaseAuthorization BaseAuthorization { get; private set; }
        public decimal Value { get; private set; }
        public int AccountId { get; private set; }
        public AccountingManual Account { get; private set; }

        public ICollection<AuthorizationDetail> AuthorizationDetails { get; } = new HashSet<AuthorizationDetail>();
        public void Modify(decimal value)
        {
            Check.ZeroOrMore(value, nameof(value));
            Value = value;
        }
    }
}