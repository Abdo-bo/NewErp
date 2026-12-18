using System;

namespace Almotkaml.Accounting.Domain.AuthorizationTransferFactory
{
    public interface IBaseAuthorizationHolder
    {
        IDateHolder RelatedTo(BaseAuthorization baseAuthorization);
    }

    public interface IDateHolder
    {
        IStatementHolder InDate(DateTime date);
    }

    public interface IStatementHolder
    {
        INumberHolder WithStatement(string statement);
    }

    public interface INumberHolder
    {
        IAuthorizationDetailFromHolder WithNumber(int number);
    }

    public interface IAuthorizationDetailFromHolder
    {
        IAuthorizationDetailToHolder FromAuthorizationDetail(AuthorizationDetail authorizationDetail);
        IAuthorizationDetailToHolder FromAuthorizationDetailId(int authorizationDetailId);
    }

    public interface IAuthorizationDetailToHolder
    {
        IValueHolder ToAuthorizationDetail(AuthorizationDetail authorizationDetail);
        IValueHolder ToAuthorizationDetailId(int authorizationDetailId);
    }

    public interface IValueHolder
    {
        IBuild WithValue(decimal value);
    }

    public interface IBuild
    {
        AuthorizationTransfer Build();
    }
}

