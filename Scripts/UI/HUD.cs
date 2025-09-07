using Core;
using Core.Components;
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
    public  class HUD : IMenu
    {
        public Image moneyAndDayUI { get; set; }
        private Text moneyText;
        private Text dateText;
        private Button notificationCenterButton;
        private NotificationPanel notificationPanel;
        public HUD(Vector2 position, Vector2 size, float layer, Canvas canvas, string name = "defaultMenu") 
            : base(position, size, layer, canvas, name)
        {
            moneyAndDayUI = new Image(new Sprite(new Vector2(96,3),new Vector2(30,17),new Vector2(40,0),"Art/UI/UI", layer: Layer.Overlay));
            moneyText = new Text(moneyAndDayUI.position+new Vector2(8,7f), "012345", Helper.HexToRgb("#edeff7"),Game1.Font_Small, layer: Layer.Overlay-.0001f);
            moneyText.scale = 1.4f;
            dateText = new Text(moneyAndDayUI.position + new Vector2(1), "", Helper.HexToRgb("#edeff7"),Game1.Font_Big,layer:Layer.Overlay-.0001f);
            notificationCenterButton = new Button(new Rectangle(-2, 60, 4, 4), Color.Green, Color.Yellow, 0, "notificationCenter", false, "click");
            notificationPanel = new NotificationPanel(position+new Vector2(13), new Vector2(100), Layer.UI, canvas);

            LoadContent(Game1.contentManager);
            
            AddTextEleemnt(moneyText);
            AddMenuElement(moneyAndDayUI);
            AddTextEleemnt(dateText);
            canvas.AddClickableElement(notificationCenterButton);

            notificationCenterButton.OnButtonClickEvent += OnButtonCLick;
        }

        private void OnButtonCLick(Object o,ButtonEventArgs e)
        {
            switch (e.buttonRef.name)
            {
                case "notificationCenter":
                    notificationPanel.SetActive(!notificationPanel.isActive);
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
            dateText.text = DayNightSystem.GetCurrentDate().ToString("EUDHR",CultureInfo.InvariantCulture);
            moneyText.text = Game1.player.money.ToString("D5");

            notificationPanel.Update(gameTime);
        }

    }
}
