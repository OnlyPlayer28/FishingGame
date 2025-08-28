using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fishing.Scripts.NotificationSystem
{
    public class Notification
    {
        public string name { get; set; }
        private string description;
        private Action OpenNotificationAction;
        public Notification(string name, Action openNotificationAction, string description="")
        {
            this.name = name;
            OpenNotificationAction = openNotificationAction;
            this.description = description;
        }
        public void OpenNotification()=>OpenNotificationAction?.Invoke();
        public string GetDescriptionAndTitle()=>name+": "+description;
    }
}
