using System;

namespace Almotkaml.Accounting.Domain.GovernmentCustodyDetailFactory
{
    public class GovernmentCustodyDetailModifier
    {
        internal GovernmentCustodyDetailModifier(GovernmentCustodyDetail governmentCustodyDetail)
        {
            GovernmentCustodyDetail = governmentCustodyDetail;
        }
        private GovernmentCustodyDetail GovernmentCustodyDetail { get; }

        public GovernmentCustodyDetailModifier DebtAccount(int accountingManualId)
        {
            if (GovernmentCustodyDetail.DebtAccountId == accountingManualId)
                return this;

            GovernmentCustodyDetail.DebtAccount = null;
            GovernmentCustodyDetail.DebtAccountId = accountingManualId;
            return this;
        }

        public GovernmentCustodyDetailModifier DebtAccount(AccountingManual accountingManual)
        {
            Check.NotNull(accountingManual, nameof(accountingManual));
            GovernmentCustodyDetail.DebtAccount = accountingManual;
            GovernmentCustodyDetail.DebtAccountId = accountingManual.AccountingManualId;
            return this;
        }

        public GovernmentCustodyDetailModifier Authorization(int? authorizationId)
        {
            if (authorizationId.GetValueOrDefault() == 0)
            {
                GovernmentCustodyDetail.AuthorizationId = null;
                GovernmentCustodyDetail.Authorization = null;
                return this;
            }

            if (authorizationId == GovernmentCustodyDetail.AuthorizationId)
                return this;

            GovernmentCustodyDetail.Authorization = null;
            GovernmentCustodyDetail.AuthorizationId = authorizationId;
            return this;
        }

        public GovernmentCustodyDetailModifier Authorization(Authorization authorization)
        {
            GovernmentCustodyDetail.Authorization = authorization;
            GovernmentCustodyDetail.AuthorizationId = authorization?.AuthorizationId;
            return this;
        }

        public GovernmentCustodyDetailModifier Value(decimal value)
        {
            if (value == 0)
                throw new ArgumentOutOfRangeException(nameof(value), "value cannot be zero");

            GovernmentCustodyDetail.Value = value;
            return this;
        }

        public GovernmentCustodyDetailModifier Note(string note)
        {
            GovernmentCustodyDetail.Note = note;
            return this;
        }

        public GovernmentCustodyDetail Confirm() => GovernmentCustodyDetail;
    }
}