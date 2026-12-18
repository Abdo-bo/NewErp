using System.Collections.Generic;
using Almotkaml.Accounting.Models;
using Almotkaml.Business;

namespace Almotkaml.Accounting.Abstraction
{
    public interface IAccountBusiness : IDefaultAccount<LoginModel, ProfileModel, NotificationEditModel>
    {
        IList<NotificationShowItem> ShowRecent();
    }
}