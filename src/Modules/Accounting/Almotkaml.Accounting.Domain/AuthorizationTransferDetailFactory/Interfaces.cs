using System;

namespace Almotkaml.Accounting.Domain.AuthorizationTransferDetailFactory
{
    public interface IAuthorizationTransferHolder
    {
        IBaseAuthorizationHolder AuthorizationTransfer(AuthorizationTransfer authorizationTransfer);
    }
    public interface IBaseAuthorizationHolder
    {
        IAuthorizationDetailFromHolder RelatedTo(BaseAuthorization baseAuthorization);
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
        AuthorizationTransferDetail Build();
    }
}

