using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fishing.Scripts.NotificationSystem
{
    public class NotificationEventArgs : EventArgs
    {
        public Notification notification { get; set; }
    }
    internal static class NotificationManager
    {
        public static EventHandler<NotificationEventArgs> OnNotificationCreatedEvent { get; set; }
        public static EventHandler<NotificationEventArgs> OnNotificationOpenedEvent { get; set; }
        //public static EventHandler<NotificationEventArgs> OnNotiifcationRemovedEvent { get; set; }
        public static List<Notification> notifications { get; private set; }

        static NotificationManager()
        {
            notifications = new List<Notification>();
        }
        public static void AddNotification(Notification notification)
        {
            OnNotificationCreatedEvent?.Invoke(default, new NotificationEventArgs { notification = notification });
            notifications.Add(notification);
        }
        public static void RemoveNotification(string name)
        {
            Notification notification = notifications.FirstOrDefault(p => p.name == name);
            notifications.Remove(notification);
            OnNotificationOpenedEvent?.Invoke(default, new NotificationEventArgs { notification = notification });
        }
        public static void RemoveNotification(Notification notification)
        {
            notifications.Remove(notification);
            OnNotificationOpenedEvent?.Invoke(default, new NotificationEventArgs { notification = notification });
        }
    }
}
