using System;
using System.Collections.Generic;
using System.Linq;

// ReSharper disable InconsistentNaming

namespace Almotkaml.Accounting.Domain
{
    public class NotificationGroup
    {
        public string Type { get; set; }
        public int Receiver_UserId { get; set; }
        public User Receiver_User { get; set; }
        public DateTime? DateTime => Notifications.Max(n => n.Activity?.DateTime);
        public bool IsRead => !Notifications.Any() || Notifications.All(n => n.IsRead);
        public IList<Notification> Notifications { get; set; } = new List<Notification>();

        public void Read()
        {
            foreach (var notification in Notifications)
                notification.Read();
        }

        public void UnRead()
        {
            foreach (var notification in Notifications)
                notification.UnRead();
        }
    }
}