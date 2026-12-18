using Almotkaml.Accounting.Domain;
using Almotkaml.Repository;
using System.Collections.Generic;

namespace Almotkaml.Accounting.Repository
{
    public interface INotificationRepository : IRepository<Notification>
    {
        IEnumerable<NotificationGroup> GetRecent(int userId, int count = 5);
        IEnumerable<NotificationGroup> GetRecent(User user, int count = 5);
    }
}