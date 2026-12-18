using System;

namespace Almotkaml.Accounting.Domain.AuthorizationTransferDetailFactory
{
    public class AuthorizationTransferDetailBuilder :IAuthorizationTransferHolder, IBaseAuthorizationHolder, IAuthorizationDetailFromHolder
        , IAuthorizationDetailToHolder, IValueHolder, IBuild
    {
        internal AuthorizationTransferDetailBuilder() { }
        private AuthorizationTransferDetail AuthorizationTransferDetail { get; } = new AuthorizationTransferDetail();

        public IBaseAuthorizationHolder AuthorizationTransfer(AuthorizationTransfer authorizationTransfer)
        {
            Check.NotNull(authorizationTransfer, nameof(authorizationTransfer));
            AuthorizationTransferDetail.AuthorizationTransfer = authorizationTransfer;
            AuthorizationTransferDetail.AuthorizationTransferId = authorizationTransfer.AuthorizationTransferId;
            return this;
        }

        public IAuthorizationDetailFromHolder RelatedTo(BaseAuthorization baseAuthorization)
        {
            Check.NotNull(baseAuthorization, nameof(baseAuthorization));
            AuthorizationTransferDetail.BaseAuthorization = baseAuthorization;
            AuthorizationTransferDetail.BaseAuthorizationId = baseAuthorization.BaseAuthorizationId;
            return this;
        }

      
        public IAuthorizationDetailToHolder FromAuthorizationDetail(AuthorizationDetail authorizationDetail)
        {
            Check.NotNull(authorizationDetail, nameof(authorizationDetail));
            AuthorizationTransferDetail.AuthorizationDetailFrom = authorizationDetail;
            AuthorizationTransferDetail.AuthorizationDetailFromId = authorizationDetail.AuthorizationDetailId;
            return this;
        }

        public IAuthorizationDetailToHolder FromAuthorizationDetailId(int authorizationDetailId)
        {
            Check.MoreThanZero(authorizationDetailId, nameof(authorizationDetailId));
            AuthorizationTransferDetail.AuthorizationDetailFromId = authorizationDetailId;
            return this;
        }

        public IValueHolder ToAuthorizationDetail(AuthorizationDetail authorizationDetail)
        {
            Check.NotNull(authorizationDetail, nameof(authorizationDetail));

            if (AuthorizationTransferDetail.AuthorizationDetailFrom == authorizationDetail)
                throw new ArgumentException("both authorizations should not be the same");

            AuthorizationTransferDetail.AuthorizationDetailTo = authorizationDetail;
            AuthorizationTransferDetail.AuthorizationDetailToId = authorizationDetail.AuthorizationDetailId;
            return this;
        }

        public IValueHolder ToAuthorizationDetailId(int authorizationDetailId)
        {
            Check.MoreThanZero(authorizationDetailId, nameof(authorizationDetailId));

            if (AuthorizationTransferDetail.AuthorizationDetailFromId == authorizationDetailId)
                throw new ArgumentException("both authorizations should not be the same");

            AuthorizationTransferDetail.AuthorizationDetailToId = authorizationDetailId;
            return this;
        }

        public IBuild WithValue(decimal value)
        {
            Check.MoreThanZero(value, nameof(value));
            AuthorizationTransferDetail.Value = value;
            return this;
        }

        public AuthorizationTransferDetail Build() => AuthorizationTransferDetail;
    }
}