using Almotkaml.Accounting.Domain;
using Almotkaml.Repository;
using System.Collections.Generic;

namespace Almotkaml.Accounting.Repository
{
    public interface IUserRepository : IRepository<User>, ICheckNameExisted, ILimitedInDemoRepository
    {
        User GetByNameAndPassword(string name, string password);
        IEnumerable<User> GetUsersWithGroups();
        IEnumerable<User> GetUsersWithGroups(int userGroupId);
        IEnumerable<User> GetAllUsersNotifications();
    }
}