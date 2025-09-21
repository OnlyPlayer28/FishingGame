using Core;
using Core.Components;
using Core.Debug;
using Core.UI;
using Core.UI.Elements;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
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
        private int currentDrawingStartIndex=0;
        private int buttonsPerPage=7;
        private ArrowButtons pageMovingArrows;
       
        public NotificationPanel(Vector2 position, Vector2 size, float layer, Canvas canvas, string name = "defaultMenu") 
            : base(position, size, layer, canvas, name)
        {
            openNotificationButtons = new List<Button>();
            notifications = new List<Notification>();

            backdrop = new Image(new Rect(position-Vector2.One,size+Vector2.One,new Color(122,72,65),true,layer).SetFillColor(new Color(96,44,44)),isActive:false);
            windowTitle = new Text(position, Game1.GetLocalizedText("NotificationPanelTitle"), Color.Wheat, Game1.Font_Big, layer: layer - .001f);
            pageMovingArrows = new ArrowButtons(position+new Vector2(size.X-6,15), 67, new Sprite(Vector2.Zero, new Rectangle(56, 29, 5, 4), "Art/UI/UI",layer:layer-.0001f).SetSpriteEffects(SpriteEffects.FlipVertically), false, canvas,"click", isVertical: true).SetloopingValue(false);

            canvas.AddUIELement(backdrop);
            canvas.AddTextElement(windowTitle);
            canvas.AddUIELement(pageMovingArrows);
            pageMovingArrows.LoadContent(Game1.contentManager);
            NotificationManager.OnNotificationCreatedEvent += OnNotificationCreated;
            NotificationManager.OnNotificationOpenedEvent += OnNotificationDeleted;
            pageMovingArrows.OnValueChangedEvent += OnArrowClicked;
        }
        private void OnArrowClicked(Object o,ArrowButtonsEventArgs e)
        {
            currentDrawingStartIndex = (int)e.value;
            SetCurrentPageActive(true);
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
            SetCurrentPageActive(true);
            pageMovingArrows.SetMinAndMaxValues(0, openNotificationButtons.Count );
        }
        private int GetLastButtonYPositionAndYSize() => openNotificationButtons.Count==0?0:(int)(openNotificationButtons.Last().position.Y);
        private void AddNewButton(Notification notification)
        {
            Button buttonToAdd = new Button(new Rectangle(0,0, (int)size.X-7, 12), ReferenceHolder.DarkBrown, ReferenceHolder.Brown, layer - .0001f, notification.name, false, "click");
            buttonToAdd.SetButtonText(notification.name, Color.Wheat, Game1.Font_Big);
            buttonToAdd.onButtonClickAction += ()=> { NotificationManager.RemoveNotification(buttonToAdd.name); };
            buttonToAdd.onButtonClickAction += notification.OpenNotification;
            pageMovingArrows.SetMinAndMaxValues(0, openNotificationButtons.Count + 1);

            openNotificationButtons.Add(buttonToAdd);
            canvas.AddClickableElement(buttonToAdd);
            SetCurrentPageActive(isActive);
        }
        private void SetCurrentPageActive(bool active)
        {
            int y = 0;
            for (int i = 0; i < openNotificationButtons.Count; i++)
            {
                if (i >= currentDrawingStartIndex &&i< currentDrawingStartIndex + buttonsPerPage)
                {
                    openNotificationButtons[i].SetActive(active);
                    openNotificationButtons[i].SetPosition(new Vector2(position.X, (int)position.Y+14+(y*12)));
                    y++;
                }
                else
                {
                    openNotificationButtons[i].SetActive(false);
                }
            }
        }
        public override void Update(GameTime gameTime)
        {
            if (!isActive) { return; }
                base.Update(gameTime);
        }
        public override IActive SetActive(bool active)
        {
            backdrop.SetActive(active);
            windowTitle.SetActive(active);
            SetCurrentPageActive(active);
            pageMovingArrows.SetActive(active);
            
            return base.SetActive(active);
        }
    }
}
