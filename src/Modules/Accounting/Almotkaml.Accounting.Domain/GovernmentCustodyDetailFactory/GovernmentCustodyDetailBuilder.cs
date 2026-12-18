using System;

namespace Almotkaml.Accounting.Domain.GovernmentCustodyDetailFactory
{
    public class GovernmentCustodyDetailBuilder : IGovernmentCustodyHolder, IDebtAccountHolder, IAuthorizationHolder, IValueHolder
        , INoteHolder, IBuild
    {
        internal GovernmentCustodyDetailBuilder() { }
        private GovernmentCustodyDetail GovernmentCustodyDetail { get; } = new GovernmentCustodyDetail();

        public IDebtAccountHolder RelatedToGovernmentCustodyId(long governmentCustodyId)
        {
            Check.MoreThanZero(governmentCustodyId, nameof(governmentCustodyId));
            GovernmentCustodyDetail.GovernmentCustodyId = governmentCustodyId;
            return this;
        }

        public IDebtAccountHolder RelatedToGovernmentCustody(GovernmentCustody governmentCustody)
        {
            Check.NotNull(governmentCustody, nameof(governmentCustody));
            GovernmentCustodyDetail.GovernmentCustody = governmentCustody;
            GovernmentCustodyDetail.GovernmentCustodyId = governmentCustody.GovernmentCustodyId;
            return this;
        }

        public IAuthorizationHolder WithDebtAccountId(int accountingManualId)
        {
            Check.MoreThanZero(accountingManualId, nameof(accountingManualId));
            GovernmentCustodyDetail.DebtAccountId = accountingManualId;
            return this;
        }

        public IAuthorizationHolder WithDebtAccount(AccountingManual accountingManual)
        {
            Check.NotNull(accountingManual, nameof(accountingManual));
            GovernmentCustodyDetail.DebtAccount = accountingManual;
            GovernmentCustodyDetail.DebtAccountId = accountingManual.AccountingManualId;
            return this;
        }

        public IValueHolder WithAuthorizationId(int? authorizationId)
        {
            if (authorizationId.GetValueOrDefault() == 0)
                return this;

            GovernmentCustodyDetail.AuthorizationId = authorizationId;
            return this;
        }

        public IValueHolder WithAuthorization(Authorization authorization)
        {
            GovernmentCustodyDetail.Authorization = authorization;
            GovernmentCustodyDetail.AuthorizationId = authorization?.AuthorizationId;
            return this;
        }

        public INoteHolder WithValue(decimal value)
        {
            if (value == 0)
                throw new ArgumentOutOfRangeException(nameof(value), "value cannot be zero");

            GovernmentCustodyDetail.Value = value;
            return this;
        }

        public IBuild WithNote(string note)
        {
            GovernmentCustodyDetail.Note = note;
            return this;
        }

        public GovernmentCustodyDetail Build() => GovernmentCustodyDetail;
    }
}