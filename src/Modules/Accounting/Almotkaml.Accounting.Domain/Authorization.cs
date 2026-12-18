using System;
using System.Collections.Generic;

namespace Almotkaml.Accounting.Domain
{
    public class Authorization
    {
        public Authorization(int baseAuthorizationId, string number, int monthFrom, int monthTo)
        {
            Check.NotEmpty(number, nameof(number));
            Check.MoreThanZero(baseAuthorizationId, nameof(baseAuthorizationId));

            if (monthFrom < 1 || monthFrom > 12)
                throw new ArgumentOutOfRangeException(nameof(monthFrom));

            if (monthTo < 1 || monthTo > 12 || monthTo < monthFrom)
                throw new ArgumentOutOfRangeException(nameof(monthFrom));

            BaseAuthorizationId = baseAuthorizationId;
            Number = number;
            MonthFrom = monthFrom;
            MonthTo = monthTo;
        }
        public Authorization(BaseAuthorization baseAuthorization, string number, int monthFrom, int monthTo)
        {
            Check.NotEmpty(number, nameof(number));
            Check.NotNull(baseAuthorization, nameof(baseAuthorization));

            if (monthFrom < 1 || monthFrom > 12)
                throw new ArgumentOutOfRangeException(nameof(monthFrom));

            if (monthTo < 1 || monthTo > 12 || monthTo < monthFrom)
                throw new ArgumentOutOfRangeException(nameof(monthFrom));

            BaseAuthorization = baseAuthorization;
            BaseAuthorizationId = baseAuthorization.BaseAuthorizationId;
            Number = number;
            MonthFrom = monthFrom;
            MonthTo = monthTo;
        }

        internal Authorization()
        {

        }

        public int AuthorizationId { get; private set; }
        public int BaseAuthorizationId { get; internal set; }
        public BaseAuthorization BaseAuthorization { get; internal set; }
        public string Number { get; internal set; }
        public int MonthFrom { get; internal set; }
        public int MonthTo { get; internal set; }

        public IEnumerable<int> GetMonths()
        {
            var month = MonthFrom;
            while (month <= MonthTo)
            {
                yield return month;
                month++;
            }
        }
        public ICollection<AuthorizationDetail> AuthorizationDetails { get; } = new HashSet<AuthorizationDetail>();

        public void Modify(string number, int monthFrom, int monthTo)
        {
            Check.NotEmpty(number, nameof(number));

            if (monthFrom < 1 || monthFrom > 12)
                throw new ArgumentOutOfRangeException(nameof(monthFrom));

            if (monthTo < 1 || monthTo > 12 || monthTo < monthFrom)
                throw new ArgumentOutOfRangeException(nameof(monthFrom));

            Number = number;
            MonthFrom = monthFrom;
            MonthTo = monthTo;
        }
    }
}