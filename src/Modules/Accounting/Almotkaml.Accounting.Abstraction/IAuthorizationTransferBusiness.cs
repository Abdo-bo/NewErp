using Almotkaml.Accounting.Models;
using System.Collections.Generic;

namespace Almotkaml.Accounting.Abstraction
{
    public interface IAuthorizationTransferBusiness
    {
        AuthorizationTransferIndexModel Index();
        AuthorizationTransferIndexModel Index(int baseAuthorizationId);
        AuthorizationTransferFormModel Prepare();  
        AuthorizationTransferFormModel Find(int id);
        void Refresh(AuthorizationTransferFormModel model);//kk
        bool Report(AuthorizationTransferIndexModel model, int baseAuthorizationId);
        AuthorizationTransferDetailForm ReportById(int authorizationTransferId);
        bool Save(AuthorizationTransferFormModel model);
        bool Delete(int id);
        bool SelectDetail(AuthorizationTransferFormModel model);
        bool DeleteDetail(AuthorizationTransferFormModel model);
    }
}