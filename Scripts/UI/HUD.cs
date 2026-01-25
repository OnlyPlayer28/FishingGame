using Core;
using Core.Components;
using Core.Effects;
using Core.UI;
using Core.UI.Elements;
using Fishing.Scripts.NotificationSystem;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fishing.Scripts.UI
{
    public enum DaysOfTheWeek
    {
        Monday = 1,
        Tuesday = 2,
        Wednesday = 3,
        Thursday = 4,
        Friday = 5,
        Saturday = 6,
        Sunday = 7
    }
    public  class HUD : IMenu
    {
        public Image moneyAndDayUI { get; set; }
        private Text moneyText;
        private Text dateText;
        private Button notificationCenterButton;
        private NotificationPanel notificationPanel;
        private bool wasHoveringOverEnvelope = false;
        public static bool yes;
        private string currentDay;
        public HUD(Vector2 position, Vector2 size, float layer, Canvas canvas, string name = "defaultMenu") 
            : base(position, size, layer, canvas, name)
        {
            moneyAndDayUI = new Image(new Sprite(new Vector2(96,3),new Vector2(30,17),new Vector2(40,0),"Art/UI/UI", layer: Layer.Overlay));
            moneyText = new Text(moneyAndDayUI.position+new Vector2(8,7f), "012345", Helper.HexToRgb("#edeff7"),Game1.Font_Small, layer: Layer.Overlay-.0001f);
            moneyText.scale = 1.4f;
            dateText = new Text(moneyAndDayUI.position + new Vector2(1), "", Helper.HexToRgb("#edeff7"),Game1.Font_Big,layer:Layer.Overlay-.0001f);
            notificationCenterButton = new Button(new Sprite(new Vector2(-7,57),new Rectangle(115,48,10,6),"Art/UI/UI",layer:layer-.0001f, name:"notificationCenter"), false, "click").SetHighlightColor(Color.LightGray);
            notificationPanel = new NotificationPanel(position+new Vector2(13), new Vector2(100), Layer.UI, canvas);

            LoadContent(Game1.contentManager);
            
            AddTextEleemnt(moneyText);
            AddMenuElement(moneyAndDayUI);
            AddTextEleemnt(dateText);
            canvas.AddClickableElement(notificationCenterButton);

            notificationCenterButton.OnButtonClickEvent += OnButtonCLick;
            NotificationManager.OnNotificationCreatedEvent += OnNotificationReceived;
            InputManager.OnMouseClickEvent += OnMouseButtonPressed;
            DayNightSystem.OnHourPassEvent += OnHourPassed;
        }
        private void OnNotificationReceived(Object sender, EventArgs e)
        {
            notificationCenterButton.buttonSprite.AddEffect(new Scale(1.15f,.09f,notificationCenterButton.buttonSprite));
        }
        private void OnMouseButtonPressed(Object o,MouseInputEventArgs e)
        {
            if(notificationPanel.isActive&&e.mouseButton is MouseButton.Right) { notificationPanel.SetActive(false);  }
        }
        private void OnButtonCLick(Object o,ButtonEventArgs e)
        {
            switch (e.buttonRef.name)
            {
                case "notificationCenter":
                    notificationPanel.SetActive(!notificationPanel.isActive);
                    if (notificationPanel.isActive) { /*Game1.disableHUDGloballyEvent?.Invoke(this, EventArgs.Empty); */}
                    break;
                default:
                    break;
            }
        }
        public override void LoadContent(ContentManager contentManager)
        {
            moneyAndDayUI.LoadContent(contentManager);
            notificationPanel.LoadContent(contentManager);
        }
        private void OnHourPassed(Object o,DateEventArgs e)
        {
            currentDay = Game1.GetLocalizedText(Enum.ToObject(typeof(DaysOfTheWeek),e.date.day).ToString());
        }
        public override HUD SetActive(bool active)
        {
            isActive = active;
            moneyAndDayUI.SetActive(active);
            moneyText.SetActive(active);
            dateText.SetActive(active);
            notificationCenterButton.SetActive(active);
            notificationPanel.SetActive(false);
            return this;
        }
        public override void Draw(SpriteBatch spriteBatch)
        {
            notificationPanel.Draw(spriteBatch);
            base.Draw(spriteBatch);
        }
        public override void Update(GameTime gameTime)
        {
            dateText.text = DayNightSystem.GetCurrentTime()+ " "+ Game1.GetLocalizedText(Enum.ToObject(typeof(DaysOfTheWeek), DayNightSystem.currentDay).ToString()); ;
            moneyText.text = Game1.player.money.ToString("D5");

            notificationPanel.Update(gameTime);
            if (notificationCenterButton.buttonSprite.color == Color.White)
            {
                if (wasHoveringOverEnvelope)
                {
                    notificationCenterButton.buttonSprite.AddEffect(new Move(new Vector2(-1, 0), .2f, notificationCenterButton.buttonSprite,30));
                }
                wasHoveringOverEnvelope = false;
            }
            else
            {
                if (!wasHoveringOverEnvelope)
                {
                    notificationCenterButton.buttonSprite.AddEffect(new Move(new Vector2(1, 0), .2f, notificationCenterButton.buttonSprite,30));
                }
                wasHoveringOverEnvelope = true;
            }
            yes = wasHoveringOverEnvelope;
            base.Update(gameTime);
        }

    }
}
