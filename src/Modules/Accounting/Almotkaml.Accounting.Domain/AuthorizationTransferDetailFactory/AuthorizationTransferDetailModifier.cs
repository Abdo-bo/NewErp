using System;

namespace Almotkaml.Accounting.Domain.AuthorizationTransferDetailFactory
{
    public class AuthorizationTransferDetailModifier
    {
        internal AuthorizationTransferDetailModifier(AuthorizationTransferDetail authorizationTransferDetail)
        {
            AuthorizationTransferDetail = authorizationTransferDetail;
        }
        private AuthorizationTransferDetail AuthorizationTransferDetail { get; }
        
        public AuthorizationTransferDetailModifier AuthorizationDetailFrom(AuthorizationDetail authorizationDetail)
        {
            Check.NotNull(authorizationDetail, nameof(authorizationDetail));
            AuthorizationTransferDetail.AuthorizationDetailFrom = authorizationDetail;
            AuthorizationTransferDetail.AuthorizationDetailFromId = authorizationDetail.AuthorizationDetailId;
            return this;
        }

        public AuthorizationTransferDetailModifier AuthorizationDetailFrom(int authorizationDetailId)
        {
            Check.MoreThanZero(authorizationDetailId, nameof(authorizationDetailId));

            if (AuthorizationTransferDetail.AuthorizationDetailFromId == authorizationDetailId)
                return this;

            AuthorizationTransferDetail.AuthorizationDetailFrom = null;
            AuthorizationTransferDetail.AuthorizationDetailFromId = authorizationDetailId;
            return this;
        }

        public AuthorizationTransferDetailModifier AuthorizationDetailTo(AuthorizationDetail authorizationDetail)
        {
            Check.NotNull(authorizationDetail, nameof(authorizationDetail));
            AuthorizationTransferDetail.AuthorizationDetailTo = authorizationDetail;
            AuthorizationTransferDetail.AuthorizationDetailToId = authorizationDetail.AuthorizationDetailId;
            return this;
        }

        public AuthorizationTransferDetailModifier AuthorizationDetailTo(int authorizationDetailId)
        {
            Check.MoreThanZero(authorizationDetailId, nameof(authorizationDetailId));

            if (AuthorizationTransferDetail.AuthorizationDetailToId == authorizationDetailId)
                return this;

            AuthorizationTransferDetail.AuthorizationDetailTo = null;
            AuthorizationTransferDetail.AuthorizationDetailToId = authorizationDetailId;
            return this;
        }

        public AuthorizationTransferDetailModifier Value(decimal value)
        {
            Check.MoreThanZero(value, nameof(value));
            AuthorizationTransferDetail.Value = value;
            return this;
        }

        public AuthorizationTransferDetail Confirm()
        {
            if (AuthorizationTransferDetail.AuthorizationDetailFromId == AuthorizationTransferDetail.AuthorizationDetailToId)
                throw new Exception("both authorizations should not be the same");

            return AuthorizationTransferDetail;
        }
    }
}