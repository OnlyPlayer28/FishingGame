using Core;
using Core.Components;
using Core.Debug;
using Core.UI;
using Core.UI.Elements;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices.Marshalling;
using System.Text;
using System.Threading.Tasks;

namespace Fishing.Scripts.NotificationSystem
{
    internal class NotificationUI : IMenu
    {
        private Button openNotificationButton;
        public NotificationUI(Vector2 position, Vector2 size, float layer, Canvas canvas, string name = "defaultMenu")
            : base(position, size, layer, canvas, name)
        {
        }

    }
    internal class NotificationPanel : IMenu
    {
        private List<Notification> notifications;
        private List<Button> openNotificationButtons;
        private Image backdrop;
        private Text windowTitle;
       
        public NotificationPanel(Vector2 position, Vector2 size, float layer, Canvas canvas, string name = "defaultMenu") 
            : base(position, size, layer, canvas, name)
        {
            openNotificationButtons = new List<Button>();
            notifications = new List<Notification>();

            backdrop = new Image(new Rect(position,size,Color.Purple,true,layer),isActive:false);
            windowTitle = new Text(position, Game1.GetLocalizedText("NotificationPanelTitle"), Color.Wheat, Game1.Font_24, layer: layer - .001f);

            canvas.AddUIELement(backdrop);
            canvas.AddTextElement(windowTitle);
            NotificationManager.OnNotificationCreatedEvent += OnNotificationCreated;
            NotificationManager.OnNotificationOpenedEvent += OnNotificationDeleted;
        }

        private void OnNotificationCreated(Object o,NotificationEventArgs e)
        {
            notifications.Add(e.notification);
            AddNewButton(e.notification);
        }
        private void OnNotificationDeleted(Object o,NotificationEventArgs e)
        {
            RemoveButton(e.notification);
           // openNotificationButtons.Remove(openNotificationButtons.First(p => p.name == e.notification.name));
        }
        private void RemoveButton(Notification notification)
        {
            int indexOfNotification = notifications.IndexOf(notification);
            canvas.RemoveElement(openNotificationButtons[indexOfNotification]);
            notifications.Remove(notification);
            openNotificationButtons.Remove(openNotificationButtons[indexOfNotification]);
            MoveAllButtonsToCorrectPositions(indexOfNotification);
        }
        private void MoveAllButtonsToCorrectPositions(int indexOfRemovedNotification)
        {
            for (int i = indexOfRemovedNotification; i < notifications.Count; i++)
            {
                openNotificationButtons[i].AddPosition(-new Vector2(0, 12));
            }
        }
        private int GetLastButtonYPositionAndYSize() => openNotificationButtons.Count==0?0:(int)(openNotificationButtons.Last().position.Y);
        private void AddNewButton(Notification notification)
        {
            Button buttonToAdd = new Button(new Rectangle((int)position.X, 14+(int)position.Y+openNotificationButtons.Count*12, (int)size.X, 12), ReferenceHolder.DarkBrown, ReferenceHolder.Brown, layer - .0001f, notification.name, false, "click");
            buttonToAdd.SetButtonText(notification.name, Color.Wheat, Game1.Font_24);
            buttonToAdd.onButtonClickAction += ()=> { NotificationManager.RemoveNotification(buttonToAdd.name); };
            buttonToAdd.onButtonClickAction += notification.OpenNotification;
            openNotificationButtons.Add(buttonToAdd);
            canvas.AddClickableElement(buttonToAdd);
            if(isActive) { buttonToAdd.SetActive(true); }
        }
        public override IActive SetActive(bool active)
        {
            backdrop.SetActive(active);
            windowTitle.SetActive(active);
            openNotificationButtons.ForEach(p=>p.SetActive(active));
            return base.SetActive(active);
        }
    }
}
