using System;

namespace Almotkaml.Accounting.Domain.AuthorizationTransferFactory
{
    public class AuthorizationTransferModifier
    {
        internal AuthorizationTransferModifier(AuthorizationTransfer authorizationTransfer)
        {
            AuthorizationTransfer = authorizationTransfer;
        }
        private AuthorizationTransfer AuthorizationTransfer { get; }

        public AuthorizationTransferModifier Date(DateTime date)
        {
            Check.IsValidDate(date, nameof(date));
            AuthorizationTransfer.Date = date;
            return this;
        }

        public AuthorizationTransferModifier Statement(string statement)
        {
            Check.NotEmpty(statement, nameof(statement));
            AuthorizationTransfer.Statement = statement;
            return this;
        }

        public AuthorizationTransferModifier AuthorizationDetailFrom(AuthorizationDetail authorizationDetail)
        {
            Check.NotNull(authorizationDetail, nameof(authorizationDetail));
            AuthorizationTransfer.AuthorizationDetailFrom = authorizationDetail;
            AuthorizationTransfer.AuthorizationDetailFromId = authorizationDetail.AuthorizationDetailId;
            return this;
        }

        public AuthorizationTransferModifier AuthorizationDetailFrom(int authorizationDetailId)
        {
            Check.MoreThanZero(authorizationDetailId, nameof(authorizationDetailId));

            if (AuthorizationTransfer.AuthorizationDetailFromId == authorizationDetailId)
                return this;

            AuthorizationTransfer.AuthorizationDetailFrom = null;
            AuthorizationTransfer.AuthorizationDetailFromId = authorizationDetailId;
            return this;
        }

        public AuthorizationTransferModifier AuthorizationDetailTo(AuthorizationDetail authorizationDetail)
        {
            Check.NotNull(authorizationDetail, nameof(authorizationDetail));
            AuthorizationTransfer.AuthorizationDetailTo = authorizationDetail;
            AuthorizationTransfer.AuthorizationDetailToId = authorizationDetail.AuthorizationDetailId;
            return this;
        }

        public AuthorizationTransferModifier AuthorizationDetailTo(int authorizationDetailId)
        {
            Check.MoreThanZero(authorizationDetailId, nameof(authorizationDetailId));

            if (AuthorizationTransfer.AuthorizationDetailToId == authorizationDetailId)
                return this;

            AuthorizationTransfer.AuthorizationDetailTo = null;
            AuthorizationTransfer.AuthorizationDetailToId = authorizationDetailId;
            return this;
        }

        public AuthorizationTransferModifier Value(decimal value)
        {
            Check.MoreThanZero(value, nameof(value));
            AuthorizationTransfer.Value = value;
            return this;
        }

        public AuthorizationTransfer Confirm()
        {
            //if (AuthorizationTransfer.AuthorizationTransferDetails.AuthorizationDetailFromId == AuthorizationTransfer.AuthorizationDetailToId)
            //    throw new Exception("both authorizations should not be the same");

            return AuthorizationTransfer;
        }
    }
}