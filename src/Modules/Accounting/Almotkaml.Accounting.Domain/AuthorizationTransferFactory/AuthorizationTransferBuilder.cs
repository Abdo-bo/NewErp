using System;

namespace Almotkaml.Accounting.Domain.AuthorizationTransferFactory
{
    public class AuthorizationTransferBuilder : IBaseAuthorizationHolder, IAuthorizationDetailFromHolder
        , IAuthorizationDetailToHolder, IValueHolder, IBuild, IDateHolder, IStatementHolder, INumberHolder
    {
        internal AuthorizationTransferBuilder() { }
        private AuthorizationTransfer AuthorizationTransfer { get; } = new AuthorizationTransfer();

        public IDateHolder RelatedTo(BaseAuthorization baseAuthorization)
        {
            Check.NotNull(baseAuthorization, nameof(baseAuthorization));
            AuthorizationTransfer.BaseAuthorization = baseAuthorization;
            AuthorizationTransfer.BaseAuthorizationId = baseAuthorization.BaseAuthorizationId;
            return this;
        }

        public IStatementHolder InDate(DateTime date)
        {
            Check.IsValidDate(date, nameof(date));
            AuthorizationTransfer.Date = date;
            return this;
        }

        public INumberHolder WithStatement(string statement)
        {
            Check.NotEmpty(statement, nameof(statement));
            AuthorizationTransfer.Statement = statement;
            return this;
        }

        public IAuthorizationDetailFromHolder WithNumber(int number)
        {
            Check.MoreThanZero(number, nameof(number));
            AuthorizationTransfer.Number = number;
            return this;
        }

        public IAuthorizationDetailToHolder FromAuthorizationDetail(AuthorizationDetail authorizationDetail)
        {
            //Check.NotNull(authorizationDetail, nameof(authorizationDetail));
            AuthorizationTransfer.AuthorizationDetailFrom = authorizationDetail;
            AuthorizationTransfer.AuthorizationDetailFromId = authorizationDetail?.AuthorizationDetailId;
            return this;
        }

        public IAuthorizationDetailToHolder FromAuthorizationDetailId(int authorizationDetailId)
        {
           // Check.MoreThanZero(authorizationDetailId, nameof(authorizationDetailId));
            AuthorizationTransfer.AuthorizationDetailFromId = authorizationDetailId;
            return this;
        }

        public IValueHolder ToAuthorizationDetail(AuthorizationDetail authorizationDetail)
        {
            //Check.NotNull(authorizationDetail, nameof(authorizationDetail));

            //if (AuthorizationTransfer.AuthorizationDetailFrom == authorizationDetail)
                //throw new ArgumentException("both authorizations should not be the same");

            AuthorizationTransfer.AuthorizationDetailTo = authorizationDetail;
            AuthorizationTransfer.AuthorizationDetailToId = authorizationDetail?.AuthorizationDetailId;
            return this;
        }

        public IValueHolder ToAuthorizationDetailId(int authorizationDetailId)
        {
            //Check.MoreThanZero(authorizationDetailId, nameof(authorizationDetailId));

            if (AuthorizationTransfer.AuthorizationDetailFromId == authorizationDetailId)
                throw new ArgumentException("both authorizations should not be the same");

            AuthorizationTransfer.AuthorizationDetailToId = authorizationDetailId;
            return this;
        }

        public IBuild WithValue(decimal value)
        {
            //Check.MoreThanZero(value, nameof(value));
            AuthorizationTransfer.Value = value;
            return this;
        }

        public AuthorizationTransfer Build() => AuthorizationTransfer;
    }
}