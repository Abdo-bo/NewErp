namespace Almotkaml.Accounting.Domain
{
    public class AuthorizationDetail
    {
        public AuthorizationDetail(int authorizationId, int authorizationDetailId, decimal value)
        {
            Check.MoreThanZero(authorizationId, nameof(authorizationId));
            Check.MoreThanZero(authorizationDetailId, nameof(authorizationDetailId));
            Check.ZeroOrMore(value, nameof(value));

            AuthorizationId = authorizationId;
            BaseAuthorizationDetailId = authorizationDetailId;
            Value = value;
        }

        public AuthorizationDetail(Authorization authorization, BaseAuthorizationDetail baseAuthorizationDetail, decimal value)
        {
            Check.NotNull(authorization, nameof(authorization));
            Check.NotNull(baseAuthorizationDetail, nameof(baseAuthorizationDetail));
            Check.ZeroOrMore(value, nameof(value));

            Authorization = authorization;
            AuthorizationId = authorization.AuthorizationId;
            BaseAuthorizationDetail = baseAuthorizationDetail;
            BaseAuthorizationDetailId = baseAuthorizationDetail.BaseAuthorizationDetailId;
            Value = value;
        }

        private AuthorizationDetail()
        {

        }

        public int AuthorizationDetailId { get; private set; }
        public int AuthorizationId { get; private set; }
        public Authorization Authorization { get; private set; }
        public int BaseAuthorizationDetailId { get; private set; }
        public BaseAuthorizationDetail BaseAuthorizationDetail { get; private set; }
        public decimal Value { get; internal set; }

        public void Modify(decimal value)
        {
            Check.ZeroOrMore(value, nameof(value));
            Value = value;
        }
    }
}