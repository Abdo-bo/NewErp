using Almotkaml.Accounting.Models;

namespace Almotkaml.Accounting.Abstraction
{
    public interface IAuthorizationBusiness
    {
        AuthorizationModel View();
        bool AddColumn(AuthorizationModel model);
        bool RemoveColumn(AuthorizationModel model);
        bool Save(AuthorizationModel model);
        bool ChangeBaseAccount(AuthorizationModel model);
    }
}