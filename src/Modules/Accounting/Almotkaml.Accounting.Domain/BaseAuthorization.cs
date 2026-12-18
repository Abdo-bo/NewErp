using System;
using System.Collections.Generic;
using System.Linq;

namespace Almotkaml.Accounting.Domain
{
    public class BaseAuthorization
    {
        public static BaseAuthorization New(int baseAccountId, int year)
        {
            Check.MoreThanZero(baseAccountId, nameof(baseAccountId));

            if (year < 1900 || year > 3000)
                throw new ArgumentOutOfRangeException(nameof(year));

            return new BaseAuthorization()
            {
                Year = year,
                BaseAccountId = baseAccountId
            };
        }

        public static BaseAuthorization New(AccountingManual baseAccount, int year)
        {
            Check.NotNull(baseAccount, nameof(baseAccount));

            if (year < 1900 || year > 3000)
                throw new ArgumentOutOfRangeException(nameof(year));

            return new BaseAuthorization()
            {
                Year = year,
                BaseAccount = baseAccount,
                BaseAccountId = baseAccount.AccountingManualId,
            };
        }

        private BaseAuthorization() { }

        public int BaseAuthorizationId { get; private set; }
        public int BaseAccountId { get; private set; }
        public AccountingManual BaseAccount { get; private set; }
        public int Year { get; private set; }

        public bool IsInRange(Authorization authorization)
        {
            if (Authorizations.Any(a => a.AuthorizationId == authorization.AuthorizationId))
                return
                    authorization.GetMonths()
                        .All(
                            month =>
                                !Authorizations.Any(
                                    a =>
                                        a.GetMonths().Any(m => m == month) &&
                                        a.AuthorizationId != authorization.AuthorizationId));

            return authorization.GetMonths().All(month => !Authorizations.Any(a => a.GetMonths().Any(m => m == month)));
        }
        public ICollection<Authorization> Authorizations { get; } = new HashSet<Authorization>();
        public ICollection<BaseAuthorizationDetail> BaseAuthorizationDetails { get; } = new HashSet<BaseAuthorizationDetail>();
    }
}