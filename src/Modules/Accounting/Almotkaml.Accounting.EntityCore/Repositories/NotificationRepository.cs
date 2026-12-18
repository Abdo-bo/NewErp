using Almotkaml.Accounting.Domain;
using Almotkaml.Accounting.Repository;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace Almotkaml.Accounting.EntityCore.Repositories
{
    public class NotificationRepository : Repository<Notification>, INotificationRepository
    {
        private AccountingDbContext Context { get; }

        internal NotificationRepository(AccountingDbContext context)
            : base(context)
        {
            Context = context;
        }

        public IEnumerable<NotificationGroup> GetRecent(int userId, int count = 5)
        {
            var newNotifications = Context.Notifications
                .Include(n => n.Activity)
                .Where(n => !n.IsRead && n.Receiver_UserId == userId)
                .OrderBy(n => n.Activity.DateTime)
                .ToList();

            var allowedCount = count - newNotifications.Count;

            if (allowedCount < 1)
                return ToGroups(newNotifications);

            var oldNotifications = Context.Notifications
                .Include(a => a.Activity)
                .Where(n => n.IsRead && n.Receiver_UserId == userId)
                .OrderBy(n => n.Activity.DateTime)
                .Take(allowedCount)
                .ToList();

            return ToGroups(newNotifications.Union(oldNotifications));
        }

        public IEnumerable<NotificationGroup> GetRecent(User user, int count = 5)
            => GetRecent(user.UserId, count);

        private static IEnumerable<NotificationGroup> ToGroups(IEnumerable<Notification> notifications)
            => notifications.GroupBy(n => new
            {
                n.Activity?.Type,
                n.Receiver_UserId,
                n.Receiver_User,
            })
                .Select(n => new NotificationGroup()
                {
                    Type = n.Key.Type,
                    Receiver_UserId = n.Key.Receiver_UserId,
                    Receiver_User = n.Key.Receiver_User,
                    Notifications = n.ToList()
                });
    }
}
